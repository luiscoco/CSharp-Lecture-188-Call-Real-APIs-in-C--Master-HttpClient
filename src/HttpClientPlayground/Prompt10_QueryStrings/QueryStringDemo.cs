using System.Net.Http.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt10_QueryStrings;

public static class QueryStringDemo
{
    public static async Task<IReadOnlyList<TaskDto>> GetTasksByUserAsync(
        int userId,
        bool completed,
        CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        // Query strings pass filters in the URL, for example ?userId=1&completed=true.
        var query = BuildQueryString(new Dictionary<string, string?>
        {
            ["userId"] = userId.ToString(),
            ["completed"] = completed.ToString().ToLowerInvariant()
        });

        // URI construction should be deliberate. String concatenation can create bugs
        // when values contain spaces, symbols, or user-provided input.
        var tasks = await httpClient.GetFromJsonAsync<List<TaskDto>>($"{ApiConstants.TodosPath}{query}", cancellationToken) ?? [];

        foreach (var task in tasks.Take(5))
        {
            Console.WriteLine($"User {task.UserId}: {task.Title} Completed={task.Completed}");
        }

        return tasks;
    }

    private static string BuildQueryString(IReadOnlyDictionary<string, string?> values)
    {
        var pairs = values
            .Where(pair => pair.Value is not null)
            .Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value!)}");

        var query = string.Join("&", pairs);
        return query.Length == 0 ? string.Empty : $"?{query}";
    }
}
