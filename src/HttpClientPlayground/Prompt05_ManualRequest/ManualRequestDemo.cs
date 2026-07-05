using System.Net.Http.Headers;
using System.Text.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt05_ManualRequest;

public static class ManualRequestDemo
{
    public static async Task RunManualRequestDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        // HttpRequestMessage gives more control than simple helper methods.
        using var request = new HttpRequestMessage(HttpMethod.Get, ApiConstants.TodosPath);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        // SendAsync is useful for advanced scenarios such as custom headers or completion options.
        using var response = await httpClient.SendAsync(request, cancellationToken);

        // HttpResponseMessage contains status code, headers, and content.
        response.EnsureSuccessStatusCode();

        // Response content should usually be read asynchronously.
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        var tasks = JsonSerializer.Deserialize<List<TaskDto>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web)) ?? [];

        Console.WriteLine($"Status: {(int)response.StatusCode} {response.ReasonPhrase}");
        Console.WriteLine($"Tasks returned: {tasks.Count}");
        Console.WriteLine($"First task: {tasks.FirstOrDefault()?.Title}");
    }
}
