using CommunityToolkit.Mvvm.ComponentModel;

namespace SignalForge.Desktop.ViewModels;

/// <summary>
/// One labelled numeric readout in the measurement panel.
/// </summary>
public sealed partial class MeasurementViewModel : ObservableObject
{
    /// <summary>Initializes a new instance of the <see cref="MeasurementViewModel"/> class.</summary>
    /// <param name="kind">Identifies which measurement this readout displays.</param>
    /// <param name="label">The display label.</param>
    /// <param name="unit">The display unit; empty for dimensionless (full-scale-normalized) values.</param>
    public MeasurementViewModel(MeasurementKind kind, string label, string unit)
    {
        Kind = kind;
        Label = label;
        Unit = unit;
    }

    /// <summary>Gets the measurement identifier.</summary>
    public MeasurementKind Kind { get; }

    /// <summary>Gets the display label.</summary>
    public string Label { get; }

    /// <summary>Gets the display unit.</summary>
    public string Unit { get; }

    /// <summary>Gets or sets the current value, or <see langword="null"/> when not yet measured.</summary>
    [ObservableProperty]
    public partial double? Value { get; set; }
}
