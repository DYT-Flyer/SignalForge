namespace SignalForge.Desktop.ViewModels;

/// <summary>
/// The measurements displayed in the right-hand measurement panel.
/// </summary>
public enum MeasurementKind
{
    /// <summary>Frequency of the largest spectral peak.</summary>
    PeakFrequency,

    /// <summary>Level of the largest spectral peak.</summary>
    PeakAmplitude,

    /// <summary>Root-mean-square amplitude.</summary>
    RmsAmplitude,

    /// <summary>Difference between the maximum and minimum sample.</summary>
    PeakToPeakAmplitude,

    /// <summary>Arithmetic mean (DC component).</summary>
    Mean,

    /// <summary>Standard deviation of the samples.</summary>
    StandardDeviation,

    /// <summary>Average signal power.</summary>
    SignalPower,

    /// <summary>Estimated signal-to-noise ratio.</summary>
    SignalToNoiseRatio,

    /// <summary>FFT bin spacing f<sub>s</sub> / N.</summary>
    FrequencyBinSpacing,

    /// <summary>Number of samples analyzed.</summary>
    SampleCount,
}
