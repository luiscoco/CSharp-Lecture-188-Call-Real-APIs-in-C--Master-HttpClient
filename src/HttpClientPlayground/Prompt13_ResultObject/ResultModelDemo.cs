using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt13_ResultObject;

public static class ResultModelDemo
{
    public static async Task<ApiResult<TaskDto>> GetTaskByIdSafeAsync(
        HttpClient httpClient,
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await httpClient.GetAsync($"{ApiConstants.TodosPath}/{id}", cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                // Not every HTTP failure should crash the app. Expected status codes can map to results.
                return ApiResult<TaskDto>.Failure(response.StatusCode, $"Task {id} was not found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync(cancellationToken);
                return ApiResult<TaskDto>.Failure(response.StatusCode, errorText);
            }

            var task = await response.Content.ReadFromJsonAsync<TaskDto>(cancellationToken);
            return task is null
                ? ApiResult<TaskDto>.Failure(response.StatusCode, "The response body was empty.")
                : ApiResult<TaskDto>.Success(response.StatusCode, task);
        }
        catch (JsonException ex)
        {
            // Unexpected failures should still be logged or surfaced by the application.
            return ApiResult<TaskDto>.Failure(null, $"Invalid JSON: {ex.Message}");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Cancellation should be handled separately from real server errors.
            return ApiResult<TaskDto>.Failure(null, "The request was canceled.");
        }
        catch (HttpRequestException ex)
        {
            return ApiResult<TaskDto>.Failure(null, $"Network error: {ex.Message}");
        }
    }
}
