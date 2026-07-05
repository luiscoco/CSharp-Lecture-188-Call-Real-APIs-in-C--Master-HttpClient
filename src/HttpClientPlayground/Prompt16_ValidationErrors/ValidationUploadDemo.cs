using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt16_ValidationErrors;

public static class ValidationUploadDemo
{
    public static async Task RunValidationUploadDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient(new FakeValidationHandler())
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
        };

        var valid = new CreateTaskRequest("Valid task", Completed: false, UserId: 1);
        var invalid = new CreateTaskRequest("", Completed: false, UserId: 1);

        await SendAndPrintAsync(httpClient, valid, cancellationToken);
        await SendAndPrintAsync(httpClient, invalid, cancellationToken);
    }

    private static async Task SendAndPrintAsync(HttpClient httpClient, CreateTaskRequest request, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(ApiConstants.TodosPath, request, cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            var created = await response.Content.ReadFromJsonAsync<CreateTaskResponse>(cancellationToken);
            Console.WriteLine($"Created task {created?.Id}: {created?.Title}");
            return;
        }

        // APIs often return validation errors with 400 Bad Request.
        // Clients should read error responses, not only success responses.
        var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
        Console.WriteLine($"Failed with {(int)response.StatusCode} {response.StatusCode}: {errorContent}");

        // Server error contracts vary. Strongly typed error DTOs are useful when the contract is stable.
        // Fake APIs may not behave like real validation APIs, so this demo uses a local fake handler.
    }

    private sealed class FakeValidationHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = await request.Content!.ReadAsStringAsync(cancellationToken);
            var createRequest = JsonSerializer.Deserialize<CreateTaskRequest>(body, new JsonSerializerOptions(JsonSerializerDefaults.Web));

            if (string.IsNullOrWhiteSpace(createRequest?.Title))
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = JsonContent.Create(new { title = "Title is required." })
                };
            }

            return new HttpResponseMessage(HttpStatusCode.Created)
            {
                Content = JsonContent.Create(new CreateTaskResponse(createRequest.UserId, 101, createRequest.Title, createRequest.Completed))
            };
        }
    }
}
