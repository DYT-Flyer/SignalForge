# Design Decisions

Lightweight architecture decision records. Each entry states the context, the decision, and
the consequences, including the costs.

---

## ADR-001 · Layered architecture with an enforced dependency rule

**Context.** The DSP code must be reusable outside WPF (cross-platform tools, services), and
future SDR hardware support must not ripple through the processing code.

**Decision.** Five projects: Core → DSP → Application → Infrastructure → Desktop, with
dependencies pointing inward only. Architecture tests parse the project files and fail the
build on a forbidden reference.

**Consequences.** Clear seams for testing and hardware adapters. The cost is some ceremony:
interfaces (ports) for things that touch the outside world. Interfaces are introduced only
when a second implementation or a test double is realistic, not speculatively.

---

## ADR-002 · Central package management and warnings-as-errors

**Decision.** `Directory.Packages.props` declares every NuGet version once.
`Directory.Build.props` enables nullable reference types, `latest-recommended` analyzers,
code-style enforcement during build, XML documentation, and `TreatWarningsAsErrors`.

**Consequences.** Versions cannot drift between projects, and quality regressions fail the
build instead of accumulating as ignored warnings. `Microsoft.Extensions.*` and EF Core are
pinned to the **10.0.x** servicing line to match the .NET 10 LTS runtime, even though 11.0
packages exist.

---

## ADR-003 · Explicit `Program.Main` with the .NET generic host

**Context.** WPF normally generates `Main` from `App.xaml`, which makes it awkward to build
a DI container, validate configuration and run startup tasks before the UI appears.

**Decision.** Compile `App.xaml` as a `Page`, write `Program.Main` by hand, build and start an
`IHost` first, then run the WPF `Application` with a DI-constructed `MainWindow`.

**Consequences.** Startup failures are caught before any window exists. Shutdown is
deterministic: `StopAsync` runs on a thread-pool thread, because after `Application.Run`
returns, the UI thread still has a `DispatcherSynchronizationContext` whose dispatcher no
longer pumps. Awaiting there could deadlock.

---

## ADR-004 · Mutable options at the boundary, immutable settings inside

**Decision.** Configuration binds to mutable `*Options` classes, which are validated by
`IValidateOptions<T>` (reporting every failure) and converted once into immutable records
such as `AcquisitionSettings`, built from validated value types (`SampleRate`, `FftSize`).

**Consequences.** Downstream code, including future worker threads, receives values that are
guaranteed valid and safe to share without locks. Runtime reconfiguration (Phase 3+) will
publish a *new* immutable settings instance rather than mutate a shared one.

---

## ADR-005 · Validated value types as `readonly record struct`

**Decision.** Domain quantities with invariants (`SampleRate`, `FftSize`) are
`readonly record struct`s that validate in their constructor.

**Consequences.** There is no heap allocation, they get value equality, and invalid values
cannot be constructed through the public API. The known C# limitation is that `default(T)`
bypasses the constructor. Each type exposes a way to detect a defaulted value (`IsValid`,
`Length == 0`), and `AcquisitionSettings` rejects defaulted inputs.

---

## ADR-006 · xUnit v3 on Microsoft.Testing.Platform

**Context.** xUnit v3 4.x is built on Microsoft.Testing.Platform (MTP). On the .NET 10 SDK,
MTP-based projects cannot run through the legacy VSTest path of `dotnet test`.

**Decision.** Opt into MTP in `global.json` (`"test": { "runner": "Microsoft.Testing.Platform" }`).
Test projects are executables. Coverage uses `Microsoft.Testing.Extensions.CodeCoverage`
(Cobertura output), merged by ReportGenerator, which is pinned as a local tool in
`dotnet-tools.json`.

**Consequences.** `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` and `coverlet` are not
needed. The command syntax is `dotnet test --solution SignalForge.sln` (or `--project <dir>`).

---

## ADR-007 · Desktop targets `net10.0-windows10.0.19041.0`

**Context.** ScottPlot.WPF depends on SkiaSharp.Views.WPF, whose modern build targets
`net8.0-windows10.0.19041`. With a plain `net10.0-windows` target, NuGet silently fell back
to the .NET Framework 4.6.2 assembly (warning NU1701).

**Decision.** Target the Windows 10 SDK API level 19041 so the correct asset is selected, and
keep `SupportedOSPlatformVersion` at 10.0.17763 (Windows 10 1809, the oldest version .NET 10
supports).

**Consequences.** The correct native-interop build of SkiaSharp is used, and no warning is
suppressed. APIs newer than 1809 must be guarded with `OperatingSystem.IsWindowsVersionAtLeast`
(see `NativeMethods.TryEnableDarkTitleBar`).

---

## ADR-008 · A fifth test project for the desktop layer

**Context.** The specification lists four test projects and also requires ViewModel tests.
View models live in the WPF project, which only builds on Windows.

**Decision.** Add `tests/SignalForge.Desktop.Tests` (Windows-only). The other four test
projects remain platform-independent and run on Linux CI.

**Alternative considered.** Moving view models into a separate platform-neutral
`SignalForge.Presentation` library would make them testable on Linux. This was deferred
because it adds a project before any view model has meaningful logic. It can be revisited
when Phase 3 adds interactive controls.

---

## ADR-009 · Disabled toolbar commands instead of placeholders

**Decision.** Toolbar buttons for features not yet implemented are visible but disabled.
They are not wired to stub handlers or "coming soon" dialogs.

**Consequences.** The layout is final from Phase 1, and the UI never implies functionality
that does not exist. Each phase binds the corresponding commands as it implements them.
