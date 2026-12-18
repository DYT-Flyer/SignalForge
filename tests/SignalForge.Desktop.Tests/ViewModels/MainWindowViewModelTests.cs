using System.ComponentModel;
using SignalForge.Core.Acquisition;
using SignalForge.Core.Configuration;
using SignalForge.Core.Signals;
using SignalForge.Desktop.ViewModels;

namespace SignalForge.Desktop.Tests.ViewModels;

/// <summary>
/// View models are plain objects: these tests construct them directly, with no window,
/// dispatcher or STA thread, which is the practical payoff of MVVM.
/// </summary>
public sealed class MainWindowViewModelTests
{
    private static readonly AcquisitionSettings s_settings =
        new(new SampleRate(48_000.0), 4800, new FftSize(4096), 60);

    [Fact]
    public void ExposesDerivedConfiguration()
    {
        MainWindowViewModel viewModel = CreateViewModel();

        Assert.Equal("SignalForge", viewModel.Title);
        Assert.Equal(48_000.0, viewModel.SampleRateHz);
        Assert.Equal(24_000.0, viewModel.NyquistFrequencyHz);
        Assert.Equal(11.71875, viewModel.BinSpacingHz, 1e-12);
        Assert.Equal(100.0, viewModel.BufferDurationMs, 1e-9);
    }

    [Fact]
    public void StatusBar_StartsIdleWithNoRuntimeMetrics()
    {
        StatusBarViewModel status = CreateViewModel().Status;

        Assert.Equal(AcquisitionState.Idle, status.AcquisitionState);
        Assert.Equal(48_000.0, status.SampleRateHz);
        Assert.Null(status.ProcessingLatencyMs);
        Assert.Null(status.BufferUtilization);
        Assert.Null(status.DroppedSamples);
        Assert.Null(status.RenderFrameRate);
    }

    [Fact]
    public void StatusBar_RaisesPropertyChangedOnlyWhenValueChanges()
    {
        var status = new StatusBarViewModel(s_settings);
        var raised = new List<string?>();
        status.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        status.AcquisitionState = AcquisitionState.Running;
        status.AcquisitionState = AcquisitionState.Running; // unchanged: no notification

        Assert.Equal([nameof(StatusBarViewModel.AcquisitionState)], raised);
    }

    [Fact]
    public void Measurements_ListsAllReadoutsInDisplayOrder()
    {
        MeasurementPanelViewModel measurements = CreateViewModel().Measurements;

        Assert.Equal(Enum.GetValues<MeasurementKind>(), measurements.Items.Select(item => item.Kind));
    }

    [Fact]
    public void Measurements_OnlyConfigurationDerivedValuesAreKnownBeforeAcquisition()
    {
        MeasurementPanelViewModel measurements = CreateViewModel().Measurements;

        Assert.Equal(11.71875, measurements[MeasurementKind.FrequencyBinSpacing].Value);
        Assert.All(
            measurements.Items.Where(item => item.Kind != MeasurementKind.FrequencyBinSpacing),
            item => Assert.Null(item.Value));
    }

    [Fact]
    public void Measurement_ValueChange_RaisesPropertyChanged()
    {
        var measurement = new MeasurementViewModel(MeasurementKind.RmsAmplitude, "RMS amplitude", string.Empty);
        PropertyChangedEventArgs? args = null;
        measurement.PropertyChanged += (_, e) => args = e;

        measurement.Value = 0.707;

        Assert.Equal(nameof(MeasurementViewModel.Value), args?.PropertyName);
    }

    private static MainWindowViewModel CreateViewModel() =>
        new(s_settings, new StatusBarViewModel(s_settings), new MeasurementPanelViewModel(s_settings));
}
