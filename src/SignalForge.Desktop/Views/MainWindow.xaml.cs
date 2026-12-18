using SignalForge.Desktop.ViewModels;
using SignalForge.Desktop.Visualization;

namespace SignalForge.Desktop.Views;

/// <summary>
/// The main instrument window.
/// </summary>
/// <remarks>
/// Code-behind is limited to view-only concerns that cannot be expressed in XAML, such as
/// configuring ScottPlot controls. All state and behavior live in <see cref="MainWindowViewModel"/>.
/// </remarks>
public partial class MainWindow : System.Windows.Window
{
    /// <summary>Reference level for the spectrum axis: 0 dBFS is a full-scale sinusoid.</summary>
    private const double SpectrumTopDecibels = 0.0;

    /// <summary>Initial spectrum floor; 120 dB covers the ~98 dB dynamic range of 16-bit audio with margin.</summary>
    private const double SpectrumFloorDecibels = -120.0;

    /// <summary>Initial waterfall history length shown on the time axis.</summary>
    private const double WaterfallHistorySeconds = 10.0;

    /// <summary>Fraction of the screen work area the window may occupy on first launch.</summary>
    private const double MaximumWorkAreaFraction = 0.92;

    /// <summary>Initializes a new instance of the <see cref="MainWindow"/> class.</summary>
    /// <param name="viewModel">The window's view model, supplied by dependency injection.</param>
    public MainWindow(MainWindowViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        InitializeComponent();
        DataContext = viewModel;
        FitToWorkArea();
        ConfigurePlots(viewModel);
    }

    /// <inheritdoc/>
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        // The HWND exists only from this point on.
        NativeMethods.TryEnableDarkTitleBar(new System.Windows.Interop.WindowInteropHelper(this).Handle);
    }

    /// <summary>
    /// Shrinks the preferred size so the whole window is visible on small or highly scaled
    /// displays (e.g. 1920×1080 at 150 % scaling offers only 1280×720 device-independent pixels).
    /// </summary>
    private void FitToWorkArea()
    {
        System.Windows.Rect workArea = System.Windows.SystemParameters.WorkArea;
        Width = Math.Min(Width, workArea.Width * MaximumWorkAreaFraction);
        Height = Math.Min(Height, workArea.Height * MaximumWorkAreaFraction);
    }

    private void ConfigurePlots(MainWindowViewModel viewModel)
    {
        double nyquist = viewModel.NyquistFrequencyHz;

        PlotTheme.Apply(TimeDomainPlot.Plot, xLabel: "Time (ms)", yLabel: "Amplitude (FS)");
        TimeDomainPlot.Plot.Axes.SetLimits(0, viewModel.BufferDurationMs, -1.1, 1.1);
        TimeDomainPlot.Refresh();

        PlotTheme.Apply(SpectrumPlot.Plot, xLabel: "Frequency (Hz)", yLabel: "Magnitude (dBFS)");
        SpectrumPlot.Plot.Axes.SetLimits(0, nyquist, SpectrumFloorDecibels, SpectrumTopDecibels);
        SpectrumPlot.Refresh();

        PlotTheme.Apply(WaterfallPlot.Plot, xLabel: "Frequency (Hz)", yLabel: "Time (s)");
        WaterfallPlot.Plot.Axes.SetLimits(0, nyquist, 0, WaterfallHistorySeconds);
        WaterfallPlot.Refresh();
    }
}
