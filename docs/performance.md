# Performance Analysis

> **Status:** methodology and harness only. **No benchmark results have been recorded yet.**
> Results, with the hardware and runtime used, will be added in Phase 10 and as each
> performance-sensitive component lands.

## Targets

These are engineering targets to be measured, not claims:

| Target | How it will be verified |
|---|---|
| Sustain 1 MS/s through generation → processing | Throughput benchmark of the full pipeline (Phase 5/10) |
| ≥ 30 FPS visualization during acquisition | Frame-time telemetry shown in the status bar (Phase 5) |
| Efficient 4096-point FFT | BenchmarkDotNet FFT suite (Phase 4) |
| Bounded memory during continuous acquisition | Long-run test with GC/heap counters (Phase 5) |
| Minimal GC pressure | `[MemoryDiagnoser]` allocations per operation; Gen0/1/2 counts |

## Running benchmarks

Benchmarks must run in **Release** with no debugger attached:

```powershell
# List available benchmarks
dotnet run -c Release --project benchmarks/SignalForge.Benchmarks -- --list flat

# Run a subset
dotnet run -c Release --project benchmarks/SignalForge.Benchmarks -- --filter "*BufferAllocation*"

# Fast smoke test of the harness (NOT a measurement)
dotnet run -c Release --project benchmarks/SignalForge.Benchmarks -- --filter "*" --job Dry
```

Results are written to `BenchmarkDotNet.Artifacts/` (git-ignored).

## Methodology

- BenchmarkDotNet handles warm-up, pilot iterations, outlier removal and statistical summaries.
  Each benchmark runs in a separate process to isolate JIT and GC state.
- `[MemoryDiagnoser]` reports bytes allocated per operation and GC collections per 1000 operations.
- Results will be reported with the BenchmarkDotNet environment header (CPU, OS, .NET runtime,
  JIT, GC mode), so they can be reproduced.
- Benchmarks return or accumulate their results into a field, so the JIT cannot eliminate the
  measured work as dead code.

## Current benchmark suites

| Suite | Purpose |
|---|---|
| `BufferAllocationBenchmarks` | Baseline: `new double[n]` per block versus `ArrayPool<double>.Shared` rent/return, at 1 Ki, 4 Ki and 64 Ki samples. 64 Ki doubles (512 KiB) exceed the 85 000-byte Large Object Heap threshold. |
