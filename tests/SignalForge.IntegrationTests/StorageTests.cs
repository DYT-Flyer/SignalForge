using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SignalForge.Infrastructure.Storage;

namespace SignalForge.IntegrationTests;

public sealed class StorageTests : IDisposable
{
    private readonly TemporaryDirectory _temporary = new();

    public void Dispose() => _temporary.Dispose();

    [Fact]
    public void Paths_WithoutOverride_UsePerUserApplicationData()
    {
        var paths = new ApplicationPaths(Options.Create(new StorageOptions()));

        string expectedRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
            ApplicationPaths.ApplicationDirectoryName);
        Assert.Equal(expectedRoot, paths.RootDirectory);
    }

    [Fact]
    public void EnsureDirectoriesExist_IsIdempotent()
    {
        var paths = new ApplicationPaths(Options.Create(new StorageOptions { DataDirectory = _temporary.Path }));

        paths.EnsureDirectoriesExist();
        paths.EnsureDirectoriesExist();

        Assert.True(Directory.Exists(paths.RecordingsDirectory));
    }

    [Fact]
    public async Task Initialization_WhenDirectoryCannotBeCreated_PropagatesIOException()
    {
        // A regular file occupying the data-directory path makes CreateDirectory fail
        // deterministically on every operating system.
        Directory.CreateDirectory(_temporary.Path);
        string blockedPath = Path.Combine(_temporary.Path, "occupied");
        await File.WriteAllTextAsync(blockedPath, "not a directory", TestContext.Current.CancellationToken);

        var paths = new ApplicationPaths(Options.Create(new StorageOptions { DataDirectory = blockedPath }));
        var service = new StorageInitializationService(paths, NullLogger<StorageInitializationService>.Instance);

        await Assert.ThrowsAsync<IOException>(() => service.StartAsync(TestContext.Current.CancellationToken));
    }
}
