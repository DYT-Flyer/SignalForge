using SignalForge.Core.Exceptions;
using SignalForge.Core.Signals;

namespace SignalForge.Core.Tests.Signals;

public sealed class FftSizeTests
{
    [Fact]
    public void SupportedLengths_AreThePowersOfTwoFrom256To65536()
    {
        int[] expected = [256, 512, 1024, 2048, 4096, 8192, 16384, 32768, 65536];

        Assert.Equal(expected, FftSize.SupportedLengths);
    }

    [Theory]
    [InlineData(256)]
    [InlineData(4096)]
    [InlineData(65536)]
    public void Constructor_SupportedLength_Succeeds(int length)
    {
        var size = new FftSize(length);

        Assert.Equal(length, size.Length);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4096)]
    [InlineData(128)]     // power of two, below range
    [InlineData(131072)]  // power of two, above range
    [InlineData(1000)]    // in range, not a power of two
    [InlineData(4800)]
    public void Constructor_UnsupportedLength_Throws(int length)
    {
        var exception = Assert.Throws<InvalidSignalParameterException>(() => new FftSize(length));

        Assert.Equal("length", exception.ParameterName);
    }

    [Theory]
    [InlineData(48_000.0, 4096, 11.71875)]
    [InlineData(48_000.0, 1024, 46.875)]
    [InlineData(44_100.0, 65536, 0.67291259765625)]
    public void BinSpacing_IsSampleRateOverLength(double sampleRateHz, int length, double expectedHz)
    {
        var size = new FftSize(length);

        Assert.Equal(expectedHz, size.BinSpacing(new SampleRate(sampleRateHz)), 1e-12);
    }

    [Theory]
    [InlineData(256, 129)]
    [InlineData(4096, 2049)]
    public void OneSidedBinCount_IsHalfLengthPlusOne(int length, int expected)
    {
        Assert.Equal(expected, new FftSize(length).OneSidedBinCount);
    }
}
