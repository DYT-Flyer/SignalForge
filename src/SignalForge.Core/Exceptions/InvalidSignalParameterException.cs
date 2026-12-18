namespace SignalForge.Core.Exceptions;

/// <summary>
/// Thrown when a signal or sampling parameter is outside its mathematically valid domain
/// (for example a non-positive sample rate or a non-finite frequency).
/// </summary>
public sealed class InvalidSignalParameterException : SignalForgeException
{
    /// <summary>Initializes a new instance of the <see cref="InvalidSignalParameterException"/> class.</summary>
    public InvalidSignalParameterException()
    {
    }

    /// <summary>Initializes a new instance with a message describing the failure.</summary>
    /// <param name="message">A human-readable description of the failure.</param>
    public InvalidSignalParameterException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance with a message and the underlying cause.</summary>
    /// <param name="message">A human-readable description of the failure.</param>
    /// <param name="innerException">The exception that caused this failure.</param>
    public InvalidSignalParameterException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance identifying the offending parameter and value.</summary>
    /// <param name="parameterName">The name of the invalid parameter.</param>
    /// <param name="actualValue">The rejected value.</param>
    /// <param name="message">A human-readable explanation of the constraint that was violated.</param>
    public InvalidSignalParameterException(string parameterName, object? actualValue, string message)
        : base(message)
    {
        ParameterName = parameterName;
        ActualValue = actualValue;
    }

    /// <summary>Gets the name of the invalid parameter, when known.</summary>
    public string? ParameterName { get; }

    /// <summary>Gets the rejected value, when known.</summary>
    public object? ActualValue { get; }
}
