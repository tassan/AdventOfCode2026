using System.Diagnostics;
using AdventOfCode;
using AdventOfCode.Inputs;

// Usage:
//   dotnet run --project src/AdventOfCode.ConsoleApp              -> runs every day that has an input file
//   dotnet run --project src/AdventOfCode.ConsoleApp -- 3         -> runs day 3 with assets/day3/input.txt
//   dotnet run --project src/AdventOfCode.ConsoleApp -- 3 example.txt

var file = args.Length > 1 ? args[1] : "input.txt";

var days = args.Length > 0
    ? [Puzzles.Get(int.Parse(args[0]))]
    : Puzzles.All.Where(d => Input.Exists(d.Day, file)).ToList();

foreach (var day in days)
{
    if (!Input.Exists(day.Day, file))
    {
        Console.WriteLine($"Day {day.Day}: missing {Input.PathFor(day.Day, file)}");
        continue;
    }

    var input = day.ReadInput(file);
    Run(day.Day, 1, () => day.Part1(input));
    Run(day.Day, 2, () => day.Part2(input));
}

static void Run(int day, int part, Func<object> solve)
{
    var sw = Stopwatch.StartNew();
    var result = solve();
    sw.Stop();
    Console.WriteLine($"Day {day,2} Part {part}: {result,-20} ({sw.Elapsed.TotalMilliseconds:F1} ms)");
}
