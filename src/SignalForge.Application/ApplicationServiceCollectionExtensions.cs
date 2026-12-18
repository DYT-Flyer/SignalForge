using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SignalForge.Application.Configuration;
using SignalForge.Core.Configuration;

namespace SignalForge.Application;

/// <summary>
/// Registers Application-layer services with the dependency injection container.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Adds SignalForge application services and binds their configuration sections.
    /// </summary>
    /// <remarks>
    /// Requires an <c>IConfiguration</c> to be registered (the .NET generic host does this).
    /// Options are validated eagerly at host start (<c>ValidateOnStart</c>) so an invalid
    /// <c>appsettings.json</c> fails fast with a clear message instead of surfacing later
    /// on a worker thread mid-acquisition.
    /// </remarks>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddSignalForgeApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddOptions<AcquisitionOptions>()
            .BindConfiguration(AcquisitionOptions.SectionName)
            .ValidateOnStart();
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<AcquisitionOptions>, AcquisitionOptionsValidator>());

        // Downstream consumers depend on the immutable record, not on IOptions<T>.
        services.TryAddSingleton<AcquisitionSettings>(
            provider => provider.GetRequiredService<IOptions<AcquisitionOptions>>().Value.ToSettings());

        return services;
    }
}
