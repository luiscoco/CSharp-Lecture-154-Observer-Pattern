namespace ObserverPatternExamples.Prompt06_Workflow;

public enum WorkItemState
{
    Created,
    Assigned,
    InProgress,
    Blocked,
    Completed
}

public sealed record WorkflowTransition(int TaskId, string Title, WorkItemState OldState, WorkItemState NewState, DateTime ChangedAt);

public sealed class TaskWorkflowProvider
{
    private readonly List<IObserver<WorkflowTransition>> _observers = [];
    private readonly Dictionary<int, WorkItemState> _states = [];

    public IDisposable Subscribe(IObserver<WorkflowTransition> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        return new Unsubscriber(_observers, observer);
    }

    public bool TryMoveTo(int taskId, string title, WorkItemState newState)
    {
        var oldState = _states.GetValueOrDefault(taskId, WorkItemState.Created);
        if (!IsValid(oldState, newState))
        {
            return false;
        }

        _states[taskId] = newState;
        var transition = new WorkflowTransition(taskId, title, oldState, newState, DateTime.UtcNow);

        // Observers are notified about facts that already happened.
        // Invalid operations should not produce misleading notifications.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(transition);
        }

        return true;
    }

    private static bool IsValid(WorkItemState oldState, WorkItemState newState) => (oldState, newState) switch
    {
        (WorkItemState.Created, WorkItemState.Assigned) => true,
        (WorkItemState.Assigned, WorkItemState.InProgress) => true,
        (WorkItemState.InProgress, WorkItemState.Blocked) => true,
        (WorkItemState.Blocked, WorkItemState.InProgress) => true,
        (WorkItemState.InProgress, WorkItemState.Completed) => true,
        _ => false
    };

    private sealed class Unsubscriber(List<IObserver<WorkflowTransition>> observers, IObserver<WorkflowTransition> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

public sealed class WorkflowAuditObserver(Action<string> write) : IObserver<WorkflowTransition>
{
    public void OnNext(WorkflowTransition value) => write($"Audit: {value.Title} {value.OldState} -> {value.NewState}");
    public void OnError(Exception error) => write($"Audit error: {error.Message}");
    public void OnCompleted() => write("Audit completed.");
}

public sealed class WorkflowDashboardObserver(Action<string> write) : IObserver<WorkflowTransition>
{
    public void OnNext(WorkflowTransition value) => write($"Dashboard: show {value.NewState} for #{value.TaskId}");
    public void OnError(Exception error) => write($"Dashboard error: {error.Message}");
    public void OnCompleted() => write("Dashboard completed.");
}

public sealed class WorkflowTeamObserver(Action<string> write) : IObserver<WorkflowTransition>
{
    public void OnNext(WorkflowTransition value) => write($"Team: notify team about {value.Title} now {value.NewState}");
    public void OnError(Exception error) => write($"Team error: {error.Message}");
    public void OnCompleted() => write("Team completed.");
}

public static class WorkflowDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 6 - Business State Changes");

        var provider = new TaskWorkflowProvider();
        using var audit = provider.Subscribe(new WorkflowAuditObserver(write));
        using var dashboard = provider.Subscribe(new WorkflowDashboardObserver(write));
        using var team = provider.Subscribe(new WorkflowTeamObserver(write));

        WriteResult(provider.TryMoveTo(601, "Deploy feature", WorkItemState.Assigned), "Created -> Assigned", write);
        WriteResult(provider.TryMoveTo(601, "Deploy feature", WorkItemState.Completed), "Assigned -> Completed", write);
        WriteResult(provider.TryMoveTo(601, "Deploy feature", WorkItemState.InProgress), "Assigned -> InProgress", write);
        WriteResult(provider.TryMoveTo(601, "Deploy feature", WorkItemState.Completed), "InProgress -> Completed", write);

        write("The provider controls state; observers react but do not own the workflow.");
    }

    private static void WriteResult(bool success, string transition, Action<string> write) =>
        write(success ? $"Accepted: {transition}" : $"Rejected: {transition}; observers were not notified.");
}
