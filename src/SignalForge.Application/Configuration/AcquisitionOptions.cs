using SignalForge.Core.Configuration;
using SignalForge.Core.Signals;

namespace SignalForge.Application.Configuration;

/// <summary>
/// Acquisition settings as bound from configuration (the <c>"Acquisition"</c> section of
/// <c>appsettings.json</c>, environment variables or command-line arguments).
/// </summary>
/// <remarks>
/// The configuration binder needs a parameterless constructor and settable properties, so
/// this type is deliberately mutable. It is validated by <see cref="AcquisitionOptionsValidator"/>
/// and converted once into the immutable <see cref="AcquisitionSettings"/> via <see cref="ToSettings"/>.
/// </remarks>
public sealed class AcquisitionOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Acquisition";

    /// <summary>The highest accepted sample rate: 100 MS/s, above common SDR receivers (RTL-SDR ≈ 3.2 MS/s, HackRF 20 MS/s, ADALM-Pluto 61.44 MS/s).</summary>
    public const double MaximumSampleRateHz = 100e6;

    /// <summary>The smallest accepted block size. Smaller blocks make per-block overhead dominate.</summary>
    public const int MinimumBufferSize = 64;

    /// <summary>The largest accepted block size (2<sup>20</sup> samples, 8 MiB of <see cref="double"/>).</summary>
    public const int MaximumBufferSize = 1 << 20;

    /// <summary>The lowest accepted visualization refresh target, in frames per second.</summary>
    public const int MinimumFrameRate = 30;

    /// <summary>The highest accepted visualization refresh target, in frames per second.</summary>
    public const int MaximumFrameRate = 60;

    /// <summary>Gets or sets the sampling frequency in hertz. Defaults to 48 kHz, a standard audio rate.</summary>
    public double SampleRateHz { get; set; } = 48_000.0;

    /// <summary>Gets or sets the number of samples per acquisition block.</summary>
    public int BufferSize { get; set; } = 4096;

    /// <summary>Gets or sets the FFT length; must be one of <see cref="FftSize.SupportedLengths"/>.</summary>
    public int FftSize { get; set; } = 4096;

    /// <summary>Gets or sets the visualization refresh target in frames per second.</summary>
    public int TargetFrameRate { get; set; } = 60;

    /// <summary>Converts validated options into an immutable <see cref="AcquisitionSettings"/>.</summary>
    /// <returns>The equivalent immutable settings.</returns>
    /// <exception cref="Core.Exceptions.InvalidSignalParameterException">A value is invalid; run the validator first.</exception>
    public AcquisitionSettings ToSettings() =>
        new(new SampleRate(SampleRateHz), BufferSize, new FftSize(FftSize), TargetFrameRate);
}
