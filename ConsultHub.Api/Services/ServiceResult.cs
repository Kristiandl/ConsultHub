namespace ConsultHub.Api.Services;

public enum ServiceError { None, NotFound, Invalid, Conflict }

public class ServiceResult<T>
{
    public T? Value { get; private init; }
    public ServiceError Error { get; private init; }
    public string? Message { get; private init; }

    public static ServiceResult<T> Ok(T value) => new() { Value = value };
    public static ServiceResult<T> Fail(ServiceError error, string message) =>
        new() { Error = error, Message = message };
}