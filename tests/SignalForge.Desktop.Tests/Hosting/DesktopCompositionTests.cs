using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SignalForge.Application;
using SignalForge.Desktop.Hosting;
using SignalForge.Desktop.ViewModels;
using SignalForge.Desktop.Views;
using SignalForge.Infrastructure;

namespace SignalForge.Desktop.Tests.Hosting;

public sealed class DesktopCompositionTests
{
    [Fact]
    public void FullContainer_ValidatesOnBuild()
    {
        // ValidateOnBuild walks every registration's constructor graph without instantiating
        // it, so this verifies MainWindow is resolvable without creating a WPF window.
        using ServiceProvider provider = BuildProvider();

        Assert.NotNull(provider.GetService<IServiceProviderIsService>());
        Assert.True(provider.GetRequiredService<IServiceProviderIsService>().IsService(typeof(MainWindow)));
    }

    [Fact]
    public void ViewModels_AreSingletonsSharedAcrossTheWindow()
    {
        using ServiceProvider provider = BuildProvider();

        var main = provider.GetRequiredService<MainWindowViewModel>();

        Assert.Same(provider.GetRequiredService<StatusBarViewModel>(), main.Status);
        Assert.Same(provider.GetRequiredService<MeasurementPanelViewModel>(), main.Measurements);
    }

    private static ServiceProvider BuildProvider()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Storage:DataDirectory", System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SignalForge.Tests", "desktop"))])
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton(configuration);
        services.AddLogging();
        services.AddSignalForgeApplication().AddSignalForgeInfrastructure().AddSignalForgeDesktop();

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }
}
