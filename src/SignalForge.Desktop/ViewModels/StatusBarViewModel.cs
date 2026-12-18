using CommunityToolkit.Mvvm.ComponentModel;
using SignalForge.Core.Acquisition;
using SignalForge.Core.Configuration;

namespace SignalForge.Desktop.ViewModels;

/// <summary>
/// State shown in the bottom status bar.
/// </summary>
/// <remarks>
/// Nullable metrics are <see langword="null"/> while no acquisition has produced them;
/// the view renders <see langword="null"/> as an em dash instead of a misleading zero.
/// </remarks>
public sealed partial class StatusBarViewModel : ObservableObject
{
    /// <summary>Initializes a new instance of the <see cref="StatusBarViewModel"/> class.</summary>
    /// <param name="settings">The active acquisition settings.</param>
    public StatusBarViewModel(AcquisitionSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        SampleRateHz = settings.SampleRate.Hertz;
    }

    // [ObservableProperty] on a partial property: the CommunityToolkit.Mvvm source generator
    // writes the backing field and a setter that raises INotifyPropertyChanged.PropertyChanged
    // only when the value actually changes.

    /// <summary>Gets or sets the acquisition lifecycle state.</summary>
    [ObservableProperty]
    public partial AcquisitionState AcquisitionState { get; set; } = AcquisitionState.Idle;

    /// <summary>Gets or sets the active sampling frequency in hertz.</summary>
    [ObservableProperty]
    public partial double SampleRateHz { get; set; }

    /// <summary>Gets or sets the measured processing latency in milliseconds.</summary>
    [ObservableProperty]
    public partial double? ProcessingLatencyMs { get; set; }

    /// <summary>Gets or sets the sample-buffer fill level as a fraction in [0, 1].</summary>
    [ObservableProperty]
    public partial double? BufferUtilization { get; set; }

    /// <summary>Gets or sets the cumulative number of dropped samples.</summary>
    [ObservableProperty]
    public partial long? DroppedSamples { get; set; }

    /// <summary>Gets or sets the measured rendering frame rate in frames per second.</summary>
    [ObservableProperty]
    public partial double? RenderFrameRate { get; set; }
}
