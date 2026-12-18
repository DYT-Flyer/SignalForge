namespace SignalForge.Core.Exceptions;

/// <summary>
/// Base type for all domain-specific failures raised by SignalForge.
/// </summary>
/// <remarks>
/// A common base lets the presentation layer distinguish expected, user-correctable
/// domain errors (show a friendly message) from unexpected programming faults
/// (log with full diagnostics and treat as a defect).
/// </remarks>
public class SignalForgeException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="SignalForgeException"/> class.</summary>
    public SignalForgeException()
    {
    }

    /// <summary>Initializes a new instance with a message describing the failure.</summary>
    /// <param name="message">A human-readable description of the failure.</param>
    public SignalForgeException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with a message and the underlying cause.</summary>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <param name="innerException">The exception that caused this failure.</param>
    public SignalForgeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
