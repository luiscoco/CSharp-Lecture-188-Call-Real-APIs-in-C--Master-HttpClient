using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt07_ReusableClient;

public interface ITaskApiClient
{
    Task<IReadOnlyList<TaskDto>> GetTasksAsync(CancellationToken cancellationToken);

    Task<TaskDto?> GetTaskByIdAsync(int id, CancellationToken cancellationToken);

    Task<CreateTaskResponse> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken);
}
