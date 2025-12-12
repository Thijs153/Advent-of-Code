using System.Text.RegularExpressions;

namespace AOC._2025;

public class Day12
{
    private readonly string _input = File.ReadAllText("Inputs/Day12.txt").ReplaceLineEndings("\n");

    [Fact]
    public void Part1() => Solve(_input).Should().Be(410);
    
    private static int Solve(string input)
    {
        var blocks = input.Split("\n\n");

        var areas = (
            from block in blocks[..^1]
            let area = block.Count(ch => ch == '#')
            select area
        ).ToArray();

        var todos = (
            from line in blocks.Last().Split("\n")
            let nums = Regex.Matches(line, @"\d+").Select(m => int.Parse(m.Value)).ToArray()
            select new Todo(nums[0], nums[1], nums[2..])
        ).ToArray();

        var result = 0;
        foreach (var todo in todos)
        {
            var areaNeeded = Enumerable.Zip(todo.Counts, areas).Sum(p => p.First * p.Second);
            if (areaNeeded <= todo.Width * todo.Height)
            {
                result++;
            }
        }

        return result;
    }

    private record Todo(int Width, int Height, int[] Counts);
}