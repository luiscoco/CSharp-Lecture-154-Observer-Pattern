namespace ObserverPatternExamples.Prompt13_Comparison;

public sealed record ComparisonTaskMessage(string Title, string Status);

public sealed class MiniObserverSubject
{
    private readonly List<Action<ComparisonTaskMessage>> _observers = [];

    public void Subscribe(Action<ComparisonTaskMessage> observer) => _observers.Add(observer);

    public void Publish(ComparisonTaskMessage message)
    {
        // Observer: the subject directly maintains observers.
        foreach (var observer in _observers)
        {
            observer(message);
        }
    }
}

public sealed class TaskMediator(Action<string> write)
{
    public void AssignTask(string title, string assignee)
    {
        // Mediator: a central object coordinates communication between colleagues.
        write($"Mediator: assign '{title}', notify {assignee}, and update board.");
    }
}

public sealed class MiniEventBus
{
    private readonly List<Action<object>> _handlers = [];

    public void Subscribe(Action<object> handler) => _handlers.Add(handler);

    public void Publish(object message)
    {
        // Event Bus: messages are published through a shared bus abstraction.
        foreach (var handler in _handlers)
        {
            handler(message);
        }
    }
}

public static class PatternComparisonDemo
{
    public static void Run(Action<string> write)
    {
        write("Prompt 13 - Observer vs Mediator vs Event Bus");

        var observerSubject = new MiniObserverSubject();
        observerSubject.Subscribe(message => write($"Observer subscriber: {message.Title} -> {message.Status}"));
        observerSubject.Publish(new ComparisonTaskMessage("Compare patterns", "Created"));

        var mediator = new TaskMediator(write);
        mediator.AssignTask("Compare patterns", "Mina");

        var eventBus = new MiniEventBus();
        eventBus.Subscribe(message => write($"Event bus subscriber saw message type {message.GetType().Name}."));
        eventBus.Publish(new ComparisonTaskMessage("Compare patterns", "Completed"));
    }
}
