using System.Net.Http.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt04_PostAsJsonAsync;

public static class PostJsonDemo
{
    public static async Task CreateTaskWithPostAsJsonAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        var request = new CreateTaskRequest("Practice HttpClient POST", Completed: false, UserId: 42);

        // POST usually sends data to create a resource.
        // PostAsJsonAsync serializes the C# object into JSON before sending it.
        using var response = await httpClient.PostAsJsonAsync(ApiConstants.TodosPath, request, cancellationToken);

        // The server returns an HTTP response with a status code and response content.
        var created = await response.Content.ReadFromJsonAsync<CreateTaskResponse>(cancellationToken);

        Console.WriteLine($"Status code: {(int)response.StatusCode} {response.StatusCode}");
        Console.WriteLine($"Returned id: {created?.Id}");
        Console.WriteLine($"Returned title: {created?.Title}");

        // Fake APIs usually echo a response but do not persist the created data.
        // Real applications should inspect response status before trusting the result.
    }
}
