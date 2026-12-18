using SignalForge.Core.Configuration;
using SignalForge.Core.Exceptions;
using SignalForge.Core.Signals;

namespace SignalForge.Core.Tests.Configuration;

public sealed class AcquisitionSettingsTests
{
    [Fact]
    public void DerivedQuantities_FollowFromConfiguration()
    {
        var settings = new AcquisitionSettings(new SampleRate(48_000.0), 4800, new FftSize(4096), 60);

        Assert.Equal(0.1, settings.BufferDurationSeconds, 1e-12);
        Assert.Equal(11.71875, settings.BinSpacingHz, 1e-12);
    }

    [Theory]
    [InlineData(0, 60)]
    [InlineData(-1, 60)]
    [InlineData(1024, 0)]
    public void Constructor_NonPositiveCounts_Throw(int bufferSize, int frameRate)
    {
        Assert.Throws<InvalidSignalParameterException>(
            () => new AcquisitionSettings(new SampleRate(48_000.0), bufferSize, new FftSize(1024), frameRate));
    }

    [Fact]
    public void Constructor_DefaultValueTypes_Throw()
    {
        Assert.Throws<InvalidSignalParameterException>(
            () => new AcquisitionSettings(default, 1024, new FftSize(1024), 60));
        Assert.Throws<InvalidSignalParameterException>(
            () => new AcquisitionSettings(new SampleRate(48_000.0), 1024, default, 60));
    }

    [Fact]
    public void Equality_IsByValue()
    {
        var a = new AcquisitionSettings(new SampleRate(48_000.0), 1024, new FftSize(1024), 60);
        var b = new AcquisitionSettings(new SampleRate(48_000.0), 1024, new FftSize(1024), 60);

        Assert.Equal(a, b);
    }
}
