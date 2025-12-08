namespace AOC._2025;

public class Day06
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day06.txt");

    [Fact]
    public void Part1() => (
        from rows in ParseBlocks(_input)
        select new Problem(
            rows.Last()[0],
            rows[..^1].Select(long.Parse)
        )
    ).Sum(p => p.Solve()).Should().Be(5346286649122);

    [Fact]
    public void Part2() => (
        from columns in ParseBlocks(_input).Select(Transpose)
        select new Problem(
            columns.First()[^1],
            columns.Select(col => long.Parse(col[..^1]))
        )
    ).Sum(p => p.Solve()).Should().Be(10389131401929L);

    private static IEnumerable<string[]> ParseBlocks(string[] input)
    {
        var blockStart = 0;
        for (var i = 0; i < input[0].Length; i++) 
        {
            if (GetColumn(input, i).Trim() == "") 
            {
                yield return GetBlock(input, blockStart, i);
                blockStart = i + 1;
            }
        }
        yield return GetBlock(input, blockStart, input[0].Length);
    }

    private static string[] GetBlock(string[] lines, int columnIndexFrom, int columnIndexTo) => (
        from line in lines
        select line[columnIndexFrom..columnIndexTo]
    ).ToArray();

    private static string GetColumn(string[] lines, int columnIndex) =>
        string.Join("", from line in lines select line[columnIndex]);

    private static string[] Transpose(string[] lines) => (
        from columnIndex in Enumerable.Range(0, lines[0].Length)
        select GetColumn(lines, columnIndex)
    ).ToArray();

    private record Problem(char op, IEnumerable<long> numbers)
    {
        public long Solve() => op switch
        {
            '+' => numbers.Sum(),
            '*' => numbers.Aggregate(1L, (a, b) => a * b),
            _ => throw new InvalidOperationException()
        };
    }
}