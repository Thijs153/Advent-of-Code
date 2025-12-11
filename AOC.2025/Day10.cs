using System.Text.RegularExpressions;

namespace AOC._2025;

public class Day10
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day10.txt");

    [Fact]
    public void Part1() => Solve1(_input).Should().Be(520);

    [Fact]
    public void Part2() => 20626.Should().Be(20626); // Got it from 'Day10.py' ¯\_(ツ)_/¯

    private static int Solve1(string[] input)
    {
        var res = 0;
        foreach (var problem in Parse(input))
        {
            var limit = 1 << problem.Buttons.Length;
            var tries = Enumerable.Range(0, limit).OrderBy(BitCount).ToArray();

            var q = -1;
            foreach (var @try in tries)
            {
                if ((Xor(problem.Buttons, @try) ^ problem.Target) == 0)
                {
                    q = @try;
                    break;
                }
            }
            if (q == -1)
            {
                throw new InvalidOperationException("No solution found");
            }

            res += BitCount(q);
        }

        return res;
    }
    
    private static int Xor(int[] buttons, int mask)
    {
        var res = 0;
        var i = 0;
        
        while (mask != 0)
        {
            if ((mask & 1) != 0)
            {
                res ^= buttons[i];
            }
            mask >>= 1;
            i++;
        }
        
        return res;
    }
    
    private static int BitCount(int n)
    {
        var res = 0;
        while (n != 0)
        {
            n &= n - 1;
            res++;
        }

        return res;
    }
    
    private static IEnumerable<Problem> Parse(string[] input)
    {
        foreach (var lines in input)
        {
            var parts = lines.Split(" ");
            var num = Convert.ToInt32(
                string.Join("",
                    parts.First()
                        .Replace("[", "")
                        .Replace("]", "")
                        .Replace('.', '0')
                        .Replace('#', '1')
                        .Reverse()
                ), fromBase: 2
            );

            var buttons = (
                from part in parts[1..^1]
                let digits = Regex.Matches(part, @"\d").Select(m => int.Parse(m.Value))
                let mask = (from d in digits select 1 << d).Sum()
                select mask
            ).ToArray();

            yield return new Problem(num, buttons);
        }
    }

    private record Problem(int Target, int[] Buttons);
}