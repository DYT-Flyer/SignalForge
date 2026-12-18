using Microsoft.Extensions.Options;
using SignalForge.Application.Abstractions;
using SignalForge.Core.Exceptions;

namespace SignalForge.Infrastructure.Storage;

/// <summary>
/// File-system implementation of <see cref="IApplicationPaths"/>.
/// </summary>
public sealed class ApplicationPaths : IApplicationPaths
{
    /// <summary>The directory name used beneath the per-user application-data folder.</summary>
    public const string ApplicationDirectoryName = "SignalForge";

    private const string RecordingsDirectoryName = "Recordings";
    private const string DatabaseFileName = "signalforge.db";

    /// <summary>Initializes a new instance of the <see cref="ApplicationPaths"/> class.</summary>
    /// <param name="options">The validated storage options.</param>
    /// <exception cref="UnsupportedConfigurationException">
    /// No data directory is configured and the operating system does not expose a
    /// per-user application-data folder (possible in minimal containers).
    /// </exception>
    public ApplicationPaths(IOptions<StorageOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        string? configured = options.Value.DataDirectory;
        RootDirectory = string.IsNullOrWhiteSpace(configured)
            ? ResolveDefaultRoot()
            : Path.GetFullPath(configured);
        RecordingsDirectory = Path.Combine(RootDirectory, RecordingsDirectoryName);
        DatabaseFilePath = Path.Combine(RootDirectory, DatabaseFileName);
    }

    /// <inheritdoc/>
    public string RootDirectory { get; }

    /// <inheritdoc/>
    public string RecordingsDirectory { get; }

    /// <inheritdoc/>
    public string DatabaseFilePath { get; }

    /// <inheritdoc/>
    public void EnsureDirectoriesExist()
    {
        // CreateDirectory is idempotent and creates intermediate directories as needed.
        Directory.CreateDirectory(RootDirectory);
        Directory.CreateDirectory(RecordingsDirectory);
    }

    private static string ResolveDefaultRoot()
    {
        string localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.DoNotVerify);

        if (string.IsNullOrEmpty(localAppData))
        {
            throw new UnsupportedConfigurationException(
                $"The operating system does not provide a per-user application data folder. " +
                $"Set {StorageOptions.SectionName}:{nameof(StorageOptions.DataDirectory)} to an absolute path.");
        }

        return Path.Combine(localAppData, ApplicationDirectoryName);
    }
}
