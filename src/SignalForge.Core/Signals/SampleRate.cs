using System.Globalization;
using SignalForge.Core.Exceptions;

namespace SignalForge.Core.Signals;

/// <summary>
/// A validated uniform sampling frequency, f<sub>s</sub>, in hertz (samples per second).
/// </summary>
/// <remarks>
/// <para>
/// <b>Nyquist–Shannon.</b> A real, band-limited signal can be reconstructed exactly from
/// uniform samples only if it contains no energy at or above the Nyquist frequency
/// f<sub>N</sub> = f<sub>s</sub> / 2. A sinusoid above that limit is indistinguishable,
/// after sampling, from a lower-frequency sinusoid: it <i>aliases</i>.
/// </para>
/// <para>
/// <b>Value-type caveat.</b> Like every C# struct, <c>default(SampleRate)</c> bypasses the
/// constructor and produces an invalid zero rate. Always construct instances explicitly;
/// <see cref="IsValid"/> lets consumers detect a defaulted value.
/// </para>
/// </remarks>
public readonly record struct SampleRate
{
    /// <summary>Initializes a new <see cref="SampleRate"/>.</summary>
    /// <param name="hertz">The sampling frequency in hertz. Must be finite and strictly positive.</param>
    /// <exception cref="InvalidSignalParameterException">
    /// <paramref name="hertz"/> is zero, negative, NaN or infinite.
    /// </exception>
    public SampleRate(double hertz)
    {
        if (!double.IsFinite(hertz) || hertz <= 0.0)
        {
            throw new InvalidSignalParameterException(
                nameof(hertz),
                hertz,
                "The sample rate must be a finite, positive number of hertz.");
        }

        Hertz = hertz;
    }

    /// <summary>Gets the sampling frequency in hertz.</summary>
    public double Hertz { get; }

    /// <summary>Gets a value indicating whether this instance was constructed with a valid rate.</summary>
    public bool IsValid => Hertz > 0.0;

    /// <summary>Gets the Nyquist frequency f<sub>s</sub> / 2, in hertz.</summary>
    public double NyquistFrequency => Hertz / 2.0;

    /// <summary>Gets the sample period T = 1 / f<sub>s</sub>, in seconds.</summary>
    public double SamplePeriod => 1.0 / Hertz;

    /// <summary>
    /// Determines whether a real sinusoid at <paramref name="frequencyHz"/> cannot be
    /// represented unambiguously at this sample rate.
    /// </summary>
    /// <remarks>
    /// The comparison is inclusive: a sinusoid exactly at f<sub>N</sub> is sampled at two
    /// points per cycle, so its recovered amplitude depends on its phase (for a sine
    /// starting at zero phase every sample is 0). It is therefore treated as aliased.
    /// </remarks>
    /// <param name="frequencyHz">The frequency of the sinusoid in hertz.</param>
    /// <returns><see langword="true"/> if |f| ≥ f<sub>s</sub> / 2.</returns>
    public bool WouldAlias(double frequencyHz) => Math.Abs(frequencyHz) >= NyquistFrequency;

    /// <summary>
    /// Computes the apparent (aliased) frequency observed after sampling a real sinusoid.
    /// </summary>
    /// <remarks>
    /// Sampling makes the spectrum periodic with period f<sub>s</sub>, and a real signal's
    /// spectrum is symmetric about 0 Hz. Every input frequency therefore folds into the
    /// first Nyquist zone [0, f<sub>s</sub>/2]:
    /// <code>f_apparent = | f − f_s · round(f / f_s) |</code>
    /// For example, at f<sub>s</sub> = 1000 Hz a 900 Hz tone appears at 100 Hz and a
    /// 1300 Hz tone appears at 300 Hz.
    /// </remarks>
    /// <param name="frequencyHz">The true frequency of the sinusoid in hertz.</param>
    /// <returns>The apparent frequency in the range [0, f<sub>s</sub>/2].</returns>
    /// <exception cref="InvalidSignalParameterException"><paramref name="frequencyHz"/> is not finite.</exception>
    public double ApparentFrequency(double frequencyHz)
    {
        if (!double.IsFinite(frequencyHz))
        {
            throw new InvalidSignalParameterException(
                nameof(frequencyHz),
                frequencyHz,
                "The frequency must be a finite number of hertz.");
        }

        double nearestMultiple = Hertz * Math.Round(frequencyHz / Hertz, MidpointRounding.ToEven);
        return Math.Abs(frequencyHz - nearestMultiple);
    }

    /// <inheritdoc/>
    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Hertz} Hz");
}
