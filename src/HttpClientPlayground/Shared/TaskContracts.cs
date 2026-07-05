using System.Net;

namespace HttpClientPlayground.Shared;

public sealed record TaskDto(int UserId, int Id, string Title, bool Completed);

public sealed record CreateTaskRequest(string Title, bool Completed, int UserId);

public sealed record CreateTaskResponse(int UserId, int Id, string Title, bool Completed);

public sealed record ApiResult<T>(
    bool IsSuccess,
    HttpStatusCode? StatusCode,
    T? Value,
    string? ErrorMessage)
{
    public static ApiResult<T> Success(HttpStatusCode statusCode, T value) =>
        new(true, statusCode, value, null);

    public static ApiResult<T> Failure(HttpStatusCode? statusCode, string errorMessage) =>
        new(false, statusCode, default, errorMessage);
}
