namespace AICleanTemplate.SharedKernel;

/// <summary>
/// Represents the result of an operation that can succeed or fail, providing explicit error handling without exceptions.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string Error { get; }

    public bool IsFailure => !IsSuccess;

    protected Result(bool isSuccess, string error)
    {
        if (isSuccess && error != string.Empty || !isSuccess && error == string.Empty)
            throw new InvalidOperationException();

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new Result(true, string.Empty);
    public static Result Failure(string error) => new Result(false, error);
}

/// <summary>
/// Represents the result of an operation that can succeed with a value or fail with an error message.
/// </summary>
/// <typeparam name="T">The type of value returned on successful operations.</typeparam>
public class Result<T> : Result
{
    private readonly T? _value;

    protected internal Result(T? value, bool isSuccess, string error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result can't be accessed.");

    public static Result<T> Success(T value) => new Result<T>(value, true, string.Empty);
    public new static Result<T> Failure(string error) => new Result<T>(default, false, error);
}
