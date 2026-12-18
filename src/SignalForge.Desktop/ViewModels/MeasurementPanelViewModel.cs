using System.Collections.ObjectModel;
using SignalForge.Core.Configuration;

namespace SignalForge.Desktop.ViewModels;

/// <summary>
/// The right-hand measurement panel: a fixed, ordered set of readouts.
/// </summary>
public sealed class MeasurementPanelViewModel
{
    private readonly Dictionary<MeasurementKind, MeasurementViewModel> _byKind;

    /// <summary>Initializes a new instance of the <see cref="MeasurementPanelViewModel"/> class.</summary>
    /// <param name="settings">The active acquisition settings.</param>
    public MeasurementPanelViewModel(AcquisitionSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        MeasurementViewModel[] items =
        [
            new(MeasurementKind.PeakFrequency, "Peak frequency", "Hz"),
            new(MeasurementKind.PeakAmplitude, "Peak amplitude", "dBFS"),
            new(MeasurementKind.RmsAmplitude, "RMS amplitude", string.Empty),
            new(MeasurementKind.PeakToPeakAmplitude, "Peak-to-peak", string.Empty),
            new(MeasurementKind.Mean, "Mean", string.Empty),
            new(MeasurementKind.StandardDeviation, "Std deviation", string.Empty),
            new(MeasurementKind.SignalPower, "Signal power", "dBFS"),
            new(MeasurementKind.SignalToNoiseRatio, "SNR", "dB"),
            new(MeasurementKind.FrequencyBinSpacing, "Bin spacing", "Hz"),
            new(MeasurementKind.SampleCount, "Sample count", string.Empty),
        ];

        Items = Array.AsReadOnly(items);
        _byKind = items.ToDictionary(item => item.Kind);

        // Bin spacing is fully determined by configuration, so it is known before any data arrives.
        this[MeasurementKind.FrequencyBinSpacing].Value = settings.BinSpacingHz;
    }

    /// <summary>Gets the readouts in display order.</summary>
    public ReadOnlyCollection<MeasurementViewModel> Items { get; }

    /// <summary>Gets the readout for a measurement.</summary>
    /// <param name="kind">The measurement.</param>
    /// <returns>The corresponding readout.</returns>
    public MeasurementViewModel this[MeasurementKind kind] => _byKind[kind];
}
