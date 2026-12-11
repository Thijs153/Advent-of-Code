namespace AOC._2026;

public class Day03
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day03.txt");

    [Fact]
    public void Part1() => SquareCount(_input, tilted: false).Should().Be(392);

    [Fact]
    public void Part2() => SquareCount(_input, tilted: true).Should().Be(1976);

    private static int SquareCount(string[] map, bool tilted)
    {
        var trees = (
            from row in Enumerable.Range(0, map.Length)
            from col in Enumerable.Range(0, map[row].Length)
            where map[row][col] == '#'
            select (row, col)
        ).ToHashSet();

        // Every square has exactly one edge p -> q with vector (a, b) where a >= 0 and b > 0.
        // Only count that canonical edge, then check the remaining two corners
        // by rotating the edge vector 90 degrees: (a, b) -> (b, -a).
        return (
            from p in trees
            from q in trees
            let a = q.row - p.row
            let b = q.col - p.col
            where a >= 0 && b > 0
            where tilted || a == 0
            where trees.Contains((q.row + b, q.col - a)) && trees.Contains((p.row + b, p.col - a))
            select 1
        ).Count();
    }
}
