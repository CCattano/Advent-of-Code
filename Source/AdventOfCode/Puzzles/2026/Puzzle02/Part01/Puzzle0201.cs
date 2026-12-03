using AdventOfCode.Infrastructure;

namespace AdventOfCode.Puzzles._2026.Puzzle02.Part01;

internal enum WayPoint { R = 1, O, Y, G, B, V }

public class Puzzle0201(int year) : BasePuzzle(year)
{
    /// <inheritdoc />
    protected override int Day => 2;
    
    /// <inheritdoc />
    protected override int Part => 1;

    /// <inheritdoc />
    public override void Solve()
    {
        string puzzleInput = base.GetPuzzleInput().First().ToUpper();
        
        WayPoint lastLoc = WayPoint.R;
        int totalDistance = puzzleInput
            .ToCharArray()
            .Select(dest =>
            {
                WayPoint nextLoc = Enum.Parse<WayPoint>(dest.ToString());
                int distance = nextLoc == lastLoc || nextLoc < lastLoc 
                    ? 6 - (int)lastLoc + (int)nextLoc // Wrapping to start of seq
                    : nextLoc - lastLoc; // Linear transition within curr seq
                lastLoc = nextLoc;
                return distance;
            })
            .Sum();
        
        Console.WriteLine(base.GetFormattedSolutionString(totalDistance));
    }
}