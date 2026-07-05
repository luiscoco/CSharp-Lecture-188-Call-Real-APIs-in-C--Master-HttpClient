using System.Net.Http.Headers;
using HttpClientPlayground.Prompt07_ReusableClient;
using HttpClientPlayground.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace HttpClientPlayground.Prompt08_TypedHttpClient;

public static class TypedHttpClientRegistrationDemo
{
    public static ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        // IHttpClientFactory manages creation of HttpClient instances.
        // Typed clients keep API-specific configuration close to the client class.
        services.AddHttpClient<ITaskApiClient, TaskApiClient>(client =>
        {
            // BaseAddress avoids repeating the API root URL in every method.
            client.BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        });

        return services.BuildServiceProvider();
    }

    public static async Task RunTypedClientDemoAsync(CancellationToken cancellationToken)
    {
        await using var serviceProvider = BuildServiceProvider();
        var taskApiClient = serviceProvider.GetRequiredService<ITaskApiClient>();

        // Dependency injection improves testability because callers depend on an interface.
        var tasks = await taskApiClient.GetTasksAsync(cancellationToken);
        Console.WriteLine($"Typed client returned {tasks.Count} tasks.");
    }
}
