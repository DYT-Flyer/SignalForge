namespace SignalForge.Core.Acquisition;

/// <summary>
/// Lifecycle state of a signal acquisition session.
/// </summary>
public enum AcquisitionState
{
    /// <summary>No acquisition is running; the session can be started.</summary>
    Idle = 0,

    /// <summary>Samples are being acquired and processed.</summary>
    Running,

    /// <summary>Acquisition is suspended and can be resumed without losing configuration.</summary>
    Paused,

    /// <summary>A stop was requested; in-flight buffers are being drained.</summary>
    Stopping,

    /// <summary>Acquisition terminated because of an unrecoverable error.</summary>
    Faulted,
}
