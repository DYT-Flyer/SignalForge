namespace SignalForge.Infrastructure.Storage;

/// <summary>
/// Storage configuration bound from the <c>"Storage"</c> configuration section.
/// </summary>
public sealed class StorageOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Storage";

    /// <summary>
    /// Gets or sets an absolute directory that overrides the default data location.
    /// When <see langword="null"/> or empty, data is stored under the operating system's
    /// per-user local application-data folder (e.g. <c>%LOCALAPPDATA%\SignalForge</c> on Windows).
    /// </summary>
    public string? DataDirectory { get; set; }
}
