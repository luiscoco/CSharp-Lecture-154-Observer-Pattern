namespace ObserverPatternExamples.Prompt04_DisposableUnsubscription;

public sealed record SubscriptionTaskUpdate(string Title, string Status);

public sealed class SafeTaskUpdateProvider : IObservable<SubscriptionTaskUpdate>
{
    private readonly List<IObserver<SubscriptionTaskUpdate>> _observers = [];

    public int ObserverCount => _observers.Count;

    public IDisposable Subscribe(IObserver<SubscriptionTaskUpdate> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }

        // IDisposable is the standard .NET mechanism for cancelling subscriptions.
        return new Unsubscriber(_observers, observer);
    }

    public void Publish(SubscriptionTaskUpdate update)
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(update);
        }
    }

    // Observers should not directly access the provider's private list.
    // The unsubscriber removes only its own observer, preventing unnecessary notifications
    // and reducing memory-leak risk in long-lived publishers.
    private sealed class Unsubscriber(List<IObserver<SubscriptionTaskUpdate>> observers, IObserver<SubscriptionTaskUpdate> observer) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            observers.Remove(observer);
            _disposed = true;
        }
    }
}

public sealed class NamedTaskObserver(string name, Action<string> write) : IObserver<SubscriptionTaskUpdate>
{
    public List<SubscriptionTaskUpdate> Received { get; } = [];

    public void OnNext(SubscriptionTaskUpdate value)
    {
        Received.Add(value);
        write($"{name}: received {value.Title} -> {value.Status}");
    }

    public void OnError(Exception error) => write($"{name}: error {error.Message}");
    public void OnCompleted() => write($"{name}: completed");
}

public static class DisposableDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 4 - Safe IDisposable Unsubscription");

        var provider = new SafeTaskUpdateProvider();
        var observerA = new NamedTaskObserver("Observer A", write);
        var observerB = new NamedTaskObserver("Observer B", write);

        using var subscriptionA = provider.Subscribe(observerA);
        using var subscriptionB = provider.Subscribe(observerB);

        provider.Publish(new SubscriptionTaskUpdate("Write demo", "InProgress"));

        write("Observer A disposes its subscription.");
        subscriptionA.Dispose();

        provider.Publish(new SubscriptionTaskUpdate("Write demo", "Completed"));
        write("Long-lived publishers require careful unsubscription.");
    }
}
