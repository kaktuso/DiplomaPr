namespace Diploma1.Application.Common;

public class UseCaseResult
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }

    public static UseCaseResult Success() => new() { IsSuccess = true };
    public static UseCaseResult Fail(string error) => new() { IsSuccess = false, Error = error };
}

public class UseCaseResult<T> : UseCaseResult
{
    public T? Value { get; set; }

    public static UseCaseResult<T> Success(T value) => new() { IsSuccess = true, Value = value };
    public new static UseCaseResult<T> Fail(string error) => new() { IsSuccess = false, Error = error };
}
