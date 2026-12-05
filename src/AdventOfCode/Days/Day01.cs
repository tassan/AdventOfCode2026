namespace AdventOfCode.Days;

public class Day01 : IDay
{
    public int Day => 1;

    public object Part1(string input)
    {
        var lines = input.Lines().Select(x => int.Parse(x)).ToList();
        var counting = new Dictionary<int, int>();
        foreach (var line in lines)
            counting[line] = counting.GetValueOrDefault(line) + 1;

        var top3 = counting.OrderByDescending(x => x.Value)
            .Take(3)
            .Select(x => x.Key);

        return top3.Aggregate<int, long>(1, (current, key) => current * key);
    }

    public object Part2(string input)
    {
        var lines = input.Lines().Select(x => int.Parse(x)).ToList();
        var counting = new Dictionary<int, int>();
        foreach (var line in lines)
            counting[line] = counting.GetValueOrDefault(line) + 1;

        var top3 = counting.OrderBy(x => x.Value)
            .Take(3)
            .Select(x => x.Key);

        return top3.Aggregate<int, long>(1, (current, key) => current * key);
    }
}