using SignalForge.Application.Configuration;

namespace SignalForge.Application.Tests.Configuration;

public sealed class AcquisitionOptionsValidatorTests
{
    private readonly AcquisitionOptionsValidator _validator = new();

    [Fact]
    public void Defaults_AreValid()
    {
        var result = _validator.Validate(name: null, new AcquisitionOptions());

        Assert.True(result.Succeeded, result.FailureMessage);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-48_000.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(100e6 + 1.0)]
    public void InvalidSampleRate_Fails(double sampleRateHz)
    {
        var result = _validator.Validate(null, new AcquisitionOptions { SampleRateHz = sampleRateHz });

        AssertSingleFailureMentions(result, nameof(AcquisitionOptions.SampleRateHz));
    }

    [Theory]
    [InlineData(AcquisitionOptions.MinimumBufferSize - 1)]
    [InlineData(AcquisitionOptions.MaximumBufferSize + 1)]
    [InlineData(0)]
    public void InvalidBufferSize_Fails(int bufferSize)
    {
        var result = _validator.Validate(null, new AcquisitionOptions { BufferSize = bufferSize });

        AssertSingleFailureMentions(result, nameof(AcquisitionOptions.BufferSize));
    }

    [Theory]
    [InlineData(AcquisitionOptions.MinimumBufferSize)]
    [InlineData(4800)] // block sizes need not be powers of two
    [InlineData(AcquisitionOptions.MaximumBufferSize)]
    public void BoundaryBufferSizes_AreValid(int bufferSize)
    {
        var result = _validator.Validate(null, new AcquisitionOptions { BufferSize = bufferSize });

        Assert.True(result.Succeeded, result.FailureMessage);
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(128)]
    [InlineData(131072)]
    public void UnsupportedFftSize_Fails(int fftSize)
    {
        var result = _validator.Validate(null, new AcquisitionOptions { FftSize = fftSize });

        AssertSingleFailureMentions(result, nameof(AcquisitionOptions.FftSize));
    }

    [Theory]
    [InlineData(AcquisitionOptions.MinimumFrameRate - 1)]
    [InlineData(AcquisitionOptions.MaximumFrameRate + 1)]
    public void OutOfRangeFrameRate_Fails(int frameRate)
    {
        var result = _validator.Validate(null, new AcquisitionOptions { TargetFrameRate = frameRate });

        AssertSingleFailureMentions(result, nameof(AcquisitionOptions.TargetFrameRate));
    }

    [Fact]
    public void MultipleViolations_AreAllReported()
    {
        var options = new AcquisitionOptions { SampleRateHz = -1, BufferSize = 1, FftSize = 3, TargetFrameRate = 0 };

        var result = _validator.Validate(null, options);

        Assert.True(result.Failed);
        Assert.Equal(4, result.Failures!.Count());
    }

    [Fact]
    public void ValidOptions_ConvertToEquivalentSettings()
    {
        var options = new AcquisitionOptions { SampleRateHz = 96_000, BufferSize = 2048, FftSize = 8192, TargetFrameRate = 30 };

        var settings = options.ToSettings();

        Assert.Equal(96_000, settings.SampleRate.Hertz);
        Assert.Equal(2048, settings.BufferSize);
        Assert.Equal(8192, settings.FftSize.Length);
        Assert.Equal(30, settings.TargetFrameRate);
    }

    private static void AssertSingleFailureMentions(Microsoft.Extensions.Options.ValidateOptionsResult result, string propertyName)
    {
        Assert.True(result.Failed);
        string failure = Assert.Single(result.Failures!);
        Assert.Contains($"Acquisition:{propertyName}", failure, StringComparison.Ordinal);
    }
}
