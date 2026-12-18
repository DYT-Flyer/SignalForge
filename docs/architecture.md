# Software Architecture

SignalForge is a layered desktop application. Clean Architecture principles govern the
dependency direction, MVVM structures the presentation layer, and the .NET generic host
composes everything through dependency injection.

## Layers and dependency rule

Dependencies point **inward**, toward the domain. An inner layer never references an outer one.

```mermaid
graph TD
    Desktop["SignalForge.Desktop<br/><i>WPF · MVVM · composition root</i><br/>net10.0-windows10.0.19041"]
    Infrastructure["SignalForge.Infrastructure<br/><i>file system · SQLite · hardware adapters</i><br/>net10.0"]
    Application["SignalForge.Application<br/><i>orchestration · configuration · ports</i><br/>net10.0"]
    DSP["SignalForge.DSP<br/><i>pure algorithms</i><br/>net10.0"]
    Core["SignalForge.Core<br/><i>domain types · exceptions</i><br/>net10.0"]

    Desktop --> Infrastructure
    Desktop --> Application
    Desktop --> DSP
    Desktop --> Core
    Infrastructure --> Application
    Infrastructure --> Core
    Application --> DSP
    Application --> Core
    DSP --> Core
```

| Project | Responsibility | May reference | Third-party packages |
|---|---|---|---|
| **Core** | Value types (`SampleRate`, `FftSize`), configuration records, enums, exception hierarchy | nothing | none |
| **DSP** | Signal generation, FFT, windows, filters, analysis. Pure computation on spans. | Core | numerical only (Math.NET from Phase 4) |
| **Application** | Use-case orchestration, processing pipelines, options and validation, *ports* (interfaces) for the outside world | Core, DSP | `Microsoft.Extensions.*` abstractions |
| **Infrastructure** | *Adapters* that implement Application ports: file system, SQLite/EF Core, recording files, SDR hardware | Core, DSP, Application | hosting abstractions, EF Core (Phase 8) |
| **Desktop** | WPF views, view models, themes, plot adapters, and the composition root | all | WPF, CommunityToolkit.Mvvm, ScottPlot, Hosting |

These rules are **enforced by tests**, not only by convention: see
`tests/SignalForge.IntegrationTests/ArchitectureTests.cs`. Those tests parse each `.csproj`
and fail if a project gains a forbidden reference, if a library targets Windows or enables
WPF, or if DSP takes a dependency on hosting, persistence or UI packages.

### Ports and adapters

The Application layer states what it needs as an interface (a *port*), and Infrastructure
supplies the implementation (an *adapter*). Phase 1 has one example:

```mermaid
classDiagram
    direction LR
    class IApplicationPaths {
        <<interface>>
        +RootDirectory string
        +RecordingsDirectory string
        +DatabaseFilePath string
        +EnsureDirectoriesExist()
    }
    class ApplicationPaths {
        +ApplicationPaths(IOptions~StorageOptions~)
    }
    IApplicationPaths <|.. ApplicationPaths : implements
    note for IApplicationPaths "SignalForge.Application (port)"
    note for ApplicationPaths "SignalForge.Infrastructure (adapter)"
```

The same pattern will carry `ISignalSource`, `ISignalRecorder` and `ISignalRepository`.
Hardware receivers (ADALM-Pluto, RTL-SDR, HackRF) will become additional `ISignalSource`
adapters in Infrastructure, with no changes to the processing pipeline.

## Composition root and startup

`Program.Main` is the only place that knows every concrete type. The generic host
(`Microsoft.Extensions.Hosting`) supplies configuration, logging, dependency injection and
lifecycle management. It is the same infrastructure ASP.NET Core uses, applied to a desktop
application.

