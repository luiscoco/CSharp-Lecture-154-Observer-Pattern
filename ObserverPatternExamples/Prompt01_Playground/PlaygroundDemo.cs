namespace ObserverPatternExamples.Prompt01_Playground;

public sealed record TaskChangedNotification(
    int TaskId,
    string Title,
    string OldStatus,
    string NewStatus,
    DateTime ChangedAt);

public interface ITaskStatusObserver
{
    string Name { get; }
    void OnTaskChanged(TaskChangedNotification change);
}

// Subject/provider: this class owns the task state and publishes facts about changes.
public sealed class TaskStatusProvider
{
    private readonly List<ITaskStatusObserver> _observers = [];
    private readonly Dictionary<int, string> _statuses = [];
    private readonly Action<string> _write;

    public TaskStatusProvider(Action<string> write) => _write = write;

    // Subscription: observers register interest without the provider knowing their concrete behavior.
    public void Subscribe(ITaskStatusObserver observer)
    {
        if (_observers.Contains(observer))
        {
            return;
        }

        _observers.Add(observer);
        _write($"Provider: {observer.Name} subscribed.");
    }

    public void Unsubscribe(ITaskStatusObserver observer)
    {
        if (_observers.Remove(observer))
        {
            _write($"Provider: {observer.Name} unsubscribed.");
        }
    }

    // State change trigger: changing task state is what causes the notification.
    public void ChangeStatus(int taskId, string title, string newStatus)
    {
        var oldStatus = _statuses.GetValueOrDefault(taskId, "Unknown");
        _statuses[taskId] = newStatus;

        var change = new TaskChangedNotification(taskId, title, oldStatus, newStatus, DateTime.UtcNow);
        Notify(change);
    }

    // Push notification: the provider pushes the same change to all active observers.
    private void Notify(TaskChangedNotification change)
    {
        _write($"Provider: task {change.TaskId} changed from {change.OldStatus} to {change.NewStatus}.");

        foreach (var observer in _observers.ToArray())
        {
            observer.OnTaskChanged(change);
        }
    }
}

// Observer: each observer reacts to the notification in its own way.
public sealed class ConsoleTaskObserver(Action<string> write) : ITaskStatusObserver
{
    public string Name => "ConsoleTaskObserver";

    public void OnTaskChanged(TaskChangedNotification change) =>
        write($"Console: '{change.Title}' is now {change.NewStatus}.");
}

public sealed class AuditTaskObserver(Action<string> write) : ITaskStatusObserver
{
    public string Name => "AuditTaskObserver";

    public void OnTaskChanged(TaskChangedNotification change) =>
        write($"Audit: task {change.TaskId} moved {change.OldStatus} -> {change.NewStatus} at {change.ChangedAt:HH:mm:ss} UTC.");
}

public sealed class DashboardTaskObserver(Action<string> write) : ITaskStatusObserver
{
    public string Name => "DashboardTaskObserver";

    public void OnTaskChanged(TaskChangedNotification change) =>
        write($"Dashboard: refresh card #{change.TaskId} with status {change.NewStatus}.");
}

public static class PlaygroundDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 1 - Observer Pattern Playground");

        var provider = new TaskStatusProvider(write);
        var console = new ConsoleTaskObserver(write);
        var audit = new AuditTaskObserver(write);
        var dashboard = new DashboardTaskObserver(write);

        provider.Subscribe(console);
        provider.Subscribe(audit);
        provider.Subscribe(dashboard);

        provider.ChangeStatus(101, "Prepare lecture notes", "InProgress");

        provider.Unsubscribe(console);
        provider.ChangeStatus(101, "Prepare lecture notes", "Completed");

        write("Decoupling: the provider only calls ITaskStatusObserver, not concrete observer methods.");
    }
}
