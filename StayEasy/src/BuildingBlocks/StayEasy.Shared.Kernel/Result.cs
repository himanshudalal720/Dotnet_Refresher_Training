namespace StayEasy.Shared.Kernel;

/// <summary>
/// Discriminated union representing the outcome of an operation.
/// Use <see cref="Success(T)"/> to wrap a successful result and
/// <see cref="Failure(string)"/> to represent an error without throwing exceptions.
/// </summary>
/// <typeparam name="T">The type of the value produced on success.</typeparam>
public sealed class Result<T>
{
    /// <summary>Gets a value indicating whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets the value produced by the operation.
    /// Only meaningful when <see cref="IsSuccess"/> is <c>true</c>.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Gets the error message describing why the operation failed.
    /// Only meaningful when <see cref="IsSuccess"/> is <c>false</c>.
    /// </summary>
    public string? Error { get; }

    // Success constructor
    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
    }

    // Failure constructor
    private Result(string error)
    {
        IsSuccess = false;
        Error = error;
    }

    /// <summary>Creates a successful result wrapping the given value.</summary>
    public static Result<T> Success(T value) => new(value);

    /// <summary>Creates a failed result with the given error message.</summary>
    public static Result<T> Failure(string error) => new(error);
}
