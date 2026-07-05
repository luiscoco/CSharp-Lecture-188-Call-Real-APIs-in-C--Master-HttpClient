using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt21_LoggingFriendlyClient;

public interface ITaskApiClient
{
    Task<IReadOnlyList<TaskDto>> GetTasksAsync(CancellationToken cancellationToken);

    Task<ApiResult<TaskDto>> GetTaskByIdAsync(int id, CancellationToken cancellationToken);

    Task<ApiResult<CreateTaskResponse>> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken);
}
