using System.Numerics;

namespace AOC._2025;

public class Day04
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day04.txt");

    [Fact]
    public void Part1() => RemovePapers(Parse(_input)).Should().Be(1389);
    
    [Fact]
    public void Part2() => RemoveAllPapers(Parse(_input)).Should().Be(9000);

    private static int RemoveAllPapers(Dictionary<Complex, char> map)
    {
        var initialCount = map.Count(roll => roll.Value == '@');
        while (RemovePapers(map) != 0) ;
        return initialCount - map.Count(roll => roll.Value == '@');
    }
    
    private static int RemovePapers(Dictionary<Complex, char> map)
    {
        var accessible = map.Keys.Where(k => map[k] == '@' && Accessible(map, k)).ToArray();
        foreach (var roll in accessible)
        {
            map[roll] = '.';
        }
        
        return accessible.Length;
    }

    private static bool Accessible(Dictionary<Complex, char> map, Complex location) =>
    (
        from dx in new[] { -1, 0, 1 }
        from dy in new[] { -1, 0, 1 }
        let neighbour = location + new Complex(dx, dy)
        where location != neighbour && map.GetValueOrDefault(neighbour) == '@'
        select neighbour
    ).Count() < 4;
    
    private static Dictionary<Complex, char> Parse(string[] input) => (
        from y in Enumerable.Range(0, input.Length)
        from x in Enumerable.Range(0, input[0].Length)
        select new KeyValuePair<Complex, char>(Complex.ImaginaryOne * y + x, input[y][x])
    ).ToDictionary();
}