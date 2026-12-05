using System.Reflection;

namespace AdventOfCode;

public static class Puzzles
{
    public static IReadOnlyList<IDay> All { get; } = typeof(IDay).Assembly.GetTypes()
        .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IDay).IsAssignableFrom(t))
        .Select(t => (IDay)Activator.CreateInstance(t)!)
        .OrderBy(d => d.Day)
        .ToList();

    public static IDay Get(int day) =>
        All.FirstOrDefault(d => d.Day == day) ?? throw new ArgumentException($"Day {day} is not implemented.");
}