```mermaid
sequenceDiagram
    autonumber
    participant Main as Program.Main [STA thread]
    participant Host as IHost
    participant Opt as Options validators
    participant HS as Hosted services
    participant App as WPF Application
    participant Win as MainWindow

    Main->>Host: AppHost.Build(args)
    Note over Host: Load appsettings.json → env vars → command line<br/>Register services · ValidateOnBuild
    Main->>Host: Start()
    Host->>Opt: Validate all ValidateOnStart options
    Opt-->>Host: OK, or OptionsValidationException (abort, show dialog, exit 1)
    Host->>HS: StartAsync (e.g. StorageInitializationService)
    Main->>App: new App() · InitializeComponent() (load themes)
    Main->>App: GlobalExceptionHandler.Register(app)
    Main->>Host: GetRequiredService<MainWindow>()
    Host-->>Win: constructed with MainWindowViewModel graph
    Main->>App: Run(window): dispatcher loop until window closes
    App-->>Main: exit code
    Main->>Host: StopAsync(5 s) on a thread-pool thread
    Main->>Host: Dispose (disposes singletons)
```

Why an explicit `Main` instead of WPF's generated one: `App.xaml` is compiled as a `Page`,
not an `ApplicationDefinition`, so WPF does not generate an entry point. That lets the host
be built and validated **before** any UI exists. A configuration error therefore produces a
single clear dialog, not a half-constructed window.

### Service lifetimes

| Service | Lifetime | Rationale |
|---|---|---|
| `AcquisitionSettings` | Singleton | Immutable; built once from validated options |
| `IApplicationPaths` | Singleton | Stateless after construction |
| `StorageInitializationService` | Hosted (singleton) | Runs once at host start |
| `MainWindow`, view models | Singleton | One main window per process for its whole lifetime |
| `GlobalExceptionHandler` | Singleton | Subscribes to process-wide events |

Scoped services are not used yet. A desktop app has no natural "request" scope; one may be
introduced later for EF Core `DbContext` units of work.

## Configuration

Configuration sources, in increasing precedence: `appsettings.json` (next to the executable),
`appsettings.{Environment}.json`, environment variables, command-line arguments.

```text
SignalForge.exe --Acquisition:SampleRateHz 96000 --Acquisition:FftSize 8192
```

Each section binds to a mutable *options* class (required by the binder), is validated by an
`IValidateOptions<T>` implementation that reports **all** violations at once, and, where
the values feed computation, is converted once into an immutable record
(`AcquisitionOptions` → `AcquisitionSettings`).

## MVVM in the desktop layer

```mermaid
graph LR
    V["View (XAML)<br/>MainWindow"] -- "data binding<br/>(INotifyPropertyChanged)" --> VM["ViewModel<br/>MainWindowViewModel"]
    VM -- "reads" --> M["Model / services<br/>AcquisitionSettings, …"]
    V -. "code-behind:<br/>view-only plot setup" .-> P["ScottPlot controls"]
```

- **Views** declare layout and bindings. Code-behind is limited to concerns that cannot be
  expressed in XAML, such as configuring ScottPlot (which renders with SkiaSharp, not WPF).
- **View models** derive from `ObservableObject` (CommunityToolkit.Mvvm). They reference no
  WPF types, so tests construct them directly without a dispatcher, window or STA thread.
- `[ObservableProperty]` on `partial` properties lets a source generator emit the backing field
  and change notification at compile time, with no reflection at runtime.

## Error handling

| Where | Mechanism |
|---|---|
| Invalid configuration | `ValidateOnStart` → host start fails → dialog + `Critical` log → exit code 1 |
| Domain errors | `SignalForgeException` subclasses carry user-presentable messages |
| UI-thread exceptions | `DispatcherUnhandledException` → log, show message, keep running |
| Faulted, unobserved tasks | `TaskScheduler.UnobservedTaskException` → log, mark observed |
| Background-thread crashes | `AppDomain.UnhandledException` → `Critical` log (process terminates) |

Logging uses `[LoggerMessage]` source generation, which produces strongly typed, allocation-free
log methods with stable event IDs (1xxx Desktop, 2xxx Infrastructure).
