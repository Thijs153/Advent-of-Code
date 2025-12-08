namespace AOC._2025;

public class Day07
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day07.txt");

    [Fact]
    public void Part1() => RunManifold(_input).Splits.Should().Be(1638);

    [Fact]
    public void Part2() => RunManifold(_input).Timelines.Should().Be(7759107121385L);
    
    private static (int Splits, long Timelines) RunManifold(string[] input)
    {
        var lines = input.Select(line => line.ToCharArray()).ToArray();
        var cRow = lines.Length;
        var cCol = lines[0].Length;

        var splits = 0;
        var timelines = new long[cCol];

        for (var iRow = 0; iRow < cRow; iRow++)
        {
            var nextTimelines = new long[cCol];
            for (var iCol = 0; iCol < cCol; iCol++)
            {
                switch (lines[iRow][iCol])
                {
                    case 'S':
                        nextTimelines[iCol] = 1;
                        break;
                    case '^':
                        // if there are any timelines arriving here, they split
                        splits += timelines[iCol] > 0 ? 1 : 0;
                        nextTimelines[iCol - 1] += timelines[iCol];
                        nextTimelines[iCol + 1] += timelines[iCol];
                        break;
                    default:
                        nextTimelines[iCol] += timelines[iCol];
                        break;
                }
            }
            timelines = nextTimelines;
        }
        
        return (splits, timelines.Sum());
    }
}