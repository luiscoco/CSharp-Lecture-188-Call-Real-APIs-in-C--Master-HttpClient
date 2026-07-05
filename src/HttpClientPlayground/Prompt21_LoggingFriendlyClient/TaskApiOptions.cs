namespace HttpClientPlayground.Prompt21_LoggingFriendlyClient;

public sealed class TaskApiOptions
{
    public string BaseUrl { get; init; } = "https://jsonplaceholder.typicode.com/";

    public int TimeoutSeconds { get; init; } = 30;
}
