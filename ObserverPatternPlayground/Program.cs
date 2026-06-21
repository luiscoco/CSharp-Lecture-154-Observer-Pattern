using ObserverPatternExamples.Prompt01_Playground;
using ObserverPatternExamples.Prompt02_Manual;
using ObserverPatternExamples.Prompt03_IObservable;
using ObserverPatternExamples.Prompt04_DisposableUnsubscription;
using ObserverPatternExamples.Prompt05_PollingVsPush;
using ObserverPatternExamples.Prompt06_Workflow;
using ObserverPatternExamples.Prompt07_EventsComparison;
using ObserverPatternExamples.Prompt08_IndependentObservers;
using ObserverPatternExamples.Prompt09_FilteringObservers;
using ObserverPatternExamples.Prompt10_ErrorCompletion;
using ObserverPatternExamples.Prompt11_MemoryLeakRisk;
using ObserverPatternExamples.Prompt12_AsyncProcessing;
using ObserverPatternExamples.Prompt13_Comparison;
using ObserverPatternExamples.Prompt15_ReviewNotes;

var demos = new Dictionary<string, Func<Action<string>, Task>>(StringComparer.OrdinalIgnoreCase)
{
    ["1"] = write => RunSync(PlaygroundDemo.Run, write),
    ["2"] = write => RunSync(ManualObserverDemo.Run, write),
    ["3"] = write => RunSync(IObservableDemo.Run, write),
    ["4"] = write => RunSync(DisposableDemo.Run, write),
    ["5"] = write => RunSync(PollingVsPushDemo.Run, write),
    ["6"] = write => RunSync(WorkflowDemo.Run, write),
    ["7"] = write => RunSync(EventsComparisonDemo.Run, write),
    ["8"] = write => RunSync(IndependentObserversDemo.Run, write),
    ["9"] = write => RunSync(FilteringObserversDemo.Run, write),
    ["10"] = write => RunSync(ErrorCompletionDemo.Run, write),
    ["11"] = write => RunSync(MemoryLeakRiskDemo.Run, write),
    ["12"] = AsyncProcessingDemo.RunAsync,
    ["13"] = write => RunSync(PatternComparisonDemo.Run, write),
    ["15"] = write => RunSync(ReviewNotes.Run, write)
};

if (args.Length == 0 || args[0].Equals("all", StringComparison.OrdinalIgnoreCase))
{
    foreach (var demo in demos)
    {
        await demo.Value(Console.WriteLine);
        Console.WriteLine();
    }

    return;
}

if (!demos.TryGetValue(args[0], out var selectedDemo))
{
    Console.WriteLine("Unknown demo. Use one of: all, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15.");
    return;
}

await selectedDemo(Console.WriteLine);

static Task RunSync(Action<Action<string>> demo, Action<string> write)
{
    demo(write);
    return Task.CompletedTask;
}
