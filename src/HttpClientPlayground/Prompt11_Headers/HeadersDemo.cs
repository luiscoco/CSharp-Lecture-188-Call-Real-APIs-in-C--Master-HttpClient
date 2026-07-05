using System.Net.Http.Headers;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt11_Headers;

public static class HeadersDemo
{
    public static async Task RunHeadersDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        using var request = new HttpRequestMessage(HttpMethod.Get, $"{ApiConstants.TodosPath}/1");

        // Headers send metadata with the request.
        // Accept tells the server what response format the client prefers.
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.UserAgent.ParseAdd("HttpClientPlayground/1.0");

        // Authorization should never contain hardcoded secrets.
        // Secrets should come from secure configuration, and access tokens should not be logged.
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "demo-token-placeholder");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        Console.WriteLine($"Status: {(int)response.StatusCode} {response.StatusCode}");
        Console.WriteLine($"Body length: {body.Length}");
    }
}
