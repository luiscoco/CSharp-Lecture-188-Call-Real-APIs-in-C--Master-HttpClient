using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt15_Streaming;

public static class StreamingDemo
{
    public static async Task RunStreamingDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        using var request = new HttpRequestMessage(HttpMethod.Get, ApiConstants.TodosPath);

        // Default behavior may buffer response content. ResponseHeadersRead can start processing
        // after headers arrive, which can reduce memory pressure for large responses.
        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        var buffer = new char[256];
        var read = await reader.ReadAsync(buffer, cancellationToken);

        Console.WriteLine($"Read first {read} characters from the response stream:");
        Console.WriteLine(new string(buffer, 0, read));

        // Always dispose response and stream objects. Streaming is more advanced than GetFromJsonAsync.
    }
}
