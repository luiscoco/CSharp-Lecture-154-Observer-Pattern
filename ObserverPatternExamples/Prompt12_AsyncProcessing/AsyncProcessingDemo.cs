namespace ObserverPatternExamples.Prompt12_AsyncProcessing;

public sealed record AsyncTaskUpdate(int TaskId, string Title, string Status);

public sealed class AsyncTaskNotificationProvider
{
    private readonly List<Func<AsyncTaskUpdate, Task>> _subscribers = [];

    public IDisposable Subscribe(Func<AsyncTaskUpdate, Task> subscriber)
    {
        _subscribers.Add(subscriber);
        return new Unsubscriber(_subscribers, subscriber);
    }

    public async Task PublishAsync(AsyncTaskUpdate update, Action<string> write)
    {
        foreach (var subscriber in _subscribers.ToArray())
        {
            try
            {
                // Task-returning callbacks can be awaited and tested.
                await subscriber(update);
            }
            catch (Exception ex)
            {
                // Do not silently lose exceptions from one async subscriber.
                write($"Async subscriber failed: {ex.Message}");
            }
        }
    }

    private sealed class Unsubscriber(List<Func<AsyncTaskUpdate, Task>> subscribers, Func<AsyncTaskUpdate, Task> subscriber) : IDisposable
    {
        public void Dispose() => subscribers.Remove(subscriber);
    }
}

public static class AsyncProcessingDemo
{
    public static async Task RunAsync(Action<string> write)
    {
        write("Prompt 12 - Async Observer-Style Processing");
        write("Classic IObserver<T>.OnNext is synchronous and void-returning, so async void would be dangerous.");

        var provider = new AsyncTaskNotificationProvider();
        using var email = provider.Subscribe(async update =>
        {
            await Task.Delay(20);
            write($"Email subscriber awaited work for {update.Title}.");
        });

        using var audit = provider.Subscribe(async update =>
        {
            await Task.Delay(10);
            write($"Audit subscriber stored {update.Status}.");
        });

        using var failing = provider.Subscribe(async _ =>
        {
            await Task.Delay(5);
            throw new InvalidOperationException("Simulated async failure");
        });

        await provider.PublishAsync(new AsyncTaskUpdate(1201, "Process invoice task", "Completed"), write);
        write("This is not exactly IObserver<T>; it is a practical async adaptation.");
    }
}
