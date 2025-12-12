namespace AOC._2020;

public class Day21
{
    private readonly string[] _input = File.ReadAllLines("Inputs/Day21.txt");

    [Fact]
    public void Part1()
    {
        var problem = Parse(_input);
        var suspiciousIngredients = GetIngredientsByAllergen(problem).SelectMany(kvp => kvp.Value).ToHashSet();

        problem.Mapping
            .Select(entry => entry.Ingredients.Count(ingredient => !suspiciousIngredients.Contains(ingredient)))
            .Sum()
            .Should().Be(2461);
    }

    [Fact]
    public void Part2()
    {
        var problem = Parse(_input);
        var ingredientsByAllergen = GetIngredientsByAllergen(problem);
        
        // The problem is set up in a way that we can identify the allergen - ingredient pairs one by one.
        while (ingredientsByAllergen.Values.Any(ingredients => ingredients.Count > 1))
        {
            foreach (var allergen in problem.Allergens)
            {
                var candidates = ingredientsByAllergen[allergen];
                if (candidates.Count != 1) continue;
                
                foreach (var allergenT in problem.Allergens.Where(allergenT => allergen != allergenT))
                {
                    ingredientsByAllergen[allergenT].Remove(candidates.Single());
                }
            }
        }

        var result = string.Join(",", problem.Allergens.OrderBy(a => a).Select(a => ingredientsByAllergen[a].Single()));
        
        result.Should().Be("ltbj,nrfmm,pvhcsn,jxbnb,chpdjkf,jtqt,zzkq,jqnhd");
    }
    
    private static Dictionary<string, HashSet<string>> GetIngredientsByAllergen(Problem problem) =>
        problem.Allergens.ToDictionary(
            allergen => allergen,
            allergen => problem.Mapping
                .Where(entry => entry.Allergens.Contains(allergen))
                .Aggregate(
                    problem.Ingredients as IEnumerable<string>,
                    (res, entry) => res.Intersect(entry.Ingredients)
                )
                .ToHashSet()
        );

    private static Problem Parse(string[] input)
    {
        var mapping = (
            from line in input
            let parts = line.Trim(')').Split(" (contains ")
            let ingredients = parts[0].Split(" ").ToHashSet()
            let allergens = parts[1].Split(", ").ToHashSet()
            select (ingredients, allergens)
        ).ToArray();

        return new Problem(
            mapping.SelectMany(entry => entry.ingredients).ToHashSet(),
            mapping.SelectMany(entry => entry.allergens).ToHashSet(),
            mapping
        );
    }

    private record Problem(
        HashSet<string> Ingredients,
        HashSet<string> Allergens,
        (HashSet<string> Ingredients, HashSet<string> Allergens)[] Mapping
    );
}