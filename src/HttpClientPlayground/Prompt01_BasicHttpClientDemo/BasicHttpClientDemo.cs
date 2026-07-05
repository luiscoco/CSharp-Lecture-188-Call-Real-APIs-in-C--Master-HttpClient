using System.Text.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt01_BasicHttpClientDemo;

public static class BasicHttpClientDemo
{
    public static async Task RunBasicHttpClientDemoAsync(CancellationToken cancellationToken)
    {
        // HttpClient is the .NET type used to send HTTP requests and receive HTTP responses.
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        // HTTP calls are asynchronous because the app spends most of the time waiting on the network.
        // await lets the current thread do other work instead of blocking with .Result or .Wait().
        using var response = await httpClient.GetAsync(ApiConstants.TodosPath, cancellationToken);

        // GET means "retrieve data". It should not create, update, or delete server resources.
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        // JSON deserialization means converting JSON text into strongly typed C# objects.
        var tasks = JsonSerializer.Deserialize<List<TaskDto>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? [];

        foreach (var task in tasks.Take(5))
        {
            Console.WriteLine($"#{task.Id} User {task.UserId}: {task.Title} Completed={task.Completed}");
        }
    }
}
