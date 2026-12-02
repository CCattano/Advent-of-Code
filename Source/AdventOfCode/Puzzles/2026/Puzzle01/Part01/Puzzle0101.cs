using AdventOfCode.Infrastructure;

namespace AdventOfCode.Puzzles._2026.Puzzle01.Part01;

public class Puzzle0101(int year) : BasePuzzle(year)
{
    /// <inheritdoc />
    protected override int Day => 1;
    
    /// <inheritdoc />
    protected override int Part => 1;

    /// <inheritdoc />
    public override void Solve()
    {
        int product = base.GetPuzzleInput()
            .Select(int.Parse)
            .GroupBy(id => id)
            .OrderByDescending(grp => grp.Count())
            .Take(..3)
            .Select(grp => grp.Key)
            .Aggregate(1, (acc, curr) => acc * curr, final => final);
        
        Console.WriteLine(base.GetFormattedSolutionString(product));
    }
}