# SignalForge Documentation

| Document | Contents | Status |
|---|---|---|
| [Software architecture](architecture.md) | Layers, dependency rule, composition root, startup sequence, MVVM, error handling | Phase 1 |
| [Design decisions](design-decisions.md) | Architecture decision records | Phase 1, updated each phase |
| [Performance analysis](performance.md) | Targets, benchmark methodology, results | Methodology only; results in Phase 10 |
| Signal processing algorithms | Generators, FFT, windows, filters, estimators | Phase 2 onward |
| Mathematical derivations | Normalization, scaling conventions, filter design | Phase 2 onward |
| Threading model | Producer-consumer pipeline, channels, backpressure, cancellation | Phase 5 |
| Memory management | Buffer ownership, pooling, allocation budgets | Phase 5 |
| File formats | Binary, WAV, CSV and I/Q layouts | Phase 8 |

Documents are written as the corresponding features are implemented, so the documentation
describes the code that exists.
