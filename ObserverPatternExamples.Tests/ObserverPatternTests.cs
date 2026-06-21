using ObserverPatternExamples.Prompt03_IObservable;
using ObserverPatternExamples.Prompt04_DisposableUnsubscription;
using ObserverPatternExamples.Prompt06_Workflow;
using ObserverPatternExamples.Prompt09_FilteringObservers;
using ObserverPatternExamples.Prompt12_AsyncProcessing;

namespace ObserverPatternExamples.Tests;

public sealed class ObserverPatternTests
{
    [Fact]
    public void ObserverReceivesNotificationWhenProviderPublishesUpdate()
    {
        var stream = new TaskStatusStream();
        var observer = new RecordingObserver<TaskStatusUpdate>();
        stream.Subscribe(observer);

        stream.Publish(new TaskStatusUpdate(1, "Write tests", "Created", DateTime.UtcNow));

        Assert.Single(observer.Values);
    }

    [Fact]
    public void MultipleObserversReceiveTheSameNotification()
    {
        var stream = new TaskStatusStream();
        var first = new RecordingObserver<TaskStatusUpdate>();
        var second = new RecordingObserver<TaskStatusUpdate>();
        stream.Subscribe(first);
        stream.Subscribe(second);

        stream.Publish(new TaskStatusUpdate(2, "Notify everyone", "InProgress", DateTime.UtcNow));

        Assert.Single(first.Values);
        Assert.Single(second.Values);
        Assert.Equal(first.Values[0], second.Values[0]);
    }

    [Fact]
    public void UnsubscribedObserverDoesNotReceiveNewNotifications()
    {
        var provider = new SafeTaskUpdateProvider();
        var observerA = new RecordingObserver<SubscriptionTaskUpdate>();
        var observerB = new RecordingObserver<SubscriptionTaskUpdate>();
        var subscriptionA = provider.Subscribe(observerA);
        provider.Subscribe(observerB);

        provider.Publish(new SubscriptionTaskUpdate("Task", "First"));
        subscriptionA.Dispose();
        provider.Publish(new SubscriptionTaskUpdate("Task", "Second"));

        Assert.Single(observerA.Values);
        Assert.Equal(2, observerB.Values.Count);
    }

    [Fact]
    public void ObserverReceivesCorrectPayloadData()
    {
        var stream = new TaskStatusStream();
        var observer = new RecordingObserver<TaskStatusUpdate>();
        stream.Subscribe(observer);

        stream.Publish(new TaskStatusUpdate(4, "Capture payload", "Completed", DateTime.UtcNow));

        var payload = Assert.Single(observer.Values);
        Assert.Equal(4, payload.TaskId);
        Assert.Equal("Capture payload", payload.Title);
        Assert.Equal("Completed", payload.Status);
    }

    [Fact]
    public void OnCompletedIsCalledWhenProviderCompletesTheNotificationStream()
    {
        var stream = new TaskStatusStream();
        var observer = new RecordingObserver<TaskStatusUpdate>();
        stream.Subscribe(observer);

        stream.Complete();

        Assert.True(observer.Completed);
    }

    [Fact]
    public void OnErrorIsCalledWhenProviderReportsAnError()
    {
        var stream = new TaskStatusStream();
        var observer = new RecordingObserver<TaskStatusUpdate>();
        stream.Subscribe(observer);

        stream.Fail(new InvalidOperationException("Import failed"));

        Assert.NotNull(observer.Error);
        Assert.Equal("Import failed", observer.Error!.Message);
    }

    [Fact]
    public void InvalidBusinessTransitionDoesNotNotifyObservers()
    {
        var provider = new TaskWorkflowProvider();
        var observer = new RecordingObserver<WorkflowTransition>();
        provider.Subscribe(observer);

        var accepted = provider.TryMoveTo(7, "Invalid jump", WorkItemState.Completed);

        Assert.False(accepted);
        Assert.Empty(observer.Values);
    }

    [Fact]
    public void FilteringObserverReactsOnlyToMatchingUpdates()
    {
        var provider = new FilteringTaskProvider();
        var highPriorityObserver = new HighPriorityObserver(_ => { });
        provider.Subscribe(highPriorityObserver);

        provider.Publish(new FilteringTaskUpdate(8, "Normal task", "Created", "Low", DateTime.UtcNow.AddDays(1)));
        provider.Publish(new FilteringTaskUpdate(9, "Urgent task", "Created", "High", DateTime.UtcNow.AddDays(1)));

        Assert.Equal(1, highPriorityObserver.Matches);
    }

    [Fact]
    public async Task AsyncSubscriberCanBeAwaited()
    {
        var provider = new AsyncTaskNotificationProvider();
        var received = false;

        provider.Subscribe(async _ =>
        {
            await Task.Delay(1);
            received = true;
        });

        await provider.PublishAsync(new AsyncTaskUpdate(9, "Async task", "Completed"), _ => { });

        Assert.True(received);
    }

    private sealed class RecordingObserver<T> : IObserver<T>
    {
        public List<T> Values { get; } = [];
        public Exception? Error { get; private set; }
        public bool Completed { get; private set; }

        public void OnNext(T value) => Values.Add(value);
        public void OnError(Exception error) => Error = error;
        public void OnCompleted() => Completed = true;
    }
}
