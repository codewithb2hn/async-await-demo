using System.Diagnostics;

// A timing illustration: each method simulates a 1-second I/O wait.
// No network, database, cache, Task.Run, or shared application state.
var clock = new Stopwatch();
var spans = new (long Start, long End)[2];

async Task Simulate(int index)
{
    long start = clock.ElapsedMilliseconds;
    await Task.Delay(1000);
    spans[index] = (start, clock.ElapsedMilliseconds);
}

Task Price() => Simulate(0);
Task Stock() => Simulate(1);

async Task Sequential()
{
    await Price();
    await Stock();
}

async Task Concurrent()
{
    var p = Price();
    var s = Stock();
    await Task.WhenAll(p, s);
}

async Task Measure(string label, Func<Task> run)
{
    clock.Restart();
    await run();
    clock.Stop();
    Console.WriteLine($"{label}: {clock.ElapsedMilliseconds} ms");
    Console.WriteLine($"  Price: {spans[0].Start}..{spans[0].End} ms");
    Console.WriteLine($"  Stock: {spans[1].Start}..{spans[1].End} ms");
}

await Measure("Sequential", Sequential);
await Measure("Concurrent", Concurrent);
