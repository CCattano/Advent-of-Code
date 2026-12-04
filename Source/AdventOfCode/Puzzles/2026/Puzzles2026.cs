using AdventOfCode.Infrastructure;
using AdventOfCode.Puzzles._2026.Puzzle01.Part01;
using AdventOfCode.Puzzles._2026.Puzzle01.Part02;
using AdventOfCode.Puzzles._2026.Puzzle02.Part01;
using AdventOfCode.Puzzles._2026.Puzzle02.Part02;
using AdventOfCode.Puzzles._2026.Puzzle03.Part01;
using AdventOfCode.Puzzles._2026.Puzzle03.Part02;

namespace AdventOfCode.Puzzles._2026;

public class Puzzles2026 : BasePuzzleYear
{
    /// <inheritdoc />
    protected override int Year => 2026;
    
    /// <inheritdoc />
    public override BasePuzzle GetPuzzle(int day, int part) => (day, part) switch
    {
        (1, 1) => new Puzzle0101(Year), (1, 2) => new Puzzle0102(Year),
        (2, 1) => new Puzzle0201(Year), (2, 2) => new Puzzle0202(Year),
        (3, 1) => new Puzzle0301(Year), (3, 2) => new Puzzle0302(Year),
        _ => throw new InvalidDataException("Invalid Day/Part combination.")
    };
}