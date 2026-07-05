using HttpClientPlayground.Prompt07_ReusableClient;

namespace HttpClientPlayground.Prompt22_RefactorExample;

public sealed class RefactoredTaskDashboardService(ITaskApiClient taskApiClient)
{
    public async Task PrintOpenTasksAsync(CancellationToken cancellationToken)
    {
        // This workspace started empty, so this is an isolated teaching refactor example.
        // Instead of scattering HttpClient calls through dashboard code, HTTP logic lives in TaskApiClient.
        var tasks = await taskApiClient.GetTasksAsync(cancellationToken);

        foreach (var task in tasks.Where(task => !task.Completed).Take(5))
        {
            Console.WriteLine($"{task.Id}: {task.Title}");
        }

        // The refactor improves testability because this service depends on ITaskApiClient.
        // Error handling belongs close to the API boundary, inside the client.
        // The service exposes domain-friendly behavior instead of raw HTTP details.
    }
}
