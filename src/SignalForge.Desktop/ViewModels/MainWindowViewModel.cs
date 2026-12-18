using CommunityToolkit.Mvvm.ComponentModel;
using SignalForge.Core.Configuration;

namespace SignalForge.Desktop.ViewModels;

/// <summary>
/// Root view model for the main window. Composes the panel view models and exposes the
/// active configuration to the view.
/// </summary>
/// <remarks>
/// The view model has no reference to WPF types, so it can be constructed and tested
/// without a dispatcher, window or STA thread.
/// </remarks>
public sealed class MainWindowViewModel : ObservableObject
{
    /// <summary>Initializes a new instance of the <see cref="MainWindowViewModel"/> class.</summary>
    /// <param name="settings">The active acquisition settings.</param>
    /// <param name="status">The status bar view model.</param>
    /// <param name="measurements">The measurement panel view model.</param>
    public MainWindowViewModel(
        AcquisitionSettings settings,
        StatusBarViewModel status,
        MeasurementPanelViewModel measurements)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(status);
        ArgumentNullException.ThrowIfNull(measurements);

        Settings = settings;
        Status = status;
        Measurements = measurements;
    }

    /// <summary>Gets the window title.</summary>
    public string Title { get; } = "SignalForge";

    /// <summary>Gets the active acquisition settings.</summary>
    public AcquisitionSettings Settings { get; }

    /// <summary>Gets the status bar view model.</summary>
    public StatusBarViewModel Status { get; }

    /// <summary>Gets the measurement panel view model.</summary>
    public MeasurementPanelViewModel Measurements { get; }

    /// <summary>Gets the sampling frequency in hertz.</summary>
    public double SampleRateHz => Settings.SampleRate.Hertz;

    /// <summary>Gets the Nyquist frequency in hertz: the upper edge of the displayable spectrum.</summary>
    public double NyquistFrequencyHz => Settings.SampleRate.NyquistFrequency;

    /// <summary>Gets the FFT bin spacing in hertz.</summary>
    public double BinSpacingHz => Settings.BinSpacingHz;

    /// <summary>Gets the duration of one acquisition block in milliseconds.</summary>
    public double BufferDurationMs => Settings.BufferDurationSeconds * 1000.0;
}
