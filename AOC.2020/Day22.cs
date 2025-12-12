namespace AOC._2020;

public class Day22
{
    private readonly string _input = File.ReadAllText("Inputs/Day22.txt").ReplaceLineEndings("\n");

    [Fact]
    public void Part1() => Solve1(_input).Should().Be(35202);

    [Fact]
    public void Part2() => Solve2(_input).Should().Be(32317);
    
    private static int Solve1(string input)
    {
        var (deck1, deck2) = Parse(string.Join("\n\n", input));
        while (deck1.Count != 0 && deck2.Count != 0)
        {
            var (card1, card2) = (deck1.Dequeue(), deck2.Dequeue());
            if (card1 > card2)
            {
                deck1.Enqueue(card1);
                deck1.Enqueue(card2);
            }
            else
            {
                deck2.Enqueue(card2);
                deck2.Enqueue(card1);
            }
        }

        return Answer(deck1, deck2);
    }

    private static int Solve2(string input)
    {
        var (deck1, deck2) = Parse(string.Join("\n\n", input));
        Game(deck1, deck2);

        return Answer(deck1, deck2);
    }
    
    private static bool Game(Queue<int> deck1, Queue<int> deck2)
    {
        var seen = new HashSet<string>();

        while (deck1.Count != 0 && deck2.Count != 0)
        {
            var hash = string.Join(",", deck1) + ";" + string.Join(",", deck2);
            if (seen.Contains(hash))
            {
                return true; // player 1 wins;
            }
            seen.Add(hash);
                
            var (card1, card2) = (deck1.Dequeue(), deck2.Dequeue());

            bool player1Wins;
            if (deck1.Count >= card1 && deck2.Count >= card2)
            {
                player1Wins = Game(new Queue<int>(deck1.Take(card1)), new Queue<int>(deck2.Take(card2)));
            }
            else
            {
                player1Wins = card1 > card2;
            }

            if (player1Wins)
            {
                deck1.Enqueue(card1);
                deck1.Enqueue(card2);
            }
            else
            {
                deck2.Enqueue(card2);
                deck2.Enqueue(card1);
            }
        }

        return deck1.Count != 0;
    }
    
    private static int Answer(Queue<int> deck1, Queue<int> deck2) =>
        deck1.Concat(deck2).Reverse().Select((c, i) => c * (i + 1)).Sum();
    
    private static (Queue<int> Deck1, Queue<int> Deck2) Parse(string input)
    {
        var decks = input.Split("\n\n");
        return (
            new Queue<int>(decks[0].Split("\n").Skip(1).Select(int.Parse)),
            new Queue<int>(decks[1].Split("\n").Skip(1).Select(int.Parse))
        );
    }
}