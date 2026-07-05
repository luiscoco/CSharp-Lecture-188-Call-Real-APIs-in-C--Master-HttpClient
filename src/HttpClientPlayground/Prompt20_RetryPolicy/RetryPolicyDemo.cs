using System.Diagnostics;
using System.Net;

namespace HttpClientPlayground.Prompt20_RetryPolicy;

public static class RetryPolicyDemo
{
    public static async Task<HttpResponseMessage> SendWithSimpleRetryAsync(
        HttpClient httpClient,
        Func<HttpRequestMessage> requestFactory,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        if (maxAttempts < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxAttempts), "At least one attempt is required.");
        }

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using var request = requestFactory();
            var response = await httpClient.SendAsync(request, cancellationToken);

            if (!IsTransient(response.StatusCode) || attempt == maxAttempts)
            {
                return response;
            }

            response.Dispose();

            // Retries can help with transient failures, but blind retries can make problems worse.
            // Idempotency matters: retrying GET is usually safer than retrying a create operation.
            // Production systems often use resilience libraries or built-in resilience handlers.
            await Task.Delay(TimeSpan.FromMilliseconds(200 * attempt), cancellationToken);
        }

        throw new UnreachableException();
    }

    public static bool IsTransient(HttpStatusCode statusCode) =>
        statusCode is HttpStatusCode.RequestTimeout
            or (HttpStatusCode)429
            or >= HttpStatusCode.InternalServerError;
}
