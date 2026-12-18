using System.Collections.ObjectModel;
using System.Globalization;
using System.Numerics;
using SignalForge.Core.Exceptions;

namespace SignalForge.Core.Signals;

/// <summary>
/// A validated FFT length N: a power of two between <see cref="Minimum"/> and <see cref="Maximum"/>.
/// </summary>
/// <remarks>
/// <para>
/// Radix-2 FFT algorithms split an N-point transform recursively into two N/2-point
/// transforms, which requires N to be a power of two. The supported range (256 to 65 536)
/// spans coarse/fast to fine/slow spectral resolution for typical audio and SDR rates.
/// </para>
/// <para>
/// See <see cref="SampleRate"/> for the <c>default(T)</c> caveat that applies to all
/// validated value types in this namespace.
/// </para>
/// </remarks>
public readonly record struct FftSize
{
    /// <summary>The smallest supported FFT length.</summary>
    public const int Minimum = 256;

    /// <summary>The largest supported FFT length.</summary>
    public const int Maximum = 65_536;

    private static readonly ReadOnlyCollection<int> s_supportedLengths = Array.AsReadOnly(BuildSupportedLengths());

    /// <summary>Initializes a new <see cref="FftSize"/>.</summary>
    /// <param name="length">The transform length N.</param>
    /// <exception cref="InvalidSignalParameterException">
    /// <paramref name="length"/> is not a power of two in [<see cref="Minimum"/>, <see cref="Maximum"/>].
    /// </exception>
    public FftSize(int length)
    {
        if (!IsSupported(length))
        {
            throw new InvalidSignalParameterException(
                nameof(length),
                length,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"The FFT size must be a power of two between {Minimum} and {Maximum}; {length} is not supported."));
        }

        Length = length;
    }

    /// <summary>Gets every supported FFT length in ascending order.</summary>
    public static IReadOnlyList<int> SupportedLengths => s_supportedLengths;

    /// <summary>Gets the transform length N.</summary>
    public int Length { get; }

    /// <summary>
    /// Gets the number of non-redundant bins in the spectrum of a <i>real</i> input: N/2 + 1
    /// (DC, N/2 − 1 positive frequencies, and the Nyquist bin). The remaining bins are
    /// complex conjugates of these (Hermitian symmetry) and carry no new information.
    /// </summary>
    public int OneSidedBinCount => (Length / 2) + 1;

    /// <summary>Determines whether <paramref name="length"/> is a supported FFT length.</summary>
    /// <param name="length">The candidate transform length.</param>
    /// <returns><see langword="true"/> if the length is a power of two within the supported range.</returns>
    public static bool IsSupported(int length) =>
        length is >= Minimum and <= Maximum && BitOperations.IsPow2(length);

    /// <summary>
    /// Computes the frequency spacing between adjacent FFT bins, Δf = f<sub>s</sub> / N.
    /// </summary>
    /// <remarks>
    /// Bin k is centered at k·Δf. Δf is the <i>bin spacing</i>; the effective resolution
    /// (ability to separate two tones) is wider and depends on the window function.
    /// </remarks>
    /// <param name="sampleRate">The sampling frequency of the analyzed signal.</param>
    /// <returns>The bin spacing in hertz.</returns>
    public double BinSpacing(SampleRate sampleRate) => sampleRate.Hertz / Length;

    /// <inheritdoc/>
    public override string ToString() => Length.ToString(CultureInfo.InvariantCulture);

    private static int[] BuildSupportedLengths()
    {
        int count = BitOperations.Log2(Maximum) - BitOperations.Log2(Minimum) + 1;
        int[] lengths = new int[count];
        for (int i = 0; i < count; i++)
        {
            lengths[i] = Minimum << i;
        }

        return lengths;
    }
}
