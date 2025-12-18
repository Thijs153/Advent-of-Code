namespace AOC._2020;

public class Day24
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day24.txt");
    
    private static readonly Dictionary<string, (int X, int Y)> HexDirections = new()
    {
        {"o",  ( 0,  0)}, 
        {"ne", ( 1,  1)},
        {"nw", (-1,  1)},
        {"e",  ( 2,  0)},
        {"w",  (-2,  0)},
        {"se", ( 1, -1)},
        {"sw", (-1, -1)},
    };
    
    [Fact]
    public void Part1() => ParseBlackTiles(_input).Count.Should().Be(263);

    [Fact]
    public void Part2() => Enumerable.Range(0, 100)
        .Aggregate(ParseBlackTiles(_input), (blackTiles, _) => Flip(blackTiles)).Count
        .Should().Be(3649);
    
    private static HashSet<Tile> Flip(HashSet<Tile> blackTiles)
    {
        var tiles = (
            from black in blackTiles
            from tile in Neighbourhood(black)
            select tile
        ).ToHashSet();

        return (
            from tile in tiles
            let blacks = Neighbourhood(tile).Count(blackTiles.Contains)
            where blacks == 2 || blacks == 3 && blackTiles.Contains(tile)
            select tile
        ).ToHashSet();
    }

    private static IEnumerable<Tile> Neighbourhood(Tile tile) => (
        from dir in HexDirections.Values
        select new Tile(tile.X + dir.X, tile.Y + dir.Y)
    );
    
    private static HashSet<Tile> ParseBlackTiles(string[] input)
    {
        var tiles = new Dictionary<Tile, bool>();

        foreach (var line in input)
        {
            var tile = Walk(line);
            tiles[tile] = !tiles.GetValueOrDefault(tile);
        }

        return (
            from kvp in tiles
            where kvp.Value
            select kvp.Key
        ).ToHashSet();
    }

    private static Tile Walk(string line)
    {
        var (x, y) = (0, 0);
        while (line != string.Empty)
        {
            foreach (var kvp in HexDirections.Where(kvp => line.StartsWith(kvp.Key)))
            {
                line = line[kvp.Key.Length..];
                (x, y) = (x + kvp.Value.X, y + kvp.Value.Y);
            }
        }

        return new Tile(x, y);
    }

    private record Tile(int X, int Y);
}