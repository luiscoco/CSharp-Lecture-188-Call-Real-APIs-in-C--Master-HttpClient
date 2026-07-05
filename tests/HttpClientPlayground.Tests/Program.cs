using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HttpClientPlayground.Prompt13_ResultObject;
using HttpClientPlayground.Prompt20_RetryPolicy;
using HttpClientPlayground.Shared;
using Microsoft.Extensions.Logging;
using ReusableTaskApiClient = HttpClientPlayground.Prompt07_ReusableClient.TaskApiClient;
using LoggingTaskApiClient = HttpClientPlayground.Prompt21_LoggingFriendlyClient.TaskApiClient;

var tests = new (string Name, Func<Task> Test)[]
{
    ("GET request deserializes JSON into DTOs", GetRequestDeserializesJsonIntoDtosAsync),
    ("POST request serializes the request body correctly", PostRequestSerializesBodyAsync),
    ("API client sends the expected HTTP method", ApiClientSendsExpectedMethodAsync),
    ("API client sends the expected URI", ApiClientSendsExpectedUriAsync),
    ("NotFound response is handled correctly", NotFoundResponseIsHandledAsync),
    ("Server error response is handled correctly", ServerErrorResponseIsHandledAsync),
    ("Invalid JSON is handled correctly", InvalidJsonIsHandledAsync),
    ("Cancellation is respected", CancellationIsRespectedAsync),
    ("Authorization header is not logged", AuthorizationHeaderIsNotLoggedAsync),
    ("Retry logic retries only transient errors", RetryLogicRetriesOnlyTransientErrorsAsync)
};

foreach (var (name, test) in tests)
{
    await test();
    Console.WriteLine($"PASS: {name}");
}

Console.WriteLine("All tests passed.");

static async Task GetRequestDeserializesJsonIntoDtosAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => JsonResponse(HttpStatusCode.OK, new[]
    {
        new TaskDto(1, 1, "learn get", false)
    }));

    var client = new ReusableTaskApiClient(CreateClient(handler));
    var tasks = await client.GetTasksAsync(CancellationToken.None);

    Assert.Equal(1, tasks.Count);
    Assert.Equal("learn get", tasks[0].Title);
}

static async Task PostRequestSerializesBodyAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => JsonResponse(
        HttpStatusCode.Created,
        new CreateTaskResponse(3, 101, "new task", false)));

    var client = new ReusableTaskApiClient(CreateClient(handler));
    await client.CreateTaskAsync(new CreateTaskRequest("new task", false, 3), CancellationToken.None);

    Assert.Equal(HttpMethod.Post, handler.Requests.Single().Method);
    var json = JsonDocument.Parse(handler.Bodies.Single()!);
    Assert.Equal("new task", json.RootElement.GetProperty("title").GetString());
    Assert.Equal(3, json.RootElement.GetProperty("userId").GetInt32());
}

static async Task ApiClientSendsExpectedMethodAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => JsonResponse(
        HttpStatusCode.OK,
        new TaskDto(1, 10, "method test", false)));

    var client = new ReusableTaskApiClient(CreateClient(handler));
    await client.GetTaskByIdAsync(10, CancellationToken.None);

    Assert.Equal(HttpMethod.Get, handler.Requests.Single().Method);
}

static async Task ApiClientSendsExpectedUriAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => JsonResponse(
        HttpStatusCode.OK,
        new TaskDto(1, 10, "uri test", false)));

    var client = new ReusableTaskApiClient(CreateClient(handler));
    await client.GetTaskByIdAsync(10, CancellationToken.None);

    Assert.Equal("/todos/10", handler.Requests.Single().RequestUri!.PathAndQuery);
}

static async Task NotFoundResponseIsHandledAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => TextResponse(HttpStatusCode.NotFound, "not found"));
    var client = new ReusableTaskApiClient(CreateClient(handler));

    var task = await client.GetTaskByIdAsync(404, CancellationToken.None);

    Assert.Null(task);
}

static async Task ServerErrorResponseIsHandledAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => TextResponse(HttpStatusCode.InternalServerError, "server failed"));
    var result = await ResultModelDemo.GetTaskByIdSafeAsync(CreateClient(handler), 500, CancellationToken.None);

    Assert.False(result.IsSuccess);
    Assert.Equal(HttpStatusCode.InternalServerError, result.StatusCode);
    Assert.Contains("server failed", result.ErrorMessage);
}

static async Task InvalidJsonIsHandledAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => TextResponse(HttpStatusCode.OK, "{ invalid json"));
    var result = await ResultModelDemo.GetTaskByIdSafeAsync(CreateClient(handler), 1, CancellationToken.None);

    Assert.False(result.IsSuccess);
    Assert.Contains("Invalid JSON", result.ErrorMessage);
}

