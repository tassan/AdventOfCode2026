using AdventOfCode.Inputs;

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

    /// <summary>Reads this day's file from <c>assets/day{Day}/</c> (defaults to <c>input.txt</c>).</summary>
    string ReadInput(string fileName = "input.txt") => Input.Read(Day, fileName);

    object Part1() => Part1(ReadInput());

    object Part2() => Part2(ReadInput());
}
