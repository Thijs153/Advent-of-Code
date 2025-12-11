namespace AOC._2025;

public class Day11
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day11.txt");

    [Fact]
    public void Part1() => PathCount(Parse(_input), "you", "out", []).Should().Be(500);

    [Fact]
    public void Part2()
    {
        var devices = Parse(_input);

        var res = (
            PathCount(devices, "svr", "fft", []) *
            PathCount(devices, "fft", "dac", []) *
            PathCount(devices, "dac", "out", []) +

            PathCount(devices, "svr", "dac", []) *
            PathCount(devices, "dac", "fft", []) *
            PathCount(devices, "fft", "out", [])
        );
            
        res.Should().Be(287039700129600L);
    }
    
    private static long PathCount(
        Dictionary<string, string[]> devices, 
        string start, 
        string end,
        Dictionary<string, long> cache
    )
    {
        if (!cache.ContainsKey(start))
        {
            if (start == end)
            {
                cache[start] = 1;
            }
            else
            {
                var res = (devices.GetValueOrDefault(start) ?? [])
                    .Sum(next => PathCount(devices, next, end, cache));
                
                cache[start] = res;
            }
        }    
        
        return cache[start];
    }

    private static Dictionary<string, string[]> Parse(string[] input) => (
        from line in input
        let parts = line.Split(" ")
        let name = parts[0].TrimEnd(":").ToString()
        let outputs = parts[1..].ToArray()
        select new KeyValuePair<string, string[]>(name, outputs)
    ).ToDictionary();
}