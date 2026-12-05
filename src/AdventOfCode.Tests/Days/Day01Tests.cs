using AdventOfCode.Days;

namespace AdventOfCode.Tests.Days;

public class Day01Tests
{
    private readonly Day01 _day = new();

    // Occurrences: 57×6, 43×5, 76×4, 78×3, 45×2, 55×1
    private static readonly int[] Example =
    [
        57, 57, 55, 57,
        76, 78, 57, 45,
        43, 78, 43, 76,
        43, 78, 57, 45,
        57, 76, 43, 43,
        76
    ];

    private static string ExampleInput => string.Join('\n', Example);

    [Fact]
    public void Part1_Example_MultipliesTheThreeMostFrequentNumbers() =>
        Assert.Equal(57L * 43 * 76, _day.Part1(ExampleInput)); // 186276

    [Fact]
    public void Part2_Example_MultipliesTheThreeLeastFrequentNumbers() =>
        Assert.Equal(55L * 45 * 78, _day.Part2(ExampleInput)); // 193050

    [Fact]
    public void Part1_SingleRepeatedNumber_ReturnsThatNumber() =>
        Assert.Equal(7L, _day.Part1("7\n7\n7"));
}
