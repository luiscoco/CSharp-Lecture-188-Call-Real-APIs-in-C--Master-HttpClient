using System.Net.Http.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt03_GetFromJsonAsync;

public static class GetFromJsonDemo
{
    public static async Task RunGetFromJsonDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        // GetFromJsonAsync sends a GET request, reads the response body,
        // and deserializes JSON into C# objects in one call.
        // Property names must match the JSON contract or be configured with serializer options.
        var tasks = await httpClient.GetFromJsonAsync<List<TaskDto>>(ApiConstants.TodosPath, cancellationToken) ?? [];

        Console.WriteLine($"Total tasks returned: {tasks.Count}");

        foreach (var task in tasks.Take(5))
        {
            Console.WriteLine($"{task.Title} | Completed={task.Completed}");
        }
    }
}
