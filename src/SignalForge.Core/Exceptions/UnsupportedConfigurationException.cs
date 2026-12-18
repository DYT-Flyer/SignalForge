namespace SignalForge.Core.Exceptions;

/// <summary>
/// Thrown when a configuration is individually valid but not supported by the
/// current environment or combination of components (for example, a storage
/// location that cannot be resolved on the host operating system).
/// </summary>
public sealed class UnsupportedConfigurationException : SignalForgeException
{
    /// <summary>Initializes a new instance of the <see cref="UnsupportedConfigurationException"/> class.</summary>
    public UnsupportedConfigurationException()
    {
    }

    /// <summary>Initializes a new instance with a message describing the failure.</summary>
    /// <param name="message">A human-readable description of the failure.</param>
    public UnsupportedConfigurationException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with a message and the underlying cause.</summary>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <param name="innerException">The exception that caused this failure.</param>
    public UnsupportedConfigurationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
