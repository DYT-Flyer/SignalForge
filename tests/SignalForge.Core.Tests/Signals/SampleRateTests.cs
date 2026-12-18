using SignalForge.Core.Exceptions;
using SignalForge.Core.Signals;

namespace SignalForge.Core.Tests.Signals;

public sealed class SampleRateTests
{
    // Values derived by exact arithmetic on doubles that are exactly representable,
    // so a tight tolerance is appropriate.
    private const double Tolerance = 1e-12;

    [Fact]
    public void Constructor_PositiveRate_ExposesDerivedQuantities()
    {
        var rate = new SampleRate(48_000.0);

        Assert.Equal(48_000.0, rate.Hertz);
        Assert.Equal(24_000.0, rate.NyquistFrequency);
        Assert.Equal(1.0 / 48_000.0, rate.SamplePeriod, Tolerance);
        Assert.True(rate.IsValid);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Constructor_InvalidRate_ThrowsWithParameterDetails(double hertz)
    {
        var exception = Assert.Throws<InvalidSignalParameterException>(() => new SampleRate(hertz));

        Assert.Equal("hertz", exception.ParameterName);
        Assert.Equal(hertz, exception.ActualValue);
    }

    [Fact]
    public void Default_IsDetectablyInvalid()
    {
        SampleRate rate = default;

        Assert.False(rate.IsValid);
    }

    [Theory]
    [InlineData(1_000.0, 499.0, false)]
    [InlineData(1_000.0, 500.0, true)] // exactly Nyquist: phase-ambiguous, treated as aliased
    [InlineData(1_000.0, 501.0, true)]
    [InlineData(1_000.0, -499.0, false)]
    [InlineData(48_000.0, 1_000.0, false)]
    public void WouldAlias_ComparesAgainstNyquistInclusively(double sampleRateHz, double frequencyHz, bool expected)
    {
        var rate = new SampleRate(sampleRateHz);

        Assert.Equal(expected, rate.WouldAlias(frequencyHz));
    }

    [Theory]
    [InlineData(100.0, 100.0)]   // below Nyquist: unchanged
    [InlineData(500.0, 500.0)]   // at Nyquist
    [InlineData(600.0, 400.0)]   // folds about f_s/2
    [InlineData(900.0, 100.0)]
    [InlineData(1_000.0, 0.0)]   // f_s aliases to DC
    [InlineData(1_300.0, 300.0)] // second Nyquist zone and beyond
    [InlineData(2_100.0, 100.0)]
    [InlineData(-300.0, 300.0)]  // real signals: negative frequencies mirror positive ones
    public void ApparentFrequency_FoldsIntoFirstNyquistZone(double frequencyHz, double expectedHz)
    {
        var rate = new SampleRate(1_000.0);

        Assert.Equal(expectedHz, rate.ApparentFrequency(frequencyHz), Tolerance);
    }

    [Fact]
    public void ApparentFrequency_MatchesSampledWaveform()
    {
        // Independent check of the folding formula: samples of a 900 Hz cosine taken at
        // 1 kHz are identical to samples of a 100 Hz cosine, because
        // cos(2π·900·n/1000) = cos(2π·n − 2π·100·n/1000) = cos(2π·100·n/1000).
        var rate = new SampleRate(1_000.0);
        double apparent = rate.ApparentFrequency(900.0);

        for (int n = 0; n < 64; n++)
        {
            double t = n * rate.SamplePeriod;
            double original = Math.Cos(2.0 * Math.PI * 900.0 * t);
            double alias = Math.Cos(2.0 * Math.PI * apparent * t);
            Assert.Equal(original, alias, 1e-9);
        }
    }

    [Fact]
    public void ApparentFrequency_NonFiniteInput_Throws()
    {
        var rate = new SampleRate(1_000.0);

        Assert.Throws<InvalidSignalParameterException>(() => rate.ApparentFrequency(double.NaN));
    }

    [Fact]
    public void Equality_IsByValue()
    {
        Assert.Equal(new SampleRate(44_100.0), new SampleRate(44_100.0));
        Assert.NotEqual(new SampleRate(44_100.0), new SampleRate(48_000.0));
    }
}
