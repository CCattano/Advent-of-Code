using AdventOfCode.Infrastructure;

namespace AdventOfCode.Puzzles._2026.Puzzle03.Part01;

public class Puzzle0301(int year) : BasePuzzle(year)
{
    /// <inheritdoc />
    protected override int Day => 3;
    
    /// <inheritdoc />
    protected override int Part => 1;

    private static readonly Dictionary<int, HashSet<int>> AllXPosSetForYPos = new();
    private static readonly Dictionary<int, LinkedList<int>> AllLinkedXPosForYPos = new();
    private static Dictionary<int, LinkedList<int>> _allLinkedYPosForXPos = new();
    
    /// <inheritdoc />
    public override void Solve()
    {
        List<string> map = base.GetPuzzleInput();
        _BuildLookups(map);
        int perfectSquareCount = _CountSquares(map);
        Console.WriteLine(base.GetFormattedSolutionString(perfectSquareCount));
    }

    private static void _BuildLookups(List<string> treeMap)
    {
        // Initialize with empty HashSets to be filled out per-row
        _allLinkedYPosForXPos = new int[treeMap.Count].Index().ToDictionary(
            entry => entry.Index,
            _ => new LinkedList<int>()
        );
        treeMap.Index().ToList().ForEach(entry =>
        {
            int rowPos = entry.Index;
            string row = entry.Item;
            // Get all trees on the current row.
            List<int> allTreePosForRow = row
                .ToCharArray()
                .Index()
                .Where(rowEntry => rowEntry.Item == '#')
                .Select(rowEntry => rowEntry.Index)
                .ToList();
            AllLinkedXPosForYPos[entry.Index] = new(allTreePosForRow);
            AllXPosSetForYPos[entry.Index] = new(allTreePosForRow);
            // For each known tree on this row update other lookup to say this col has a tree at this row
            allTreePosForRow.ForEach(colPos => _allLinkedYPosForXPos[colPos].AddLast(rowPos));
        });
    }

    private static int _CountSquares(List<string> treeMap)
    {
        HashSet<string> foundSquares = new();
        
        treeMap.Index().ToList().ForEach(fixedYAxis =>
        {
            // The Tree on the fixed Y-Axis represents our x-coordinate.
            LinkedListNode<int> fixedYTree = AllLinkedXPosForYPos[fixedYAxis.Index].First;
            HashSet<int> treeSetForFixedYAxis = AllXPosSetForYPos.GetValueOrDefault(fixedYAxis.Index);
            while (fixedYTree is not null)
            {
                // The Tree on the moving Y-Axis represents our y-coordinate.
                LinkedListNode<int> currYTree = _allLinkedYPosForXPos[fixedYTree.Value].First!;
                while (currYTree is not null)
                {
                    int nodeDist = Math.Abs(fixedYAxis.Index - currYTree.Value);
                    if (nodeDist < 1)
                    {
                        currYTree = currYTree.Next;
                        continue;
                    }
                    
                    HashSet<int> treeSetForCurrYAxis = AllXPosSetForYPos[currYTree.Value];

                    new List<int>([
                        fixedYTree.Value - nodeDist,
                        fixedYTree.Value + nodeDist
                    ]).ForEach(relXTree =>
                    {
                        bool relXTreeOnFixedYAxisExists = treeSetForFixedYAxis.Contains(relXTree);
                        bool relXTreeOnCurrYAxisExists = treeSetForCurrYAxis.Contains(relXTree);
                        if (!relXTreeOnFixedYAxisExists || !relXTreeOnCurrYAxisExists)
                            return;

                        string sortedCoords =
                            _GetSortedSquareCoords(fixedYTree.Value, relXTree, fixedYAxis.Index, currYTree.Value);
                        foundSquares.Add(sortedCoords);
                    });

                    currYTree = currYTree.Next;
                }
                
                fixedYTree = fixedYTree.Next;
            }
        });
        
        return foundSquares.Count;
    }

    private static string _GetSortedSquareCoords(int fixedX, int relX, int fixedY, int relY)
    {
        IEnumerable<string> orderedCoords = new List<(int x, int y)>
            {
                (fixedX, fixedY),
                (relX, fixedY),
                (fixedX, relY),
                (relX, relY)
            }
            .OrderBy(coord => coord.x)
            .ThenBy(coord => coord.y)
            .Select(coord => $"({coord.x},{coord.y})");
        string sortedCoords = string.Join(' ', orderedCoords);
        return sortedCoords;
    }
}