using System.Net.Http.Headers;
using HttpClientPlayground.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace HttpClientPlayground.Prompt09_NamedHttpClient;

public static class NamedHttpClientDemo
{
    public static async Task RunNamedHttpClientDemoAsync(CancellationToken cancellationToken)
    {
        var services = new ServiceCollection();

        // Named clients allow multiple HttpClient configurations in one application.
        services.AddHttpClient("TasksApi", client =>
        {
            client.BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });

        await using var serviceProvider = services.BuildServiceProvider();
        var factory = serviceProvider.GetRequiredService<IHttpClientFactory>();

        // IHttpClientFactory creates clients by name.
        // Named clients are useful when one app calls several APIs.
        using var response = await factory.CreateClient("TasksApi").GetAsync(ApiConstants.TodosPath, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        Console.WriteLine($"Named client status: {(int)response.StatusCode} {response.StatusCode}");
        Console.WriteLine($"Response length: {body.Length}");

        // Typed clients are often cleaner when API-specific methods grow.
        // Avoid scattering raw URLs throughout the codebase.
    }
}
