namespace ObserverPatternExamples.Prompt08_IndependentObservers;

public sealed record IndependentTaskUpdate(int TaskId, string Title, string Status, string Priority);

public sealed class TaskNotificationProvider : IObservable<IndependentTaskUpdate>
{
    private readonly List<IObserver<IndependentTaskUpdate>> _observers = [];

    public IDisposable Subscribe(IObserver<IndependentTaskUpdate> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        return new Unsubscriber(_observers, observer);
    }

    public void Publish(IndependentTaskUpdate update)
    {
        // Loose coupling: the provider only knows IObserver<TaskUpdate>.
        // Open/closed principle: add a new observer without changing this provider.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(update);
        }
    }

    private sealed class Unsubscriber(List<IObserver<IndependentTaskUpdate>> observers, IObserver<IndependentTaskUpdate> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

public sealed class ConsoleObserver(Action<string> write) : IObserver<IndependentTaskUpdate>
{
    public void OnNext(IndependentTaskUpdate value) => write($"Console: {value.Title} is {value.Status}");
    public void OnError(Exception error) => write($"Console error: {error.Message}");
    public void OnCompleted() => write("Console completed.");
}

public sealed class AuditObserver(Action<string> write) : IObserver<IndependentTaskUpdate>
{
    public List<string> Messages { get; } = [];

    public void OnNext(IndependentTaskUpdate value)
    {
        var message = $"Audit: #{value.TaskId} {value.Status}";
        Messages.Add(message);
        write(message);
    }

    public void OnError(Exception error) => write($"Audit error: {error.Message}");
    public void OnCompleted() => write("Audit completed.");
}

public sealed class MetricsObserver(Action<string> write) : IObserver<IndependentTaskUpdate>
{
    public int TotalUpdates { get; private set; }

    public void OnNext(IndependentTaskUpdate value)
    {
        TotalUpdates++;
        write($"Metrics: total updates = {TotalUpdates}");
    }

    public void OnError(Exception error) => write($"Metrics error: {error.Message}");
    public void OnCompleted() => write("Metrics completed.");
}

public sealed class ExecutiveDashboardObserver(Action<string> write) : IObserver<IndependentTaskUpdate>
{
    public int HighPriorityUpdates { get; private set; }

    public void OnNext(IndependentTaskUpdate value)
    {
        if (value.Priority == "High")
        {
            HighPriorityUpdates++;
            write($"Executive dashboard: high-priority task {value.TaskId} changed.");
        }
    }

    public void OnError(Exception error) => write($"Executive dashboard error: {error.Message}");
    public void OnCompleted() => write("Executive dashboard completed.");
}

public static class IndependentObserversDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 8 - Multiple Independent Observers");

        var provider = new TaskNotificationProvider();
        using var console = provider.Subscribe(new ConsoleObserver(write));
        using var audit = provider.Subscribe(new AuditObserver(write));
        using var metrics = provider.Subscribe(new MetricsObserver(write));
        using var executive = provider.Subscribe(new ExecutiveDashboardObserver(write));

        provider.Publish(new IndependentTaskUpdate(801, "Fix production issue", "Blocked", "High"));
        provider.Publish(new IndependentTaskUpdate(802, "Update docs", "Completed", "Low"));

        write("Adding a new observer does not require changing the provider.");
    }
}
