using BenchmarkDotNet.Running;

namespace SignalForge.Benchmarks;

/// <summary>
/// Entry point. BenchmarkSwitcher exposes every benchmark class through the command line,
/// e.g. <c>--filter *BufferAllocation*</c> or <c>--list flat</c>.
/// </summary>
internal static class Program
{
    private static void Main(string[] args) =>
        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
}
