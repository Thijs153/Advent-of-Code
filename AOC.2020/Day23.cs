namespace AOC._2020;

public class Day23
{
    private readonly string _input = File.ReadAllText("Inputs/Day23.txt");

    [Fact]
    public void Part1() => string.Join("", Solve(_input, 9, 100).Take(8)).Should().Be("28946753");
    
    [Fact]
    public void Part2()
    {
        var labels = Solve(_input, 1_000_000, 10_000_000).Take(20).ToArray();
        (labels[0] * labels[1]).Should().Be(519044017360L);
    }
    
    private static IEnumerable<long> Solve(string input, int maxLabel, int rotate)
    {
        var digits = input.Select(d => int.Parse(d.ToString())).ToArray();
        
        // A compact linked list representation. The cup's label can be uses as the index into the array.
        var next = Enumerable.Range(1, maxLabel + 1).ToArray();
        next[0] = -1; // unused

        for (var i = 0; i < digits.Length; i++)
        {
            next[digits[i]] = digits[(i + 1) % digits.Length];
        }

        if (maxLabel > input.Length)
        {
            next[maxLabel] = next[digits.Last()];
            next[digits.Last()] = input.Length + 1;
        }

        var current = digits.First();

        for (var i = 0; i < rotate; i++)
        {
            var removed1 = next[current];
            var removed2 = next[removed1];
            var removed3 = next[removed2];
            next[current] = next[removed3];

            var destination = current;
            do destination = destination == 1 ? maxLabel : destination - 1;
            while (destination == removed1 || destination == removed2 || destination == removed3);

            next[removed3] = next[destination];
            next[destination] = removed1;
            current = next[current];
        }
        
        // return the labels starting from the first cup
        var cup = next[1];
        while (cup != int.MaxValue) // To suppress the warning
        {
            yield return cup;
            cup = next[cup];
        }
    }
}