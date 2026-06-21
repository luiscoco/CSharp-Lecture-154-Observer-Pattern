namespace ObserverPatternExamples.Prompt10_ErrorCompletion;

public sealed record TaskImportNotification(int ImportedCount, int TotalCount, string Message);

public sealed class TaskImportProvider : IObservable<TaskImportNotification>
{
    private readonly List<IObserver<TaskImportNotification>> _observers = [];
    private bool _finished;

    public IDisposable Subscribe(IObserver<TaskImportNotification> observer)
    {
        if (!_finished && !_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        return new Unsubscriber(_observers, observer);
    }

    public void ImportSuccessfully(int totalCount)
    {
        for (var imported = 1; imported <= totalCount; imported++)
        {
            Publish(new TaskImportNotification(imported, totalCount, $"Imported task {imported}."));
        }

        Complete();
    }

    public void ImportWithFailure()
    {
        Publish(new TaskImportNotification(1, 3, "Imported task 1."));
        Fail(new InvalidOperationException("CSV row 2 has an invalid task id."));
    }

    private void Publish(TaskImportNotification notification)
    {
        if (_finished)
        {
            return;
        }

        // OnNext means new data is available.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(notification);
        }
    }

    private void Fail(Exception exception)
    {
        if (_finished)
        {
            return;
        }

        _finished = true;
        // OnError means the stream failed; observers should not expect more notifications.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnError(exception);
        }
    }

    private void Complete()
    {
        if (_finished)
        {
            return;
        }

        _finished = true;
        // OnCompleted means the provider has finished sending notifications.
        foreach (var observer in _observers.ToArray())
        {
            observer.OnCompleted();
        }
    }

    private sealed class Unsubscriber(List<IObserver<TaskImportNotification>> observers, IObserver<TaskImportNotification> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

public sealed class ImportConsoleObserver(string name, Action<string> write) : IObserver<TaskImportNotification>
{
    public void OnNext(TaskImportNotification value) => write($"{name}: progress {value.ImportedCount}/{value.TotalCount} - {value.Message}");
    public void OnError(Exception error) => write($"{name}: import failed - {error.Message}");
    public void OnCompleted() => write($"{name}: import completed successfully.");
}

public static class ErrorCompletionDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 10 - OnNext, OnError, and OnCompleted");

        var successfulImport = new TaskImportProvider();
        using var successSubscription = successfulImport.Subscribe(new ImportConsoleObserver("Success observer", write));
        successfulImport.ImportSuccessfully(2);

        var failedImport = new TaskImportProvider();
        using var failureSubscription = failedImport.Subscribe(new ImportConsoleObserver("Failure observer", write));
        failedImport.ImportWithFailure();
    }
}
