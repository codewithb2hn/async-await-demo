# Async ≠ concurrent

[Watch the Short](https://youtube.com/shorts/EEIB1UFOGy8)

Two C# methods each simulate one second of I/O using `Task.Delay`. The first version awaits one call before starting the other. The second calls both methods before awaiting `Task.WhenAll`.

## Run

With the .NET 8 SDK installed, run:

```sh
dotnet run --configuration Release
```

There are no NuGet dependencies. The console shows the elapsed time and the start and finish time for each call, measured from the beginning of each run.

The recorded run shown in the video took **2,007 ms sequentially** and **1,001 ms with overlapping waits**. Your results may vary. This is a timing illustration using simulated delays, not a network or database benchmark.

Calling `Price()` and `Stock()` starts the work in this example. `Task.WhenAll` gives us one task to await; it does not start the calls. Only overlap operations that can safely run together. For example, EF Core does not support concurrent queries on the same `DbContext`.

- [Asynchronous programming in C#](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)
- [Task.WhenAll](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.whenall)
- [EF Core DbContext threading](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#avoiding-dbcontext-threading-issues)
