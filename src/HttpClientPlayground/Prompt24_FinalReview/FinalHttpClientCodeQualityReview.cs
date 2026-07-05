namespace HttpClientPlayground.Prompt24_FinalReview;

public static class FinalHttpClientCodeQualityReview
{
    public static void RunFinalReview()
    {
        PrintSection("Concise Review", [
            "HttpClient is explained correctly as the .NET API for sending HTTP requests and receiving HTTP responses.",
            "GET and POST examples are clear, separated, and beginner-friendly.",
            "Async/await is used consistently, and examples avoid .Result and .Wait().",
            "CancellationToken is accepted and passed down to HTTP APIs.",
            "DTOs are typed and simple enough for students.",
            "System.Net.Http.Json is used for the simple JSON path, while manual HttpRequestMessage examples are used only where extra control is useful.",
            "Base URLs are centralized through constants, typed clients, named clients, or options.",
            "Authorization examples use placeholders and do not include real secrets.",
            "Unit tests use fake HttpMessageHandler instances instead of real public APIs."
        ]);

        PrintSection("Corrected Code Pattern", [
            "Keep direct HttpClient calls out of Program.cs once the example grows.",
            "Inject HttpClient into a dedicated API client class.",
            "Check response status codes before trusting the response body.",
            "Return domain-friendly results for expected failures such as 404 Not Found."
        ]);

        PrintSection("Naming Improvements", [
            "TaskDto is fine for a small API-contract DTO.",
            "CreateTaskRequest and CreateTaskResponse clearly describe the POST contract.",
            "TaskApiClient and ITaskApiClient are appropriate for a reusable typed client.",
            "ApiResult<T> is a clear beginner-friendly result wrapper."
        ]);

        PrintSection("Reliability And Security Notes", [
            "Do not hardcode bearer tokens or secrets in source code.",
            "Do not log Authorization headers or access tokens.",
            "Use timeouts and cancellation so calls do not wait forever.",
            "Retry only transient failures such as 408, 429, and 5xx responses.",
            "Do not retry validation, authentication, authorization, or not-found errors blindly."
        ]);

        PrintSection("Teaching Notes", [
            "Start with simple GET, then raw JSON, then typed deserialization.",
            "Introduce POST after students understand request and response bodies.",
            "Use HttpRequestMessage only after students understand the helper methods.",
            "Keep public APIs for demos only; use fake handlers for unit tests.",
            "Explain that fake APIs may echo data without actually persisting it."
        ]);

        PrintSection("Plain-English Summary", [
            "Calling a real API in C# means building an HTTP request, sending it with HttpClient, checking the status code, reading the response body, and converting JSON into typed C# objects when that helps the application."
        ]);
    }

    public static string GetCorrectedClientExample() =>
        """
        public sealed class TaskApiClient(HttpClient httpClient)
        {
            public async Task<TaskDto?> GetTaskByIdAsync(int id, CancellationToken cancellationToken)
            {
                using var response = await httpClient.GetAsync($"todos/{id}", cancellationToken);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<TaskDto>(cancellationToken);
            }
        }
        """;

    private static void PrintSection(string title, IEnumerable<string> lines)
    {
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));

        foreach (var line in lines)
        {
            Console.WriteLine($"- {line}");
        }

        Console.WriteLine();
    }
}
