using AdventOfCode.Infrastructure;

namespace AdventOfCode.Puzzles._2026.Puzzle02.Part02;

internal enum WayPoint { R = 1, O, Y, G, B, V }

public class Puzzle0202(int year) : BasePuzzle(year)
{
    /// <inheritdoc />
    protected override int Day => 2;

    /// <inheritdoc />
    protected override int Part => 2;

    /// <inheritdoc />
    public override void Solve()
    {
        string initialPath = base.GetPuzzleInput().First().ToUpper();
        string optimizedPath = _OptimizePath(initialPath);
        int optimizedDistance = _CalcTotalDistance(optimizedPath);
        Console.WriteLine(base.GetFormattedSolutionString(optimizedDistance));
    }

    private static string _OptimizePath(string steps)
    {
        const string wayPointSeq = "ROYGBV";
        Dictionary<WayPoint, int> availQtyByWayPoint = steps
            .ToCharArray()
            .GroupBy(step => step)
            .ToDictionary(
                grp => Enum.Parse<WayPoint>(grp.Key.ToString()),
                grp => grp.Count()
            );

        Dictionary<WayPoint, string> sortedTargetsByWayPoint = wayPointSeq
            .ToCharArray()
            .Index()
            .ToDictionary(
                entry => Enum.Parse<WayPoint>(entry.Item.ToString()),
                entry =>
                {
                    int boundary = entry.Index + 1;
                    string highValueTargets = string.Join("", wayPointSeq[..boundary].Reverse());
                    string lowValueTargets = string.Join("", wayPointSeq[boundary..].Reverse());
                    return highValueTargets + lowValueTargets;                    
                }
            );
        
        WayPoint currLoc = WayPoint.R;
        string optimizedPath = string.Empty;
        for (int i = 0; i < steps.Length; i++)
        {
            string availTarget = sortedTargetsByWayPoint[currLoc]
                .ToCharArray()
                .First(target => availQtyByWayPoint.ContainsKey(Enum.Parse<WayPoint>(target.ToString())))
                .ToString();
            WayPoint mostValuableWayPoint = Enum.Parse<WayPoint>(availTarget);
            
            int newWayPointAvailQty = availQtyByWayPoint[mostValuableWayPoint] - 1;
            if (newWayPointAvailQty > 0)
                availQtyByWayPoint[mostValuableWayPoint] = newWayPointAvailQty;
            else 
                availQtyByWayPoint.Remove(mostValuableWayPoint);
            
            optimizedPath += availTarget;
            currLoc = mostValuableWayPoint;
        }
        return optimizedPath;
    }

    private static int _CalcTotalDistance(string steps)
    {
        WayPoint currLoc = WayPoint.R;
        int totalDistance = steps
            .ToCharArray()
            .Select(dest =>
            {
                WayPoint nextLoc = Enum.Parse<WayPoint>(dest.ToString());
                int distance = nextLoc == currLoc || nextLoc < currLoc 
                    ? 6 - (int)currLoc + (int)nextLoc // Wrapping to start of seq
                    : nextLoc - currLoc; // Linear transition within curr seq
                currLoc = nextLoc;
                return distance;
            })
            .Sum();
        return totalDistance;
    }
}
