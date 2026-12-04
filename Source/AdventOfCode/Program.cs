using AdventOfCode.Infrastructure;
using AdventOfCode.Puzzles._2023;
using AdventOfCode.Puzzles._2026;

const int year = 2026;
const int day = 3;
const int part = 1;

BasePuzzleYear puzzleYear = year switch
{
    2023 => new Puzzles2023(),
    2026 => new Puzzles2026(),
    _ => throw new InvalidDataException("Invalid Year specified")
};

BasePuzzle puzzle = puzzleYear.GetPuzzle(day, part);
puzzle.Solve();