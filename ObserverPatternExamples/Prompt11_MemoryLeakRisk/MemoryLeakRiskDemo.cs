namespace ObserverPatternExamples.Prompt11_MemoryLeakRisk;

public sealed record LongLivedTaskStatus(string Status);

public sealed class GlobalTaskStatusProvider : IObservable<LongLivedTaskStatus>
{
    private readonly List<IObserver<LongLivedTaskStatus>> _observers = [];

    public int ObserverCount => _observers.Count;

    public IDisposable Subscribe(IObserver<LongLivedTaskStatus> observer)
    {
        _observers.Add(observer);
        return new Unsubscriber(_observers, observer);
    }

    public void Publish(string status)
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.OnNext(new LongLivedTaskStatus(status));
        }
    }

    private sealed class Unsubscriber(List<IObserver<LongLivedTaskStatus>> observers, IObserver<LongLivedTaskStatus> observer) : IDisposable
    {
        public void Dispose() => observers.Remove(observer);
    }
}

public sealed class TemporaryStatusObserver(string name, Action<string> write) : IObserver<LongLivedTaskStatus>
{
    public void OnNext(LongLivedTaskStatus value) => write($"{name}: received {value.Status}");
    public void OnError(Exception error) => write($"{name}: error {error.Message}");
    public void OnCompleted() => write($"{name}: completed");
}

public static class MemoryLeakRiskDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 11 - Observer Pattern and Memory-Leak-Like Risk");

        var globalProvider = new GlobalTaskStatusProvider();

        globalProvider.Subscribe(new TemporaryStatusObserver("Temporary observer without dispose", write));
        write($"Forgotten subscription count: {globalProvider.ObserverCount}");
        globalProvider.Publish("Still receiving after temporary work ended");

        using (globalProvider.Subscribe(new TemporaryStatusObserver("Temporary observer with dispose", write)))
        {
            write($"During scoped subscription count: {globalProvider.ObserverCount}");
            globalProvider.Publish("Scoped observer receives this");
        }

        write($"After Dispose count: {globalProvider.ObserverCount}");
        write("The provider holding observer references can keep observers alive in desktop apps, services, and long-running processes.");
    }
}
