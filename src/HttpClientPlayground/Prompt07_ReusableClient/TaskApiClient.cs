using System.Net;
using System.Net.Http.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt07_ReusableClient;

public sealed class TaskApiClient(HttpClient httpClient) : ITaskApiClient
{
    public async Task<IReadOnlyList<TaskDto>> GetTasksAsync(CancellationToken cancellationToken)
    {
        // API calls should be isolated in a client class so Program.cs stays focused on application flow.
        // Passing CancellationToken down lets the caller stop waiting if the operation is no longer needed.
        var tasks = await httpClient.GetFromJsonAsync<List<TaskDto>>(ApiConstants.TodosPath, cancellationToken);
        return tasks ?? [];
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"{ApiConstants.TodosPath}/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TaskDto>(cancellationToken);
    }

    public async Task<CreateTaskResponse> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(ApiConstants.TodosPath, request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<CreateTaskResponse>(cancellationToken);
        return created ?? throw new InvalidOperationException("The API returned an empty create-task response.");
    }
}
