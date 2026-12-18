namespace SignalForge.DSP.Units;

/// <summary>
/// Conversions between linear ratios and decibels.
/// </summary>
/// <remarks>
/// <para>
/// The decibel is defined on <i>power</i>: L = 10·log<sub>10</sub>(P / P<sub>ref</sub>).
/// Because power is proportional to the square of amplitude (P ∝ A²), the same level
/// expressed from amplitudes is L = 10·log<sub>10</sub>(A² / A<sub>ref</sub>²) =
/// 20·log<sub>10</sub>(A / A<sub>ref</sub>). Mixing the two factors is a classic DSP
/// bug: halving an amplitude is −6.02 dB, halving a power is −3.01 dB.
/// </para>
/// <para>
/// dBFS (decibels relative to full scale) is the amplitude form with
/// A<sub>ref</sub> = 1.0, the full-scale amplitude of SignalForge's normalized samples.
/// </para>
/// </remarks>
public static class Decibels
{
    /// <summary>Converts an amplitude ratio to decibels: 20·log<sub>10</sub>(A / A<sub>ref</sub>).</summary>
    /// <param name="amplitude">The non-negative amplitude. Zero yields negative infinity.</param>
    /// <param name="reference">The reference amplitude; must be finite and positive. Defaults to full scale (1.0).</param>
    /// <returns>The level in decibels.</returns>
    public static double FromAmplitude(double amplitude, double reference = 1.0)
    {
        ValidateReference(reference);
        return 20.0 * Math.Log10(amplitude / reference);
    }

    /// <summary>Converts a power ratio to decibels: 10·log<sub>10</sub>(P / P<sub>ref</sub>).</summary>
    /// <param name="power">The non-negative power. Zero yields negative infinity.</param>
    /// <param name="reference">The reference power; must be finite and positive. Defaults to 1.0.</param>
    /// <returns>The level in decibels.</returns>
    public static double FromPower(double power, double reference = 1.0)
    {
        ValidateReference(reference);
        return 10.0 * Math.Log10(power / reference);
    }

    /// <summary>Converts decibels to an amplitude ratio: 10<sup>L/20</sup>.</summary>
    /// <param name="decibels">The level in decibels.</param>
    /// <returns>The linear amplitude ratio.</returns>
    public static double ToAmplitude(double decibels) => Math.Pow(10.0, decibels / 20.0);

    /// <summary>Converts decibels to a power ratio: 10<sup>L/10</sup>.</summary>
    /// <param name="decibels">The level in decibels.</param>
    /// <returns>The linear power ratio.</returns>
    public static double ToPower(double decibels) => Math.Pow(10.0, decibels / 10.0);

    /// <summary>
    /// Converts a span of amplitudes to decibels, clamping results to <paramref name="floorDecibels"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Spectra routinely contain exact zeros (e.g. the nulls of a rectangular window), whose
    /// logarithm is −∞. A finite floor keeps the output plottable and keeps downstream
    /// statistics finite. The caller chooses the floor to suit the display's dynamic range.
    /// </para>
    /// <para>
    /// Performance: 20·log<sub>10</sub>(a / r) is rewritten as 20·log<sub>10</sub>(a) − 20·log<sub>10</sub>(r)
    /// so the reference term is computed once rather than dividing per element. The method
    /// writes into a caller-owned destination and performs no allocation.
    /// </para>
    /// </remarks>
    /// <param name="amplitudes">The input amplitudes.</param>
    /// <param name="destination">Receives the levels; must be at least as long as <paramref name="amplitudes"/>.</param>
    /// <param name="reference">The reference amplitude; must be finite and positive.</param>
    /// <param name="floorDecibels">The minimum level written to <paramref name="destination"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <paramref name="amplitudes"/>.</exception>
    public static void FromAmplitude(
        ReadOnlySpan<double> amplitudes,
        Span<double> destination,
        double reference,
        double floorDecibels)
    {
        ValidateReference(reference);
        if (destination.Length < amplitudes.Length)
        {
            throw new ArgumentException("The destination span is shorter than the source span.", nameof(destination));
        }

        double referenceDecibels = 20.0 * Math.Log10(reference);
        for (int i = 0; i < amplitudes.Length; i++)
        {
            double level = (20.0 * Math.Log10(amplitudes[i])) - referenceDecibels;

            // Math.Max(-∞, floor) returns floor, so exact zeros are clamped.
            destination[i] = Math.Max(level, floorDecibels);
        }
    }

    private static void ValidateReference(double reference)
    {
        if (!double.IsFinite(reference) || reference <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(reference), reference, "The reference must be finite and positive.");
        }
    }
}
