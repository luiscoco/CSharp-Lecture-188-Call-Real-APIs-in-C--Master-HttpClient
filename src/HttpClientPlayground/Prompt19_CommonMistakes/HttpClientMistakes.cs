using System.Net.Http.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt19_CommonMistakes;

public sealed class HttpClientMistakes(HttpClient httpClient)
{
    public async Task<IReadOnlyList<TaskDto>> CorrectReusableClientMethodAsync(CancellationToken cancellationToken)
    {
        // Mistake: creating a new HttpClient repeatedly inside every method.
        // Correction: inject HttpClient or use IHttpClientFactory.
        var response = await httpClient.GetAsync(ApiConstants.TodosPath, cancellationToken);

        // Mistake: not checking HTTP status codes.
        // Correction: inspect the response or map expected failures to domain results.
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<TaskDto>>(cancellationToken) ?? [];
    }

    public async Task<TaskDto?> CorrectAsyncUsageAsync(int id, CancellationToken cancellationToken)
    {
        // Mistake: blocking async calls with .Result or .Wait().
        // Correction: use async/await all the way.
        // Mistake: ignoring CancellationToken.
        // Correction: accept it from callers and pass it to HTTP APIs.
        using var response = await httpClient.GetAsync($"{ApiConstants.TodosPath}/{id}", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            // Mistake: assuming every error response has the same JSON shape.
            // Correction: handle known shapes where the API contract is stable; otherwise keep the raw text.
            var errorText = await response.Content.ReadAsStringAsync(cancellationToken);
            Console.WriteLine($"Request failed with {(int)response.StatusCode}: {errorText}");
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TaskDto>(cancellationToken);
    }

    public static void ExplainConfigurationMistakes()
    {
        // Mistake: hardcoding API base URLs everywhere.
        // Correction: centralize base URLs in typed clients, options, or configuration.
        // Mistake: hardcoding secrets or bearer tokens.
        // Correction: load secrets from secure configuration.
        // Mistake: logging full authorization headers.
        // Correction: log that authentication was used, never the token value.
        // Mistake: swallowing HttpRequestException silently.
        // Correction: log or return a useful failure result.
        // Mistake: using GET for operations that create or modify data.
        // Correction: use POST, PUT, PATCH, or DELETE according to the API contract.
        // Mistake: forgetting to dispose HttpResponseMessage in advanced SendAsync scenarios.
        // Correction: use "using var response = await httpClient.SendAsync(...)".
        // Mistake: writing unit tests that call real public APIs.
        // Correction: use a fake HttpMessageHandler for unit tests.
    }
}
