using HttpClientPlayground.Shared;

namespace HttpClientPlayground.Prompt12_TimeoutsCancellation;

public static class TimeoutCancellationDemo
{
    public static async Task RunTimeoutDemoAsync(CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl),
            Timeout = Timeout.InfiniteTimeSpan
        };

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));

        try
        {
            // Network calls can hang or be slow. Cancellation is cooperative.
            // Pass the token to SendAsync/GetFromJsonAsync so lower layers can stop work.
            using var response = await httpClient.GetAsync(ApiConstants.TodosPath, timeout.Token);
            response.EnsureSuccessStatusCode();
            Console.WriteLine($"Request completed: {(int)response.StatusCode} {response.StatusCode}");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // TaskCanceledException is commonly observed for timeout-like cancellation.
            Console.WriteLine("The request timed out.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("The request was canceled by the caller.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"The request failed: {ex.Message}");
        }

        // Timeout values should be chosen carefully for the user experience and API behavior.
    }
}
