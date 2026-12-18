using ScottPlot;

namespace SignalForge.Desktop.Visualization;

/// <summary>
/// Applies the SignalForge instrument theme to ScottPlot plots.
/// </summary>
/// <remarks>
/// ScottPlot renders through SkiaSharp rather than WPF, so it cannot consume XAML brushes.
/// These colors mirror the role-named entries in <c>Themes/Colors.xaml</c>.
/// </remarks>
internal static class PlotTheme
{
    private static readonly Color s_figureBackground = Color.FromHex("#1B1E21");
    private static readonly Color s_dataBackground = Color.FromHex("#141618");
    private static readonly Color s_axis = Color.FromHex("#8E969D");
    private static readonly Color s_majorGrid = Color.FromHex("#2A2F34");
    private static readonly Color s_minorGrid = Color.FromHex("#1F2327");

    /// <summary>Applies the theme and axis labels to <paramref name="plot"/>.</summary>
    /// <param name="plot">The plot to style.</param>
    /// <param name="xLabel">The horizontal axis label, including units.</param>
    /// <param name="yLabel">The vertical axis label, including units.</param>
    public static void Apply(Plot plot, string xLabel, string yLabel)
    {
        ArgumentNullException.ThrowIfNull(plot);

        plot.FigureBackground.Color = s_figureBackground;
        plot.DataBackground.Color = s_dataBackground;
        plot.Axes.Color(s_axis);
        plot.Grid.MajorLineColor = s_majorGrid;
        plot.Grid.MinorLineColor = s_minorGrid;
        plot.Grid.MinorLineWidth = 1;

        plot.XLabel(xLabel, size: 12);
        plot.YLabel(yLabel, size: 12);
    }
}
