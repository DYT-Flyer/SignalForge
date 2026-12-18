using System.Buffers;
using BenchmarkDotNet.Attributes;

namespace SignalForge.Benchmarks;

/// <summary>
/// Compares allocating a fresh sample buffer per block with renting one from
/// <see cref="ArrayPool{T}"/>. This is the baseline measurement behind the buffer-reuse
/// strategy adopted for the real-time pipeline in Phase 5.
/// </summary>
/// <remarks>
/// [MemoryDiagnoser] reports bytes allocated and GC collections per operation. Buffers of
/// 85 000 bytes or more (≥ 10 625 doubles) go to the Large Object Heap, which is only
/// collected in expensive generation-2 GCs, so the largest size is the most revealing.
/// </remarks>
[MemoryDiagnoser]
public class BufferAllocationBenchmarks
{
    private double _sink;

    /// <summary>Gets or sets the buffer length in samples.</summary>
    [Params(1024, 4096, 65536)]
    public int Length { get; set; }

    /// <summary>Allocates, touches and abandons a new array.</summary>
    [Benchmark(Baseline = true)]
    public double AllocateNewArray()
    {
        double[] buffer = new double[Length];
        buffer[^1] = 1.0;
        _sink += buffer[^1];
        return _sink;
    }

    /// <summary>Rents, touches and returns a pooled array.</summary>
    [Benchmark]
    public double RentFromArrayPool()
    {
        double[] buffer = ArrayPool<double>.Shared.Rent(Length);
        try
        {
            buffer[Length - 1] = 1.0;
            _sink += buffer[Length - 1];
            return _sink;
        }
        finally
        {
            ArrayPool<double>.Shared.Return(buffer);
        }
    }
}
