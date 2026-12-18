namespace SignalForge.IntegrationTests;

/// <summary>
/// A uniquely named directory under the system temp folder, deleted on dispose.
/// Keeps file-system tests isolated from each other and from the user's real data.
/// </summary>
internal sealed class TemporaryDirectory : IDisposable
{
    public TemporaryDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "SignalForge.Tests", Guid.NewGuid().ToString("N"));
    }

    public string Path { get; }

    public void Dispose()
    {
        if (Directory.Exists(Path))
        {
            Directory.Delete(Path, recursive: true);
        }
    }
}
