namespace AOC._2025;

public class Day08
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day08.txt");

    [Fact]
    public void Part1() => Solve1(_input).Should().Be(153328);

    [Fact]
    public void Part2() => Solve2(_input).Should().Be(6095621910);
    
    private static int Solve1(string[] input)
    {
        var points = ParsePoints(input);
        var setOf = points.ToDictionary(p => p, p => new HashSet<Point>([p]));

        foreach (var (a, b) in GetOrderedPairs(points).Take(1000))
        {
            if (setOf[a] != setOf[b])
            {
                Connect(a, b, setOf);
            }
        }

        return setOf.Values.Distinct()
            .OrderByDescending(set => set.Count)
            .Take(3)
            .Aggregate(1, (a, b) => a * b.Count);
    }

    private static decimal Solve2(string[] input)
    {
        var points = ParsePoints(input);
        var componentCount = points.Length;
        var setOf = points.ToDictionary(p => p, p => new HashSet<Point>([p]));
        var result = 0m;

        foreach (var (a, b) in GetOrderedPairs(points).TakeWhile(_ => componentCount > 1))
        {
            if (setOf[a] != setOf[b])
            {
                Connect(a, b, setOf);
                result = a.X * b.X;
                componentCount--;
            }
        }

        return result;
    }
    
    private static void Connect(Point a, Point b, Dictionary<Point, HashSet<Point>> setOf)
    {
        setOf[a].UnionWith(setOf[b]);
        foreach (var p in setOf[b])
        {
            setOf[p] = setOf[a];
        }
    }
    
    private static IEnumerable<(Point A, Point B)> GetOrderedPairs(Point[] points) => (
        from a in points
        from b in points
        where (a.X, a.Y, a.Z).CompareTo((b.X, b.Y, b.Z)) < 0
        orderby Distance(a, b)
        select (a, b)
    );
    
    private static decimal Distance(Point a, Point b) =>
        (a.X - b.X) * (a.X - b.X) +
        (a.Y - b.Y) * (a.Y - b.Y) +
        (a.Z - b.Z) * (a.Z - b.Z);
    
    private static Point[] ParsePoints(string[] input) => (
        from line in input
        let parts = line.Split(',').Select(int.Parse).ToArray()
        select new Point(parts[0], parts[1], parts[2])
    ).ToArray();
    
    private record Point(decimal X, decimal Y, decimal Z);
}