static async Task CancellationIsRespectedAsync()
{
    var handler = new FakeHttpMessageHandler(async (_, cancellationToken) =>
    {
        await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
        return TextResponse(HttpStatusCode.OK, "[]");
    });

    var client = new ReusableTaskApiClient(CreateClient(handler));
    using var cancellation = new CancellationTokenSource();
    await cancellation.CancelAsync();

    await Assert.ThrowsAsync<OperationCanceledException>(() => client.GetTasksAsync(cancellation.Token));
}

static async Task AuthorizationHeaderIsNotLoggedAsync()
{
    var handler = new FakeHttpMessageHandler((_, _) => JsonResponse(
        HttpStatusCode.OK,
        new TaskDto(1, 1, "logging test", false)));
    var logger = new ListLogger<LoggingTaskApiClient>();
    var client = new LoggingTaskApiClient(CreateClient(handler), logger);

    var result = await client.GetTaskByIdAsync(1, CancellationToken.None);

    Assert.True(result.IsSuccess);
    Assert.False(logger.Messages.Any(message =>
        message.Contains("Authorization", StringComparison.OrdinalIgnoreCase)
        || message.Contains("Bearer", StringComparison.OrdinalIgnoreCase)));
}

static async Task RetryLogicRetriesOnlyTransientErrorsAsync()
{
    var transientHandler = new QueueHttpMessageHandler([
        TextResponse(HttpStatusCode.ServiceUnavailable, "try again"),
        TextResponse(HttpStatusCode.OK, "ok")
    ]);

    using (var response = await RetryPolicyDemo.SendWithSimpleRetryAsync(
        CreateClient(transientHandler),
        () => new HttpRequestMessage(HttpMethod.Get, "todos/1"),
        maxAttempts: 3,
        CancellationToken.None))
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, transientHandler.RequestCount);
    }

    var nonTransientHandler = new QueueHttpMessageHandler([
        TextResponse(HttpStatusCode.BadRequest, "bad request")
    ]);

    using (var response = await RetryPolicyDemo.SendWithSimpleRetryAsync(
        CreateClient(nonTransientHandler),
        () => new HttpRequestMessage(HttpMethod.Get, "todos/1"),
        maxAttempts: 3,
        CancellationToken.None))
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(1, nonTransientHandler.RequestCount);
    }
}

static HttpClient CreateClient(HttpMessageHandler handler) =>
    new(handler)
    {
        BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
    };

static HttpResponseMessage JsonResponse<T>(HttpStatusCode statusCode, T value) =>
    new(statusCode)
    {
        Content = JsonContent.Create(value)
    };

static HttpResponseMessage TextResponse(HttpStatusCode statusCode, string text) =>
    new(statusCode)
    {
        Content = new StringContent(text)
    };

sealed class FakeHttpMessageHandler(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder) : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = [];

    public List<string?> Bodies { get; } = [];

    public FakeHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> responder)
        : this((request, cancellationToken) => Task.FromResult(responder(request, cancellationToken)))
    {
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        Bodies.Add(request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken));
        return await responder(request, cancellationToken);
    }
}

sealed class QueueHttpMessageHandler(Queue<HttpResponseMessage> responses) : HttpMessageHandler
{
    public int RequestCount { get; private set; }

    public QueueHttpMessageHandler(IEnumerable<HttpResponseMessage> responses)
        : this(new Queue<HttpResponseMessage>(responses))
    {
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestCount++;
        return Task.FromResult(responses.Dequeue());
    }
}

sealed class ListLogger<T> : ILogger<T>
{
    public List<string> Messages { get; } = [];

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        Messages.Add(formatter(state, exception));
    }
}

static class Assert
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"Expected '{expected}', but got '{actual}'.");
        }
    }

    public static void True(bool condition)
    {
        if (!condition)
        {
            throw new InvalidOperationException("Expected condition to be true.");
        }
    }

    public static void False(bool condition)
    {
        if (condition)
        {
            throw new InvalidOperationException("Expected condition to be false.");
        }
    }

    public static void Null(object? value)
    {
        if (value is not null)
        {
            throw new InvalidOperationException($"Expected null, but got '{value}'.");
        }
    }

    public static void Contains(string expectedSubstring, string? actual)
    {
        if (actual is null || !actual.Contains(expectedSubstring, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Expected '{actual}' to contain '{expectedSubstring}'.");
        }
    }

    public static async Task ThrowsAsync<TException>(Func<Task> action)
        where TException : Exception
    {
        try
        {
            await action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Expected exception {typeof(TException).Name} was not thrown.");
    }
}
