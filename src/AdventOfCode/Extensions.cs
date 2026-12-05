namespace AdventOfCode;

/// <summary>Small parsing helpers that come up in almost every puzzle.</summary>
public static class Extensions
{
    public static string[] Lines(this string input) => input.Split('\n');

    /// <summary>Splits input into blank-line-separated blocks.</summary>
    public static string[] Blocks(this string input) => input.Split("\n\n");

    public static long[] Longs(this string input) =>
        System.Text.RegularExpressions.Regex.Matches(input, @"-?\d+").Select(m => long.Parse(m.Value)).ToArray();

    public static char[][] Grid(this string input) => input.Lines().Select(l => l.ToCharArray()).ToArray();
}
