namespace SignalForge.Application.Abstractions;

/// <summary>
/// Resolves the per-user locations where SignalForge stores its database, recordings and presets.
/// </summary>
/// <remarks>
/// This is a <i>port</i> in the Clean Architecture sense: the Application layer states what it
/// needs, and the Infrastructure layer supplies an implementation bound to the real file system.
/// Paths are never hard-coded; they derive from configuration or the operating system's
/// per-user application-data folder.
/// </remarks>
public interface IApplicationPaths
{
    /// <summary>Gets the absolute root directory for all SignalForge data.</summary>
    string RootDirectory { get; }

    /// <summary>Gets the absolute directory that holds sample recording files.</summary>
    string RecordingsDirectory { get; }

    /// <summary>Gets the absolute path of the SQLite session database file.</summary>
    string DatabaseFilePath { get; }

    /// <summary>Creates the data directories if they do not already exist.</summary>
    /// <exception cref="IOException">A directory could not be created.</exception>
    /// <exception cref="UnauthorizedAccessException">The process lacks permission to create a directory.</exception>
    void EnsureDirectoriesExist();
}
