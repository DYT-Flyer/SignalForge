using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SignalForge.Application;
using SignalForge.Application.Abstractions;
using SignalForge.Core.Configuration;
using SignalForge.Infrastructure;

namespace SignalForge.IntegrationTests;

public sealed class CompositionTests : IDisposable
{
    private readonly TemporaryDirectory _dataDirectory = new();

    public void Dispose() => _dataDirectory.Dispose();

    [Fact]
    public void Container_WithDefaults_ValidatesAndResolvesSettings()
    {
        using ServiceProvider provider = BuildProvider([]);

        var settings = provider.GetRequiredService<AcquisitionSettings>();

        Assert.Equal(48_000.0, settings.SampleRate.Hertz);
        Assert.Equal(4096, settings.BufferSize);
        Assert.Equal(4096, settings.FftSize.Length);
        Assert.Equal(60, settings.TargetFrameRate);
    }

    [Fact]
    public void Container_BindsConfigurationOverrides()
    {
        using ServiceProvider provider = BuildProvider(new()
        {
            ["Acquisition:SampleRateHz"] = "96000",
            ["Acquisition:FftSize"] = "16384",
        });

        var settings = provider.GetRequiredService<AcquisitionSettings>();

        Assert.Equal(96_000.0, settings.SampleRate.Hertz);
        Assert.Equal(16_384, settings.FftSize.Length);
    }

    [Fact]
    public void StartupValidator_InvalidConfiguration_ReportsEveryFailure()
    {
        using ServiceProvider provider = BuildProvider(new()
        {
            ["Acquisition:FftSize"] = "1000",
            ["Acquisition:TargetFrameRate"] = "500",
        });

        var exception = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IStartupValidator>().Validate());

        Assert.Equal(2, exception.Failures.Count());
    }

    [Fact]
    public void Paths_UseConfiguredDataDirectory()
    {
        using ServiceProvider provider = BuildProvider([]);

        var paths = provider.GetRequiredService<IApplicationPaths>();

        Assert.Equal(_dataDirectory.Path, paths.RootDirectory);
        Assert.StartsWith(_dataDirectory.Path, paths.RecordingsDirectory, StringComparison.Ordinal);
        Assert.StartsWith(_dataDirectory.Path, paths.DatabaseFilePath, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Host_StartAndStop_CreatesDataDirectories()
    {
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Configuration.AddInMemoryCollection(BaseSettings());
        builder.Services.AddLogging().AddSignalForgeApplication().AddSignalForgeInfrastructure();
        using IHost host = builder.Build();

        await host.StartAsync(TestContext.Current.CancellationToken);
        var paths = host.Services.GetRequiredService<IApplicationPaths>();
        bool rootCreated = Directory.Exists(paths.RootDirectory);
        bool recordingsCreated = Directory.Exists(paths.RecordingsDirectory);
        await host.StopAsync(TestContext.Current.CancellationToken);

        Assert.True(rootCreated);
        Assert.True(recordingsCreated);
    }

    [Fact]
    public async Task Host_InvalidConfiguration_FailsToStart()
    {
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Configuration.AddInMemoryCollection(BaseSettings());
        builder.Configuration.AddInMemoryCollection([new("Acquisition:SampleRateHz", "-1")]);
        builder.Services.AddLogging().AddSignalForgeApplication().AddSignalForgeInfrastructure();
        using IHost host = builder.Build();

        await Assert.ThrowsAsync<OptionsValidationException>(
            () => host.StartAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public void RelativeDataDirectory_IsRejected()
    {
        using ServiceProvider provider = BuildProvider(new() { ["Storage:DataDirectory"] = "relative/path" });

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IApplicationPaths>());
    }

    private ServiceProvider BuildProvider(Dictionary<string, string?> overrides)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(BaseSettings())
            .AddInMemoryCollection(overrides)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton(configuration);
        services.AddLogging();
        services.AddSignalForgeApplication().AddSignalForgeInfrastructure();

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    private Dictionary<string, string?> BaseSettings() => new()
    {
        ["Storage:DataDirectory"] = _dataDirectory.Path,
    };
}
