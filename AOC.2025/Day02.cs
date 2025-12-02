namespace AOC._2025;

public class Day02
{
    private readonly string _input = File.ReadAllText("Inputs/Day02.txt");

    [Fact]
    public void Part1() => Solve(_input, _ => 2).Should().Be(23701357374L);

    [Fact]
    public void Part2() => Solve(_input, st => st.Length).Should().Be(34284458938L);
    
    private static long Solve(string input, Func<string, int> maxRepetition) => (
        from id in Parse(input)
        let st = id.ToString()
        where Enumerable.Range(2, maxRepetition(st) - 1).Any(k => Periodic(st, k))
        select id
    ).Sum();

    // Divides the string into x parts and checks if all parts are equal.
    private static bool Periodic(string st, int repetitionCount)
    {
        if (st.Length % repetitionCount != 0) return false;
        
        var period = st.Length / repetitionCount;
        for (var i = period; i < st.Length; i += period)
        {
            if (st[..period] != st[i..(i + period)])
            {
                return false;
            }
        }

        return true;
    }
    
    private static IEnumerable<long> Parse(string input)
    {
        foreach (var range in input.Split(','))
        {
            var parts = range.Split('-').Select(long.Parse).ToArray();
            for (var i = parts[0]; i <= parts[1]; i++)
            {
                yield return i;
            }
        }
    }
}