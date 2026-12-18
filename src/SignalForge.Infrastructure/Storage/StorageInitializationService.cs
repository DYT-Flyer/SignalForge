using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SignalForge.Application.Abstractions;

namespace SignalForge.Infrastructure.Storage;

/// <summary>
/// Hosted service that prepares the data directories when the host starts.
/// </summary>
/// <remarks>
/// <see cref="IHostedService.StartAsync"/> implementations run sequentially during
/// <c>IHost.StartAsync</c>, before the main window is shown, which makes them the right
/// place for fast, mandatory initialization. Failures propagate and abort startup, so
/// the user is told immediately rather than when the first recording is saved.
/// </remarks>
public sealed partial class StorageInitializationService : IHostedService
{
    private readonly IApplicationPaths _paths;
    private readonly ILogger<StorageInitializationService> _logger;

    /// <summary>Initializes a new instance of the <see cref="StorageInitializationService"/> class.</summary>
    /// <param name="paths">The resolved application paths.</param>
    /// <param name="logger">The logger.</param>
    public StorageInitializationService(IApplicationPaths paths, ILogger<StorageInitializationService> logger)
    {
        _paths = paths;
        _logger = logger;
    }

    /// <inheritdoc/>
    public Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            _paths.EnsureDirectoriesExist();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LogDirectoryCreationFailed(ex, _paths.RootDirectory);
            throw;
        }

        LogDataDirectoryReady(_paths.RootDirectory);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    // Source-generated logging: the generator emits a cached, strongly typed delegate,
    // avoiding boxing of arguments and template parsing on every call.
    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "Application data directory: {RootDirectory}")]
    private partial void LogDataDirectoryReady(string rootDirectory);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Critical, Message = "Unable to create application data directory {RootDirectory}")]
    private partial void LogDirectoryCreationFailed(Exception exception, string rootDirectory);
}
