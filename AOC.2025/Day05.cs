namespace AOC._2025;

public class Day05
{
    private readonly string _input = File.ReadAllText("Inputs/Day05.txt").ReplaceLineEndings("\n");

    [Fact]
    public void Part1() => Solve1(_input).Should().Be(773);

    [Fact]
    public void Part2() => Solve2(_input).Should().Be(332067203034711L);
    
    private static int Solve1(string input)
    {
        var (ranges, ingredients) = Parse(input);
        return ingredients.Count(i => ranges.Any(f => f.Contains(i)));
    }

    private static long Solve2(string input)
    {
        var ranges = Parse(input).Ranges.OrderBy(r => r.start).ToArray();
        for (var i = 0; i < ranges.Length - 1; i++)
        {
            if (ranges[i + 1].start <= ranges[i].end)
            {
                var end = Math.Max(ranges[i].end, ranges[i + 1].end);
                ranges[i] = new Range(ranges[i].start, ranges[i + 1].start - 1);
                ranges[i + 1] = new Range(ranges[i + 1].start, end);
            }
        }
        
        return ranges.Sum(range => range.end - range.start + 1);
    }

    private static (List<Range> Ranges, long[] Ingredients) Parse(string input)
    {
        var split = input.Split("\n\n");

        var fresh = (
            from line in split[0].Split('\n')
            let range = line.Split('-')
            let start = long.Parse(range[0])
            let end = long.Parse(range[1])
            select new Range(start, end)
        ).ToList();
        
        var ingredients = (
            from line in split[1].Split("\n")
            select long.Parse(line)
        ).ToArray();
        
        return (fresh, ingredients);
    }

    private record Range(long start, long end)
    {
        public bool Contains(long value) => start <= value && value <= end;
    }
}