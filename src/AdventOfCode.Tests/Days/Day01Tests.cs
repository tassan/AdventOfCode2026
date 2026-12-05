using AdventOfCode.Days;
using AdventOfCode.Inputs;

namespace AdventOfCode.Tests.Days;

// Template: copy this file for each day. Paste the puzzle's example into
// assets/day1/example.txt and fill in the expected answers.
public class Day01Tests
{
    private readonly Day01 _day = new();

    [Fact(Skip = "Fill in example and expected answer")]
    public void Part1_Example() =>
        Assert.Equal("TODO", _day.Part1(Input.Read(1, "example.txt")).ToString());

    [Fact(Skip = "Fill in example and expected answer")]
    public void Part2_Example() =>
        Assert.Equal("TODO", _day.Part2(Input.Read(1, "example.txt")).ToString());
}
