namespace AdventOfCode;

/// <summary>
/// A single Advent of Code puzzle. Implementations are discovered by reflection,
/// so adding a new class implementing this interface is all that's needed.
/// </summary>
public interface IDay
{
    int Day { get; }

    object Part1(string input);

    object Part2(string input);
}
