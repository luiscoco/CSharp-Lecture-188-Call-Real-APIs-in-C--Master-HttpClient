using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt02_GetStringAsync;

public static class RawJsonDemo
{
    public static async Task FetchRawTasksJsonAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        try
        {
            // GET requests retrieve data from a server.
            // GetStringAsync reads the response body as a string.
            var rawJson = await httpClient.GetStringAsync(ApiConstants.TodosPath, cancellationToken);

            // Raw JSON is just text until it is deserialized into C# objects.
            // This is useful while learning, but strongly typed models are better in real code.
            Console.WriteLine(rawJson[..Math.Min(rawJson.Length, 400)]);
        }
        catch (HttpRequestException ex)
        {
            // Network calls can fail because of DNS, connectivity, server, or protocol problems.
            Console.WriteLine($"Request failed: {ex.Message}");
        }
    }
}
