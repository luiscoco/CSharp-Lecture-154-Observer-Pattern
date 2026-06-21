namespace ObserverPatternExamples.Prompt02_Manual;

public sealed record TaskChange(
    int TaskId,
    string Title,
    string OldStatus,
    string NewStatus,
    DateTime ChangedAt);

public interface ITaskObserver
{
    void Update(TaskChange change);
}

public sealed class TaskBoard
{
    private readonly List<ITaskObserver> _observers = [];
    private readonly Dictionary<int, TaskChange> _lastChanges = [];

    public void Subscribe(ITaskObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(ITaskObserver observer) => _observers.Remove(observer);

    public void CreateTask(int taskId, string title) =>
        Publish(new TaskChange(taskId, title, "None", "Created", DateTime.UtcNow));

    public void AssignTask(int taskId, string title, string assignee)
    {
        var oldStatus = CurrentStatus(taskId);
        Publish(new TaskChange(taskId, title, oldStatus, $"Assigned to {assignee}", DateTime.UtcNow));
    }

    public void CompleteTask(int taskId, string title)
    {
        var oldStatus = CurrentStatus(taskId);
        Publish(new TaskChange(taskId, title, oldStatus, "Completed", DateTime.UtcNow));
    }

    private string CurrentStatus(int taskId) =>
        _lastChanges.TryGetValue(taskId, out var change) ? change.NewStatus : "Unknown";

    private void Publish(TaskChange change)
    {
        _lastChanges[change.TaskId] = change;

        // The subject should not know the internal implementation of each observer.
        // It only depends on the ITaskObserver abstraction, so new observers can be added later.
        foreach (var observer in _observers.ToArray())
        {
            observer.Update(change);
        }
    }
}

public sealed class ManualConsoleObserver(Action<string> write) : ITaskObserver
{
    public void Update(TaskChange change) =>
        write($"Console observer: {change.Title} -> {change.NewStatus}");
}

public sealed class ManualAuditObserver(Action<string> write) : ITaskObserver
{
    public void Update(TaskChange change) =>
        write($"Audit observer: task {change.TaskId} changed {change.OldStatus} -> {change.NewStatus}");
}

public sealed class ManualNotificationObserver(Action<string> write) : ITaskObserver
{
    public void Update(TaskChange change)
    {
        if (change.NewStatus.StartsWith("Assigned", StringComparison.OrdinalIgnoreCase))
        {
            write($"Notification observer: send assignment message for '{change.Title}'.");
        }
    }
}

public static class ManualObserverDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 2 - Manual Observer Pattern");

        var board = new TaskBoard();
        board.Subscribe(new ManualConsoleObserver(write));
        board.Subscribe(new ManualAuditObserver(write));
        board.Subscribe(new ManualNotificationObserver(write));

        board.CreateTask(201, "Review pull request");
        board.AssignTask(201, "Review pull request", "Ava");
        board.CompleteTask(201, "Review pull request");
    }
}
