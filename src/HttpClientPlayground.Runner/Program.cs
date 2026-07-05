using HttpClientPlayground.Prompt01_BasicHttpClientDemo;
using HttpClientPlayground.Prompt02_GetStringAsync;
using HttpClientPlayground.Prompt03_GetFromJsonAsync;
using HttpClientPlayground.Prompt04_PostAsJsonAsync;
using HttpClientPlayground.Prompt05_ManualRequest;
using HttpClientPlayground.Prompt06_StatusCodes;
using HttpClientPlayground.Prompt08_TypedHttpClient;
using HttpClientPlayground.Prompt09_NamedHttpClient;
using HttpClientPlayground.Prompt10_QueryStrings;
using HttpClientPlayground.Prompt11_Headers;
using HttpClientPlayground.Prompt12_TimeoutsCancellation;
using HttpClientPlayground.Prompt14_JsonOptions;
using HttpClientPlayground.Prompt15_Streaming;
using HttpClientPlayground.Prompt16_ValidationErrors;
using HttpClientPlayground.Prompt17_UnitTesting;
using HttpClientPlayground.Prompt20_RetryPolicy;
using HttpClientPlayground.Prompt24_FinalReview;
using HttpClientPlayground.Prompt07_ReusableClient;
using HttpClientPlayground.Shared;

using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(30));

if (args.Length == 0 || !int.TryParse(args[0], out var promptNumber))
{
    PrintUsage();
    return;
}

try
{
    switch (promptNumber)
    {
        case 1:
            await BasicHttpClientDemo.RunBasicHttpClientDemoAsync(cancellation.Token);
            break;
        case 2:
            await RawJsonDemo.FetchRawTasksJsonAsync(cancellation.Token);
            break;
        case 3:
            await GetFromJsonDemo.RunGetFromJsonDemoAsync(cancellation.Token);
            break;
        case 4:
            await PostJsonDemo.CreateTaskWithPostAsJsonAsync(cancellation.Token);
            break;
        case 5:
            await ManualRequestDemo.RunManualRequestDemoAsync(cancellation.Token);
            break;
        case 6:
            await StatusCodesDemo.RunStatusCodesDemoAsync(cancellation.Token);
            break;
        case 7:
            await RunReusableClientDemoAsync(cancellation.Token);
            break;
        case 8:
            await TypedHttpClientRegistrationDemo.RunTypedClientDemoAsync(cancellation.Token);
            break;
        case 9:
            await NamedHttpClientDemo.RunNamedHttpClientDemoAsync(cancellation.Token);
            break;
        case 10:
            await QueryStringDemo.GetTasksByUserAsync(userId: 1, completed: false, cancellation.Token);
            break;
        case 11:
            await HeadersDemo.RunHeadersDemoAsync(cancellation.Token);
            break;
        case 12:
            await TimeoutCancellationDemo.RunTimeoutDemoAsync(cancellation.Token);
            break;
        case 13:
            Console.WriteLine("Prompt 13 is covered by the test runner with fake success, not-found, error, invalid JSON, and cancellation responses.");
            break;
        case 14:
            await JsonOptionsDemo.RunJsonOptionsDemoAsync(cancellation.Token);
            break;
        case 15:
            await StreamingDemo.RunStreamingDemoAsync(cancellation.Token);
            break;
        case 16:
            await ValidationUploadDemo.RunValidationUploadDemoAsync(cancellation.Token);
            break;
        case 17:
            Console.WriteLine(FakeHttpMessageHandlerTeachingNote.Note);
            Console.WriteLine("Run deterministic tests with: dotnet run --project tests\\HttpClientPlayground.Tests");
            break;
        case 20:
            await RunRetryDemoAsync(cancellation.Token);
            break;
        case 24:
            FinalHttpClientCodeQualityReview.RunFinalReview();
            break;
        default:
            Console.WriteLine($"Prompt {promptNumber} is implemented as source/notes. Open the matching folder under src\\HttpClientPlayground.");
            break;
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("The demo was canceled or timed out.");
}

static async Task RunReusableClientDemoAsync(CancellationToken cancellationToken)
{
    using var httpClient = new HttpClient
    {
        BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
    };

    ITaskApiClient client = new TaskApiClient(httpClient);
    var tasks = await client.GetTasksAsync(cancellationToken);
    var first = await client.GetTaskByIdAsync(1, cancellationToken);

    Console.WriteLine($"Reusable client returned {tasks.Count} tasks.");
    Console.WriteLine($"Task 1: {first?.Title}");
}

static async Task RunRetryDemoAsync(CancellationToken cancellationToken)
{
    using var httpClient = new HttpClient
    {
        BaseAddress = new Uri(ApiConstants.JsonPlaceholderBaseUrl)
    };

    using var response = await RetryPolicyDemo.SendWithSimpleRetryAsync(
        httpClient,
        () => new HttpRequestMessage(HttpMethod.Get, $"{ApiConstants.TodosPath}/1"),
        maxAttempts: 3,
        cancellationToken);

    Console.WriteLine($"Final retry demo status: {(int)response.StatusCode} {response.StatusCode}");
}

static void PrintUsage()
{
    Console.WriteLine("Run a demo with:");
    Console.WriteLine("  dotnet run --project src\\HttpClientPlayground.Runner -- <prompt-number>");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  dotnet run --project src\\HttpClientPlayground.Runner -- 1");
    Console.WriteLine("  dotnet run --project src\\HttpClientPlayground.Runner -- 4");
    Console.WriteLine("  dotnet run --project src\\HttpClientPlayground.Runner -- 10");
}
