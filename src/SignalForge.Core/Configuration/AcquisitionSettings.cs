using SignalForge.Core.Exceptions;
using SignalForge.Core.Signals;

namespace SignalForge.Core.Configuration;

/// <summary>
/// Immutable, validated acquisition configuration consumed by the processing pipeline and UI.
/// </summary>
/// <remarks>
/// Configuration binding produces a mutable options object at the application boundary;
/// it is validated and converted into this immutable record once, so downstream code can
/// rely on every value being in range and can share the instance across threads safely.
/// </remarks>
public sealed record AcquisitionSettings
{
    /// <summary>Initializes a new instance of the <see cref="AcquisitionSettings"/> class.</summary>
    /// <param name="sampleRate">The sampling frequency.</param>
    /// <param name="bufferSize">The number of samples delivered per acquisition block. Must be positive.</param>
    /// <param name="fftSize">The FFT length used for spectral analysis.</param>
    /// <param name="targetFrameRate">The visualization refresh target in frames per second. Must be positive.</param>
    /// <exception cref="InvalidSignalParameterException">A parameter is outside its valid domain.</exception>
    public AcquisitionSettings(SampleRate sampleRate, int bufferSize, FftSize fftSize, int targetFrameRate)
    {
        if (!sampleRate.IsValid)
        {
            throw new InvalidSignalParameterException(nameof(sampleRate), sampleRate, "The sample rate is uninitialized.");
        }

        if (fftSize.Length == 0)
        {
            throw new InvalidSignalParameterException(nameof(fftSize), fftSize, "The FFT size is uninitialized.");
        }

        if (bufferSize <= 0)
        {
            throw new InvalidSignalParameterException(nameof(bufferSize), bufferSize, "The buffer size must be positive.");
        }

        if (targetFrameRate <= 0)
        {
            throw new InvalidSignalParameterException(nameof(targetFrameRate), targetFrameRate, "The target frame rate must be positive.");
        }

        SampleRate = sampleRate;
        BufferSize = bufferSize;
        FftSize = fftSize;
        TargetFrameRate = targetFrameRate;
    }

    /// <summary>Gets the sampling frequency.</summary>
    public SampleRate SampleRate { get; }

    /// <summary>Gets the number of samples per acquisition block.</summary>
    public int BufferSize { get; }

    /// <summary>Gets the FFT length used for spectral analysis.</summary>
    public FftSize FftSize { get; }

    /// <summary>Gets the visualization refresh target in frames per second.</summary>
    public int TargetFrameRate { get; }

    /// <summary>Gets the time spanned by one acquisition block, BufferSize / f<sub>s</sub>, in seconds.</summary>
    public double BufferDurationSeconds => BufferSize / SampleRate.Hertz;

    /// <summary>Gets the FFT bin spacing f<sub>s</sub> / N, in hertz.</summary>
    public double BinSpacingHz => FftSize.BinSpacing(SampleRate);
}
