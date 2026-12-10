namespace AOC._2026;

public class Day01
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day01.txt");

    [Fact]
    public void Part1() => Solve(_input, -1).Should().Be(145344468);
    
    [Fact]
    public void Part2() => Solve(_input, 1).Should().Be(11290448);
    
    private static long Solve(string[] input, int dir) => input
        .Select(long.Parse)
        .CountBy(x => x)
        .OrderBy(x => dir * x.Value)
        .Take(3)
        .Aggregate(1L, (acc, x) => acc * x.Key);
}