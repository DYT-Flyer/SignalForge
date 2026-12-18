using Microsoft.Extensions.DependencyInjection;
using SignalForge.Desktop.Services;
using SignalForge.Desktop.ViewModels;
using SignalForge.Desktop.Views;

namespace SignalForge.Desktop.Hosting;

/// <summary>
/// Registers presentation-layer services, views and view models.
/// </summary>
internal static class DesktopServiceCollectionExtensions
{
    /// <summary>Adds SignalForge desktop services to the container.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddSignalForgeDesktop(this IServiceCollection services)
    {
        services.AddSingleton<GlobalExceptionHandler>();

        // The main window and its view models live for the whole application session.
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<StatusBarViewModel>();
        services.AddSingleton<MeasurementPanelViewModel>();
        services.AddSingleton<MainWindow>();

        return services;
    }
}
