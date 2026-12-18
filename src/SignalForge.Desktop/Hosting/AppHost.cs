using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SignalForge.Application;
using SignalForge.Infrastructure;

namespace SignalForge.Desktop.Hosting;

/// <summary>
/// The composition root: the single place where every layer's services are assembled.
/// </summary>
internal static class AppHost
{
    /// <summary>Builds the generic host for the desktop application.</summary>
    /// <param name="args">Command-line arguments; they override <c>appsettings.json</c> values
    /// (e.g. <c>--Acquisition:SampleRateHz 96000</c>).</param>
    /// <returns>A built, not yet started, host.</returns>
    public static IHost Build(string[] args)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,

            // The default content root is the current working directory, which for a desktop
            // app depends on how it was launched. Anchor configuration files to the executable.
            ContentRootPath = AppContext.BaseDirectory,
        });

        builder.Services
            .AddSignalForgeApplication()
            .AddSignalForgeInfrastructure()
            .AddSignalForgeDesktop();

        // Verify at build time that every registered service's dependencies can be resolved,
        // and that no singleton captures a scoped service. By default the host enables these
        // checks only in the Development environment; SignalForge always enables them.
        builder.ConfigureContainer(new DefaultServiceProviderFactory(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        }));

        return builder.Build();
    }
}
