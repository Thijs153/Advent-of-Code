namespace AOC._2025;

public class Day03
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day03.txt");
    
    [Fact]
    public void Part1() => MaxJoltSum(_input, 2).Should().Be(17179);

    [Fact]
    public void Part2() => MaxJoltSum(_input, 12).Should().Be(170025781683941L);

    private static long MaxJoltSum(string[] banks, int batteryCount) =>
        banks.Select(bank => MaxJolt(bank, batteryCount)).Sum();
    
    private static long MaxJolt(string bank, int batteryCount)
    {
        var res = 0L;
        for (; batteryCount > 0; batteryCount--)
        {
            var jolt = bank[..^(batteryCount - 1)].Max();
            bank = bank[(bank.IndexOf(jolt) + 1)..];
            res = 10 * res + (jolt - '0');
        }
        
        return res;
    }
}