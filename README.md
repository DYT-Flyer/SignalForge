# SignalForge

[![CI](https://github.com/DYT-Flyer/SignalForge/actions/workflows/ci.yml/badge.svg)](https://github.com/DYT-Flyer/SignalForge/actions/workflows/ci.yml)

**SignalForge** is a Windows desktop application for real-time signal generation, acquisition,
processing, visualization and spectral analysis, built with C# 14, .NET 10 LTS and WPF.

It is designed like laboratory instruments (oscilloscope, spectrum analyzer, SDR receiver) and
engineered as a reference for production-quality scientific software. It has mathematically
verified DSP, a concurrent producer-consumer pipeline, careful memory management and a layered,
testable architecture. It runs entirely without hardware; the acquisition interface is designed
so SDR receivers (ADALM-Pluto, RTL-SDR, HackRF) can be added as adapters later.

> **Project status: Phase 1 of 10 (foundation).** The solution architecture, dependency
> injection, configuration, application shell and test infrastructure are in place. Signal
> generation, FFT, filtering and live acquisition are **not implemented yet**. See the
> [roadmap](#roadmap). This README describes only what exists.

![SignalForge application shell (Phase 1)](docs/images/phase1-shell.png)

*Phase 1 application shell. Plot axes and the configuration panel reflect the active
configuration; measurement readouts show "—" until acquisition exists. Toolbar commands are
disabled until the phases that implement them.*

## Features

### Implemented (Phase 1)

- Five-layer architecture (Core, DSP, Application, Infrastructure, Desktop) with the dependency
  rule **enforced by automated tests**
- .NET generic host in a WPF app: configuration (`appsettings.json`, environment variables,
  command line), structured logging, dependency injection with build-time validation
- Fail-fast configuration validation that reports every invalid setting at startup
- Validated domain value types: `SampleRate` (Nyquist frequency, alias-frequency folding) and
  `FftSize` (power-of-two sizes 256–65 536, bin spacing)
- Decibel conversions with explicit amplitude (20·log₁₀) and power (10·log₁₀) conventions
- Dark instrument-style WPF shell with an oscilloscope/spectrum/waterfall layout, resizable
  panels, Per-Monitor V2 DPI awareness, a dark title bar and keyboard-focusable controls
- Global exception handling that shows short messages to users and logs full diagnostics
- 116 automated tests (unit, integration, architecture, ViewModel)
- GitHub Actions workflow: formatting check, build, tests with coverage, release artifact

### Planned

Signal generators, FFT and spectral analysis, window functions, FIR/IIR filters, real-time
concurrent acquisition, waterfall spectrogram, measurement cursors, recording/playback with
SQLite session history, modulation and I/Q processing. See the [roadmap](#roadmap).

## Requirements

| Requirement | Version |
|---|---|
| OS (to run the app) | Windows 10 version 1809 or later, or Windows 11 |
| .NET SDK | 10.0.100 or later 10.0.x feature band (pinned via `global.json`) |
| IDE (optional) | Visual Studio 2026, JetBrains Rider, or VS Code with C# Dev Kit |

The platform-independent libraries (Core, DSP, Application, Infrastructure) and their tests
also build and run on Linux and macOS.

## Build and run

```powershell
git clone https://github.com/DYT-Flyer/SignalForge.git
cd SignalForge
dotnet restore
dotnet build SignalForge.sln
dotnet run --project src/SignalForge.Desktop
```

Override configuration from the command line:

```powershell
dotnet run --project src/SignalForge.Desktop -- --Acquisition:SampleRateHz 96000 --Acquisition:FftSize 8192
```

Application data (database, recordings) is stored in `%LOCALAPPDATA%\SignalForge` unless
`Storage:DataDirectory` is set to an absolute path.

## Testing

```powershell
dotnet test --solution SignalForge.sln                                   # all tests
dotnet test --project tests/SignalForge.Core.Tests                       # one project
dotnet test --solution SignalForge.sln --coverage --coverage-output-format cobertura --results-directory TestResults
dotnet tool restore
dotnet tool run reportgenerator "-reports:TestResults/*.cobertura.xml" "-targetdir:TestResults/coverage-report" "-reporttypes:Html"
```

| Test project | Scope | Platform |
|---|---|---|
| `SignalForge.Core.Tests` | Value-type invariants, Nyquist/aliasing math, FFT sizing | any |
| `SignalForge.DSP.Tests` | Decibel conventions, round-trips, span API | any |
| `SignalForge.Application.Tests` | Configuration validation and conversion | any |
| `SignalForge.IntegrationTests` | DI composition, host start/stop, file system, architecture rules | any |
| `SignalForge.Desktop.Tests` | ViewModels (no window or dispatcher), desktop DI graph | Windows |

Numerical tests use explicit tolerances, and many cross-check a formula against an independent
computation. For example, the alias-folding formula is verified by comparing sampled waveforms.

## Architecture

```mermaid
graph TD
    Desktop[Desktop · WPF / MVVM] --> Infrastructure
    Desktop --> Application
    Infrastructure[Infrastructure · files / SQLite / hardware] --> Application
    Application[Application · orchestration / ports] --> DSP
    Application --> Core
    DSP[DSP · pure algorithms] --> Core[Core · domain types]
```

See [docs/architecture.md](docs/architecture.md) for the startup sequence, service lifetimes and
MVVM structure, and [docs/design-decisions.md](docs/design-decisions.md) for the reasoning
behind each choice.

## Technology stack

| Area | Technology |
|---|---|
| Language / runtime | C# 14, .NET 10 LTS |
| UI | WPF, XAML, MVVM via CommunityToolkit.Mvvm 8.4 |
| Plotting | ScottPlot 5 (SkiaSharp renderer) |
| Composition | Microsoft.Extensions.Hosting / DependencyInjection / Options / Logging 10.0 |
| Numerics | System.Numerics, Math.NET Numerics 5 (from Phase 4) |
| Persistence | SQLite via Entity Framework Core 10 (from Phase 8) |
| Concurrency | `System.Threading.Channels`, TPL, `CancellationToken` (from Phase 5) |
| Testing | xUnit v3 on Microsoft.Testing.Platform, Microsoft code coverage, ReportGenerator |
| Benchmarking | BenchmarkDotNet |
| CI | GitHub Actions (Windows and Linux runners) |

## Mathematical foundations

Conventions are documented in the code as they are introduced, and will be collected in
`docs/` from Phase 2 onward. Established so far:

- **Sampling:** Nyquist frequency f<sub>N</sub> = f<sub>s</sub>/2. A real tone at f appears at
  f<sub>a</sub> = |f − f<sub>s</sub>·round(f/f<sub>s</sub>)|. A tone at exactly f<sub>N</sub> is
  treated as aliased, because its sampled amplitude depends on phase.
- **FFT sizing:** bin spacing Δf = f<sub>s</sub>/N. A real input has N/2 + 1 non-redundant bins.
- **Decibels:** amplitude ratios use 20·log₁₀, power ratios use 10·log₁₀. dBFS is referenced
  to a full-scale amplitude of 1.0.

## Performance

No benchmark results have been published yet. The BenchmarkDotNet harness is in place; see
[docs/performance.md](docs/performance.md) for targets and methodology.

## Roadmap

| Phase | Scope | Status |
|---|---|---|
| 1 | Solution structure, architecture, DI, configuration, app shell, test infrastructure | ✅ Done |
| 2 | Signal generator library and mathematical unit tests | Planned |
| 3 | WPF interface, MVVM controls, time-domain visualization | Planned |
| 4 | FFT, window functions, frequency-domain visualization | Planned |
| 5 | Concurrent acquisition, real-time processing, performance monitoring | Planned |
| 6 | Waterfall spectrogram, interactive measurement tools | Planned |
| 7 | Digital filtering, frequency-response visualization | Planned |
| 8 | Recording, playback, SQLite persistence, data export | Planned |
| 9 | Advanced analysis, modulation/demodulation, complex I/Q | Planned |
| 10 | Optimization, benchmarks, documentation, CI, release packaging | Planned |

## License

[MIT](LICENSE)
