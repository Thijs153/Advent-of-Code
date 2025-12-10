namespace AOC._2025;

public class Day09
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day09.txt");

    [Fact]
    public void Part1() => Solve1(_input).Should().Be(4737096935);

    [Fact]
    public void Part2() => Solve2(_input).Should().Be(1644094530);

    private static long Solve1(string[] input)
    {
        var corners = Parse(input);
        return (
            from r in RectanglesOrderedByArea(corners)
            select r.Area
        ).First();
    }

    private static long Solve2(string[] input)
    {
        var corners = Parse(input);
        var segments = Boundary(corners).ToArray();
        return (
            from r in RectanglesOrderedByArea(corners)
            where segments.All(s => !AabbCollision(r, s))
            select r.Area
        ).First();
    }
    
    private static IEnumerable<Rectangle> RectanglesOrderedByArea(Corner[] corners) => (
        from c1 in corners
        from c2 in corners
        let r = Rectangle.FromCorners(c1, c2)
        orderby r.Area descending
        select r
    );

    private static IEnumerable<Rectangle> Boundary(Corner[] corners) => (
        from pair in corners.Zip(corners.Prepend(corners.Last()))
        select Rectangle.FromCorners(pair.First, pair.Second)
    );

    private static bool AabbCollision(Rectangle a, Rectangle b)
    {
        var aIsToTheLeft = a.right <= b.left;
        var aIsToTheRight = a.left >= b.right;
        var aIsAbove = a.bottom <= b.top;
        var aIsBelow = a.top >= b.bottom;
        return !(aIsToTheLeft || aIsToTheRight || aIsAbove || aIsBelow);
    }
    
    private static Corner[] Parse(string[] input) => (
        from line in input
        let parts = line.Split(',').Select(int.Parse).ToArray()
        select new Corner(parts[0], parts[1])
    ).ToArray();

    private record Corner(int X, int Y);

    private record Rectangle(long top, long left, long bottom, long right)
    {
        public long Area => (bottom - top + 1) * (right - left + 1);
        
        public static Rectangle FromCorners(Corner a, Corner b) => new(
            top: Math.Min(a.Y, b.Y),
            left: Math.Min(a.X, b.X),
            bottom: Math.Max(a.Y, b.Y),
            right: Math.Max(a.X, b.X)
        );
    }
}