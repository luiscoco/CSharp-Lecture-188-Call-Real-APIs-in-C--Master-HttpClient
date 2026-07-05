using System.Net.Http.Json;
using HttpClientPlayground.Shared;
using Microsoft.Extensions.Logging;

namespace HttpClientPlayground.Prompt21_LoggingFriendlyClient;

public sealed class TaskApiClient(HttpClient httpClient, ILogger<TaskApiClient> logger) : ITaskApiClient
{
    public async Task<IReadOnlyList<TaskDto>> GetTasksAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Request starting: GET tasks.");

        using var response = await httpClient.GetAsync(ApiConstants.TodosPath, cancellationToken);
        logger.LogInformation("Status code received: {StatusCode}.", (int)response.StatusCode);

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<TaskDto>>(cancellationToken) ?? [];
    }

    public async Task<ApiResult<TaskDto>> GetTaskByIdAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Request starting: GET task by id.");

            using var response = await httpClient.GetAsync($"{ApiConstants.TodosPath}/{id}", cancellationToken);
            logger.LogInformation("Status code received: {StatusCode}.", (int)response.StatusCode);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Expected error response received: {StatusCode}.", (int)response.StatusCode);
                return ApiResult<TaskDto>.Failure(response.StatusCode, $"Task {id} could not be loaded.");
            }

            var task = await response.Content.ReadFromJsonAsync<TaskDto>(cancellationToken);
            return task is null
                ? ApiResult<TaskDto>.Failure(response.StatusCode, "The response body was empty.")
                : ApiResult<TaskDto>.Success(response.StatusCode, task);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogError(ex, "Unexpected exception while loading task.");
            return ApiResult<TaskDto>.Failure(null, ex.Message);
        }
    }

    public async Task<ApiResult<CreateTaskResponse>> CreateTaskAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Request starting: POST task.");

            using var response = await httpClient.PostAsJsonAsync(ApiConstants.TodosPath, request, cancellationToken);
            logger.LogInformation("Status code received: {StatusCode}.", (int)response.StatusCode);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Expected error response received: {StatusCode}.", (int)response.StatusCode);
                return ApiResult<CreateTaskResponse>.Failure(response.StatusCode, "The task could not be created.");
            }

            var created = await response.Content.ReadFromJsonAsync<CreateTaskResponse>(cancellationToken);
            return created is null
                ? ApiResult<CreateTaskResponse>.Failure(response.StatusCode, "The response body was empty.")
                : ApiResult<CreateTaskResponse>.Success(response.StatusCode, created);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Logging should support diagnostics without leaking secrets, tokens, or full auth headers.
            logger.LogError(ex, "Unexpected exception while creating task.");
            return ApiResult<CreateTaskResponse>.Failure(null, ex.Message);
        }
    }
}
