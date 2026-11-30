namespace AdventOfCode.Usage.WithLocalInput;

/// <summary>
/// Example of how to test the <see cref="Solver{TInput, TResult}"/>
///
/// For each part of the puzzle, we can specify the example, the result it expects and the actual solution for our
/// puzzle input. While the solution is <c>default</c>, all the tests run and the solution test fails on purpose to
/// show the answer our solver found; once it is set, all the tests of the part are skipped
/// </summary>
public sealed class LocalInputSolverTest
    : TestEngine<LocalInputSolver, int[], int>
{
    public override Puzzle PartOne => PuzzleBuilder
        .FromInput(["1", "2", "3"])
        .ParsedAs([1, 2, 3])
        .ExpectsResult(3)
        .WithTheActualSolutionBeing(5);

    public override Puzzle PartTwo => PuzzleBuilder
        .FromParsedInput([1, 2, 3])
        .ExpectsResult(6)
        .WithTheActualSolutionBeing(default);
}
