namespace ObserverPatternExamples.Prompt07_EventsComparison;

public sealed class TaskChangedEventArgs(int taskId, string title, string status) : EventArgs
{
    public int TaskId { get; } = taskId;
    public string Title { get; } = title;
    public string Status { get; } = status;
}

public sealed class EventTaskPublisher
{
    public event EventHandler<TaskChangedEventArgs>? TaskChanged;

    public void ChangeStatus(int taskId, string title, string status) =>
        TaskChanged?.Invoke(this, new TaskChangedEventArgs(taskId, title, status));
}

public sealed record TaskChangedNotification(int TaskId, string Title, string Status);

public sealed class ObservableTaskPublisher : IObservable<TaskChangedNotification>
{
    private readonly List<IObserver<TaskChangedNotification>> _observers = [];

    public IDisposable Subscribe(IObserver<TaskChangedNotification> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        return new Unsubscriber(_observers, observer);
    }

    public void ChangeStatus(int taskId, string title, string status)
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(new TaskChangedNotification(taskId, title, status));
        }
    }

    public void Complete()
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.OnCompleted();
        }

        _observers.Clear();
    }

    private sealed class Unsubscriber(List<IObserver<TaskChangedNotification>> observers, IObserver<TaskChangedNotification> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

public sealed class TaskChangedStreamObserver(string name, Action<string> write) : IObserver<TaskChangedNotification>
{
    public void OnNext(TaskChangedNotification value) => write($"{name}: observable received {value.Title} -> {value.Status}");
    public void OnError(Exception error) => write($"{name}: observable error {error.Message}");
    public void OnCompleted() => write($"{name}: observable completed");
}

public static class EventsComparisonDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 7 - Observer Pattern and C# Events");

        var eventPublisher = new EventTaskPublisher();
        EventHandler<TaskChangedEventArgs> eventHandler = (_, args) =>
            write($"Event handler: {args.Title} -> {args.Status}");

        // Events are simple and good for local object notifications.
        eventPublisher.TaskChanged += eventHandler;
        eventPublisher.ChangeStatus(701, "Compare patterns", "InProgress");
        eventPublisher.TaskChanged -= eventHandler;
        eventPublisher.ChangeStatus(701, "Compare patterns", "Completed");

        var observablePublisher = new ObservableTaskPublisher();
        using var subscription = observablePublisher.Subscribe(new TaskChangedStreamObserver("Observer", write));

        // IObservable/IObserver is useful for stream-like push notifications with data, errors, and completion.
        observablePublisher.ChangeStatus(702, "Compare streams", "InProgress");
        subscription.Dispose();
        observablePublisher.ChangeStatus(702, "Compare streams", "Completed");
        observablePublisher.Complete();

        write("Both approaches use publisher/subscriber decoupling; events are simpler for many everyday .NET cases.");
    }
}
