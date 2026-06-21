namespace ObserverPatternExamples.Prompt09_FilteringObservers;

public sealed record FilteringTaskUpdate(int TaskId, string Title, string Status, string Priority, DateTime DueDate);

public sealed class FilteringTaskProvider : IObservable<FilteringTaskUpdate>
{
    private readonly List<IObserver<FilteringTaskUpdate>> _observers = [];

    public IDisposable Subscribe(IObserver<FilteringTaskUpdate> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        return new Unsubscriber(_observers, observer);
    }

    public void Publish(FilteringTaskUpdate update)
    {
        // The provider broadcasts every update. Observers decide whether they care.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(update);
        }
    }

    private sealed class Unsubscriber(List<IObserver<FilteringTaskUpdate>> observers, IObserver<FilteringTaskUpdate> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

public abstract class FilteringObserverBase(Action<string> write) : IObserver<FilteringTaskUpdate>
{
    public int Matches { get; private set; }

    public void OnNext(FilteringTaskUpdate value)
    {
        if (!ShouldReact(value))
        {
            return;
        }

        Matches++;
        write($"{GetType().Name}: reacted to {value.Title}");
    }

    public void OnError(Exception error) => write($"{GetType().Name}: error {error.Message}");
    public void OnCompleted() => write($"{GetType().Name}: completed");
    protected abstract bool ShouldReact(FilteringTaskUpdate update);
}

public sealed class HighPriorityObserver(Action<string> write) : FilteringObserverBase(write)
{
    protected override bool ShouldReact(FilteringTaskUpdate update) => update.Priority == "High";
}

public sealed class CompletedTaskObserver(Action<string> write) : FilteringObserverBase(write)
{
    protected override bool ShouldReact(FilteringTaskUpdate update) => update.Status == "Completed";
}

public sealed class OverdueTaskObserver(Action<string> write) : FilteringObserverBase(write)
{
    protected override bool ShouldReact(FilteringTaskUpdate update) => update.DueDate.Date < DateTime.UtcNow.Date && update.Status != "Completed";
}

public static class FilteringObserversDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 9 - Filtering Observers");

        var provider = new FilteringTaskProvider();
        using var high = provider.Subscribe(new HighPriorityObserver(write));
        using var completed = provider.Subscribe(new CompletedTaskObserver(write));
        using var overdue = provider.Subscribe(new OverdueTaskObserver(write));

        provider.Publish(new FilteringTaskUpdate(901, "Escalate outage", "InProgress", "High", DateTime.UtcNow.AddDays(1)));
        provider.Publish(new FilteringTaskUpdate(902, "Close sprint board", "Completed", "Medium", DateTime.UtcNow.AddDays(-1)));
        provider.Publish(new FilteringTaskUpdate(903, "Renew certificate", "Blocked", "Medium", DateTime.UtcNow.AddDays(-2)));

        write("Keeping filtering inside observers keeps the provider simple. Advanced reactive systems can move filtering elsewhere.");
    }
}
