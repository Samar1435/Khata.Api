namespace Khata.Api.Application.Common;

public class ResponseResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public IReadOnlyList<string> Errors { get; set; } = Array.Empty<string>();

    public static ResponseResult Ok()
    {
        return new ResponseResult { IsSuccess = true };
    }

    public static ResponseResult Fail(string message)
    {
        return new ResponseResult
        {
            IsSuccess = false,
            ErrorMessage = message,
            Errors = new[] { message }
        };
    }

    public static ResponseResult Fail(IEnumerable<string> errors)
    {
        var list = errors.ToList();
        return new ResponseResult
        {
            IsSuccess = false,
            ErrorMessage = list.FirstOrDefault(),
            Errors = list
        };
    }
}

public class ResponseResult<T> : ResponseResult
{
    public T? Data { get; set; }

    public static ResponseResult<T> Ok(T data)
    {
        return new ResponseResult<T>
        {
            IsSuccess = true,
            Data = data
        };
    }

    public new static ResponseResult<T> Fail(string message)
    {
        return new ResponseResult<T>
        {
            IsSuccess = false,
            ErrorMessage = message,
            Errors = new[] { message }
        };
    }
}
