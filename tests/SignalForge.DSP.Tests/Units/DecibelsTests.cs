using SignalForge.DSP.Units;

namespace SignalForge.DSP.Tests.Units;

public sealed class DecibelsTests
{
    // log10 is accurate to within a few ULPs; 1e-10 dB is far below any meaningful level difference.
    private const double Tolerance = 1e-10;

    [Theory]
    [InlineData(1.0, 0.0)]
    [InlineData(10.0, 20.0)]
    [InlineData(0.1, -20.0)]
    [InlineData(0.5, -6.020599913279624)]          // 20·log10(1/2)
    [InlineData(0.7071067811865476, -3.0102999566398116)] // RMS of a unit sine relative to its peak
    public void FromAmplitude_UsesTwentyLogTen(double amplitude, double expectedDb)
    {
        Assert.Equal(expectedDb, Decibels.FromAmplitude(amplitude), Tolerance);
    }

    [Theory]
    [InlineData(1.0, 0.0)]
    [InlineData(10.0, 10.0)]
    [InlineData(0.5, -3.0102999566398116)]          // 10·log10(1/2)
    public void FromPower_UsesTenLogTen(double power, double expectedDb)
    {
        Assert.Equal(expectedDb, Decibels.FromPower(power), Tolerance);
    }

    [Fact]
    public void AmplitudeAndPowerForms_AgreeForTheSameSignal()
    {
        // Power ∝ amplitude², so both conventions must describe the same level.
        const double Amplitude = 0.25;

        Assert.Equal(Decibels.FromAmplitude(Amplitude), Decibels.FromPower(Amplitude * Amplitude), Tolerance);
    }

    [Fact]
    public void FromAmplitude_WithReference_IsRelativeLevel()
    {
        Assert.Equal(6.020599913279624, Decibels.FromAmplitude(2.0, reference: 1.0), Tolerance);
        Assert.Equal(0.0, Decibels.FromAmplitude(2.0, reference: 2.0), Tolerance);
    }

    [Theory]
    [InlineData(-120.0)]
    [InlineData(-6.0)]
    [InlineData(0.0)]
    [InlineData(13.5)]
    public void Conversions_RoundTrip(double decibels)
    {
        Assert.Equal(decibels, Decibels.FromAmplitude(Decibels.ToAmplitude(decibels)), 1e-9);
        Assert.Equal(decibels, Decibels.FromPower(Decibels.ToPower(decibels)), 1e-9);
    }

    [Fact]
    public void FromAmplitude_Zero_IsNegativeInfinity()
    {
        Assert.Equal(double.NegativeInfinity, Decibels.FromAmplitude(0.0));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void InvalidReference_Throws(double reference)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Decibels.FromAmplitude(1.0, reference));
        Assert.Throws<ArgumentOutOfRangeException>(() => Decibels.FromPower(1.0, reference));
    }

    [Fact]
    public void SpanOverload_MatchesScalarAndClampsToFloor()
    {
        double[] amplitudes = [1.0, 0.5, 1e-9, 0.0, 2.0];
        double[] levels = new double[amplitudes.Length];
        const double Floor = -150.0;
        const double Reference = 2.0;

        Decibels.FromAmplitude(amplitudes, levels, Reference, Floor);

        for (int i = 0; i < amplitudes.Length; i++)
        {
            double expected = Math.Max(Decibels.FromAmplitude(amplitudes[i], Reference), Floor);
            Assert.Equal(expected, levels[i], Tolerance);
        }

        Assert.Equal(Floor, levels[3]); // exact zero clamped, not -∞
    }

    [Fact]
    public void SpanOverload_DestinationTooShort_Throws()
    {
        double[] source = new double[4];
        double[] destination = new double[3];

        Assert.Throws<ArgumentException>(() => Decibels.FromAmplitude(source, destination, 1.0, -100.0));
    }
}
