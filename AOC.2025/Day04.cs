using System.Numerics;

namespace AOC._2025;

public class Day04
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day04.txt");

    [Fact]
    public void Part1() => RemovePapers(Parse(_input)).Should().Be(1389);
    
    [Fact]
    public void Part2() => RemoveAllPapers(Parse(_input)).Should().Be(9000);

    private static int RemoveAllPapers(HashSet<Complex> rolls)
    {
        var initialCount = rolls.Count;
        while (RemovePapers(rolls) != 0) ;
        return initialCount - rolls.Count;
    }
    
    private static int RemovePapers(HashSet<Complex> rolls)
    {
        var accessible = rolls.Where(r => Accessible(rolls, r)).ToArray();
        return rolls.RemoveWhere(accessible.Contains);
    }

    private static bool Accessible(HashSet<Complex> rolls, Complex location) =>
    (
        from dx in new[] { -1, 0, 1 }
        from dy in new[] { -1, 0, 1 }
        let neighbour = location + new Complex(dx, dy)
        where location != neighbour && rolls.Contains(neighbour)
        select neighbour
    ).Count() < 4;
    
    private static HashSet<Complex> Parse(string[] input) => (
        from y in Enumerable.Range(0, input.Length)
        from x in Enumerable.Range(0, input[0].Length)
        where input[y][x] is '@'
        select new Complex(x, y)
    ).ToHashSet();
}