using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt06_StatusCodes;

public static class StatusCodesDemo
{
    public static async Task RunStatusCodesDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        await PrintStatusAsync(httpClient, "todos/1", cancellationToken);
        await PrintStatusAsync(httpClient, "missing-demo-endpoint", cancellationToken);
    }

    private static async Task PrintStatusAsync(HttpClient httpClient, string path, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(path, cancellationToken);

        Console.WriteLine($"{path}: {(int)response.StatusCode} {response.ReasonPhrase}");
        Console.WriteLine($"IsSuccessStatusCode: {response.IsSuccessStatusCode}");

        try
        {
            // 2xx status codes usually mean success.
            // 4xx usually means the client request has a problem.
            // 5xx usually means the server failed while handling the request.
            // EnsureSuccessStatusCode throws when the response is not successful.
            response.EnsureSuccessStatusCode();
            Console.WriteLine("EnsureSuccessStatusCode passed.");
        }
        catch (HttpRequestException ex)
        {
            // Production clients often map status codes to domain-specific results.
            Console.WriteLine($"EnsureSuccessStatusCode threw: {ex.Message}");
        }
    }
}
