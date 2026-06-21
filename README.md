# Observer Pattern Practice

This workspace contains separate folders for the Observer Pattern practice prompts.

## Projects

- `ObserverPatternExamples`: reusable example code, organized by prompt folder.
- `ObserverPatternPlayground`: console runner for demos.
- `ObserverPatternExamples.Tests`: xUnit tests for Prompt 14.

## Prompt Folders

- `Prompt01_Playground`: beginner-friendly task status provider and observers.
- `Prompt02_Manual`: manual observer pattern without `IObservable<T>` or `IObserver<T>`.
- `Prompt03_IObservable`: standard .NET `IObservable<T>` and `IObserver<T>`.
- `Prompt04_DisposableUnsubscription`: safe unsubscription with `IDisposable`.
- `Prompt05_PollingVsPush`: polling compared with push notifications.
- `Prompt06_Workflow`: valid business state transitions only.
- `Prompt07_EventsComparison`: C# events compared with `IObservable<T>`.
- `Prompt08_IndependentObservers`: multiple observers reacting independently.
- `Prompt09_FilteringObservers`: observers filtering internally.
- `Prompt10_ErrorCompletion`: focused `OnNext`, `OnError`, and `OnCompleted` example.
- `Prompt11_MemoryLeakRisk`: long-lived provider and unsubscription risk.
- `Prompt12_AsyncProcessing`: practical async observer-style callbacks.
- `Prompt13_Comparison`: Observer vs Mediator vs Event Bus.
- `Prompt15_ReviewNotes`: final teaching review notes.

Prompt 14 is implemented by the `ObserverPatternExamples.Tests` project.

## How To Run

Run all demos:

```bash
dotnet run --project ObserverPatternPlayground -- all
```

Run one demo:

```bash
dotnet run --project ObserverPatternPlayground -- 1
dotnet run --project ObserverPatternPlayground -- 12
```

Run tests:

```bash
dotnet test
```

## Expected Output

The console runner prints headings such as:

```text
Prompt 1 - Observer Pattern Playground
Provider: ConsoleTaskObserver subscribed.
Provider: task 101 changed from Unknown to InProgress.
Console: 'Prepare lecture notes' is now InProgress.
Audit: task 101 moved Unknown -> InProgress at 12:34:56 UTC.
Dashboard: refresh card #101 with status InProgress.
```

Other demos show subscription, unsubscription, filtering, error handling, completion,
event comparison, memory-leak-like subscription risk, and async notification flow.
