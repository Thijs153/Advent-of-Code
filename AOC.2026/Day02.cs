namespace AOC._2026;

public class Day02
{
    private readonly string _input = File.ReadAllText("Inputs/Day02.txt");

    private const string Field = "roygbv";
    private const string OptimalOrder = "rvbgyo";

    [Fact]
    public void Part1() => Distance(_input).Should().Be(3337);

    [Fact]
    public void Part2() => Distance(_input.OrderBy(OptimalOrder.IndexOf)).Should().Be(5539);
    
    private static int Distance(IEnumerable<char> program)
    {
        var pos = 0;
        foreach (var nextTarget in program)
        {
            var cur = pos % Field.Length;
            var target = Field.IndexOf(nextTarget);
            pos += (target - cur - 1 + Field.Length) % Field.Length + 1;
        }

        return pos;
    }
}