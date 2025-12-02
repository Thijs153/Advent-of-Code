namespace AOC._2025;

public class Day01
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day01.txt");

    [Fact]
    public void Part1() => Dial(Parse1(_input)).Count(p => p == 0).Should().Be(1141);
    
    [Fact]
    public void Part2() => Dial(Parse2(_input)).Count(p => p == 0).Should().Be(6634);

    private static IEnumerable<int> Dial(IEnumerable<int> rotations)
    {
        var position = 50;
        foreach (var rotation in rotations)
        {
            position = ((position + rotation) % 100 + 100) % 100;
            yield return position;
        }
    }
    
    private static IEnumerable<int> Parse1(string[] input) =>
        from line in input
        let d = line[0] == 'R' ? 1 : -1
        let a = int.Parse(line[1..])
        select a * d;
    
    // Parse per individual click.
    private static IEnumerable<int> Parse2(string[] input) =>
        from line in input
        let d = line[0] == 'R' ? 1 : -1
        let a = int.Parse(line[1..])
        from i in Enumerable.Range(0, a)
        select d;
}