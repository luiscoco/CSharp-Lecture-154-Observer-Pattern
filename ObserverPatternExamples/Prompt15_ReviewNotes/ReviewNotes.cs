namespace ObserverPatternExamples.Prompt15_ReviewNotes;

public static class ReviewNotes
{
    public static void Run(Action<string> write)
    {
        write("Prompt 15 - Final Review Notes");
        write("Subject/provider and observers are separated by interfaces or delegates.");
        write("IObservable<T> examples return IDisposable subscriptions and call OnNext, OnError, and OnCompleted explicitly.");
        write("Events are simpler for local .NET notifications; IObservable<T> is stronger for stream-like data with failure and completion.");
        write("Observers never access provider internals; the provider owns state and broadcasts facts that happened.");
        write("Async work uses Task-returning callbacks instead of async void so errors can be awaited and tested.");
        write("Teaching note: Observer means a publisher tells interested subscribers when something changed, without knowing what they will do next.");
    }
}
