namespace ObserverPatternExamples.Prompt05_PollingVsPush;

public sealed class PollingTaskService
{
    public string CurrentStatus { get; private set; } = "Created";

    public void ChangeStatus(string status) => CurrentStatus = status;
}

public sealed class PollingDashboard(PollingTaskService service, Action<string> write)
{
    public void CheckNow()
    {
        // Polling repeatedly asks for state. That can waste work, react late, and couple
        // display logic to the service's query API.
        write($"Polling dashboard checked and saw: {service.CurrentStatus}");
    }
}

public sealed record PushTaskUpdate(string Status);

public sealed class PushTaskService
{
    private readonly List<Action<PushTaskUpdate>> _subscribers = [];

    public void Subscribe(Action<PushTaskUpdate> subscriber) => _subscribers.Add(subscriber);

    public void ChangeStatus(string status)
    {
        // Push notification sends immediate updates and separates business logic from display logic.
        foreach (var subscriber in _subscribers.ToArray())
        {
            subscriber(new PushTaskUpdate(status));
        }
    }
}

public static class PollingVsPushDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 5 - Polling vs Push-Based Observer Notification");

        write("Version A: polling");
        var pollingService = new PollingTaskService();
        var pollingDashboard = new PollingDashboard(pollingService, write);
        pollingDashboard.CheckNow();
        pollingService.ChangeStatus("Completed");
        pollingDashboard.CheckNow();

        write("Version B: push");
        var pushService = new PushTaskService();
        pushService.Subscribe(update => write($"Push dashboard received immediately: {update.Status}"));
        pushService.ChangeStatus("InProgress");
        pushService.ChangeStatus("Completed");
    }
}
