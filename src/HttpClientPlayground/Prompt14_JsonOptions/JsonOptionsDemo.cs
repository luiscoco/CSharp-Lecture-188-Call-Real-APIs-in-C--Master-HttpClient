using System.Net.Http.Json;
using System.Text.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt14_JsonOptions;

public static class JsonOptionsDemo
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task RunJsonOptionsDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        // JSON naming may differ from C# naming. Web defaults handle common camelCase JSON.
        // System.Text.Json is the modern built-in serializer.
        var tasks = await httpClient.GetFromJsonAsync<List<TaskDto>>(ApiConstants.TodosPath, JsonOptions, cancellationToken) ?? [];
        Console.WriteLine($"First task title: {tasks.FirstOrDefault()?.Title}");

        var request = new CreateTaskRequest("Use JSON options", Completed: false, UserId: 7);
        using var response = await httpClient.PostAsJsonAsync(ApiConstants.TodosPath, request, JsonOptions, cancellationToken);
        var created = await response.Content.ReadFromJsonAsync<CreateTaskResponse>(JsonOptions, cancellationToken);

        Console.WriteLine($"Created title: {created?.Title}");

        // DTOs should model API contracts clearly. Avoid dynamic JSON unless there is a strong reason.
    }
}
