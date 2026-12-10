namespace Maseya.Snes;

using System;

using Properties;

/// <summary>
/// The exception that is thrown when an argument is NaN.
/// </summary>
public class NaNArgumentException : ArgumentException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NaNArgumentException"/>
    /// class.
    /// </summary>
    public NaNArgumentException()
        : this(null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NaNArgumentException"/>
    /// class with the name of the parameter that caused this exception.
    /// </summary>
    /// <param name="paramName">
    /// The name of the parameter that caused this exception.
    /// </param>
    public NaNArgumentException(string? paramName)
        : base(Resources.InvalidNaNValue, paramName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NaNArgumentException"/>
    /// class with a specified error message and a reference to the inner
    /// exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">
    /// The error message that explains the reason for this exception.
    /// </param>
    /// <param name="innerException">
    /// The exception that is the cause of the current exception, or
    /// <see langword="null"/> if no inner exception is specified.
    /// </param>
    public NaNArgumentException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NaNArgumentException"/>
    /// class with a specified error message and the name of the parameter that
    /// caused this exception.
    /// </summary>
    /// <param name="message">
    /// The error message that explains the reason for this exception.
    /// </param>
    /// <param name="paramName">
    /// The name of the parameter that caused this exception.
    /// </param>
    public NaNArgumentException(string? message, string? paramName)
        : base(message, paramName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NaNArgumentException"/>
    /// class with a specified error message, parameter name, and a reference
    /// to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">
    /// The error message that explains the reason for this exception.
    /// </param>
    /// <param name="paramName">
    /// The name of the parameter that caused this exception.
    /// </param>
    /// <param name="innerException">
    /// The exception that is the cause of the current exception, or
    /// <see langword="null"/> if no inner exception is specified.
    /// </param>
    public NaNArgumentException(
        string? message, string? paramName,
        Exception? innerException)
        : base(message, paramName, innerException)
    {
    }
}
