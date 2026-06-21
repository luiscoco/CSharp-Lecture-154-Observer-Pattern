namespace ObserverPatternExamples.Prompt03_IObservable;

public sealed record TaskStatusUpdate(int TaskId, string Title, string Status, DateTime UpdatedAt);

// IObservable<T> is the provider. It stores observers and publishes stream notifications.
public sealed class TaskStatusStream : IObservable<TaskStatusUpdate>
{
    private readonly List<IObserver<TaskStatusUpdate>> _observers = [];
    private bool _isCompleted;

    public IDisposable Subscribe(IObserver<TaskStatusUpdate> observer)
    {
        if (!_isCompleted && !_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        return new Unsubscriber(_observers, observer);
    }

    // OnNext sends data to the receivers.
    public void Publish(TaskStatusUpdate update)
    {
        if (_isCompleted)
        {
            return;
        }

        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(update);
        }
    }

    // OnError sends failure information.
    public void Fail(Exception exception)
    {
        if (_isCompleted)
        {
            return;
        }

        _isCompleted = true;
        foreach (var observer in _observers.ToArray())
        {
            observer.OnError(exception);
        }

        _observers.Clear();
    }

    // OnCompleted signals the end of notifications.
    public void Complete()
    {
        if (_isCompleted)
        {
            return;
        }

        _isCompleted = true;
        foreach (var observer in _observers.ToArray())
        {
            observer.OnCompleted();
        }

        _observers.Clear();
    }

    private sealed class Unsubscriber(List<IObserver<TaskStatusUpdate>> observers, IObserver<TaskStatusUpdate> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

// IObserver<T> is the receiver. Each observer implements OnNext, OnError, and OnCompleted.
public sealed class StreamConsoleObserver(Action<string> write) : IObserver<TaskStatusUpdate>
{
    public void OnNext(TaskStatusUpdate value) => write($"Console stream: {value.Title} is {value.Status}.");
    public void OnError(Exception error) => write($"Console stream error: {error.Message}");
    public void OnCompleted() => write("Console stream: completed.");
}

public sealed class StreamAuditObserver(Action<string> write) : IObserver<TaskStatusUpdate>
{
    public void OnNext(TaskStatusUpdate value) => write($"Audit stream: task {value.TaskId} at {value.UpdatedAt:HH:mm:ss} UTC.");
    public void OnError(Exception error) => write($"Audit stream error: {error.Message}");
    public void OnCompleted() => write("Audit stream: completed.");
}

public sealed class StreamDashboardObserver(Action<string> write) : IObserver<TaskStatusUpdate>
{
    public void OnNext(TaskStatusUpdate value) => write($"Dashboard stream: repaint status '{value.Status}'.");
    public void OnError(Exception error) => write($"Dashboard stream error banner: {error.Message}");
    public void OnCompleted() => write("Dashboard stream: no more updates.");
}

public static class IObservableDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 3 - IObservable<T> and IObserver<T>");

        var successfulStream = new TaskStatusStream();
        using var console = successfulStream.Subscribe(new StreamConsoleObserver(write));
        using var audit = successfulStream.Subscribe(new StreamAuditObserver(write));
        using var dashboard = successfulStream.Subscribe(new StreamDashboardObserver(write));

        successfulStream.Publish(new TaskStatusUpdate(301, "Create onboarding checklist", "Created", DateTime.UtcNow));
        successfulStream.Publish(new TaskStatusUpdate(301, "Create onboarding checklist", "Completed", DateTime.UtcNow));
        successfulStream.Complete();

        var failedStream = new TaskStatusStream();
        using var failedConsole = failedStream.Subscribe(new StreamConsoleObserver(write));
        failedStream.Publish(new TaskStatusUpdate(302, "Import task list", "InProgress", DateTime.UtcNow));
        failedStream.Fail(new InvalidOperationException("Demo stream failure"));
    }
}
