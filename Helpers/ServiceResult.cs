namespace TaskManagement.Api.Helpers;

public enum ResultKind { Ok, BadRequest, NotFound }

public class ServiceResult<T>
{
    public ResultKind Kind { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }

    public static ServiceResult<T> Ok(T data) => new() { Kind = ResultKind.Ok, Data = data };
    public static ServiceResult<T> BadRequest(string error) => new() { Kind = ResultKind.BadRequest, Error = error };
    public static ServiceResult<T> NotFound(string error) => new() { Kind = ResultKind.NotFound, Error = error };
}
