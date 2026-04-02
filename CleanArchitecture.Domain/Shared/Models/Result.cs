using Newtonsoft.Json;

namespace CleanArchitecture.Domain.Shared.Models;

public class ErrorDetail
{
    [JsonProperty("code")]
    public string Code { get; init; }

    [JsonProperty("message")]
    public string Message { get; init; }

    [JsonProperty("field")]
    public string? Field { get; init; }

    public ErrorDetail(string code, string message, string? field = null)
    {
        Code = code;
        Message = message;
        Field = field;
    }
}

public class Result
{
    [JsonProperty("isSuccess")]
    public bool IsSuccess { get; protected set; }

    [JsonIgnore]
    public int StatusCode { get; protected set; }

    [JsonProperty("message")]
    public string? Message { get; protected set; }

    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; protected set; }

    protected Result() { }

    public static Result Ok(string? message = null, int statusCode = 200)
        => new Result { IsSuccess = true, StatusCode = statusCode, Message = message };

    public static Result Fail(string? message = null, int statusCode = 400)
        => new Result { IsSuccess = false, StatusCode = statusCode, Message = message };

    public static Result Fail(string message, List<ErrorDetail> errors, int statusCode = 400)
        => new Result { IsSuccess = false, StatusCode = statusCode, Message = message, Errors = errors };

    public static Result Exception(string message, List<ErrorDetail>? errors = null, int statusCode = 500)
        => new Result { IsSuccess = false, StatusCode = statusCode, Message = message, Errors = errors };
}

public class Result<T> : Result
{
    [JsonProperty("data")]
    public T? Data { get; protected set; }

    protected Result() { }

    public static Result<T> Ok(T value, string? message = null, int statusCode = 200)
    {
        return new Result<T>
        {
            IsSuccess = true,
            StatusCode = statusCode,
            Message = message,
            Data = value
        };
    }

    public static new Result<T> Fail(string? message = null, int statusCode = 400)
    {
        return new Result<T>
        {
            IsSuccess = false,
            StatusCode = statusCode,
            Message = message,
            Data = default
        };
    }

    public static new Result<T> Fail(string message, List<ErrorDetail> errors, int statusCode = 400)
    {
        return new Result<T>
        {
            IsSuccess = false,
            StatusCode = statusCode,
            Message = message,
            Errors = errors,
            Data = default
        };
    }
    public static Result<T> Fail(T value, string? message = null, int statusCode = 400)
    {
        return new Result<T>
        {
            IsSuccess = false,
            StatusCode = statusCode,
            Message = message,
            Data = value
        };
    }

    public static new Result<T> Exception(string message, List<ErrorDetail>? errors = null, int statusCode = 500)
    {
        return new Result<T>
        {
            IsSuccess = false,
            StatusCode = statusCode,
            Message = message,
            Errors = errors,
            Data = default
        };
    }
}
