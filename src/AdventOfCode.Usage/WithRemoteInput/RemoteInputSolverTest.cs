namespace AdventOfCode.Usage.WithRemoteInput;

/// <summary>
/// Example of how to test a <see cref="Solver"/> whose input is downloaded from the website
///
/// Its solutions are set, so all its tests are skipped and the template never downloads an input
/// </summary>
public sealed class RemoteInputSolverTest
    : TestEngine<RemoteInputSolver, int[], int>
{
    public override Puzzle PartOne => new()
    {
        Example = new()
        {
            Input = [199, 200, 208, 210, 200, 207, 240, 269, 260, 263],
            Result = 7,
        },

        // Once your cookie is set (see the README), replace this with default to download your own input
        // and see the answer your solver finds
        Solution = 1696,
    };

    public override Puzzle PartTwo => new()
    {
        Example = new()
        {
            Input = [199, 200, 208, 210, 200, 207, 240, 269, 260, 263],
            Result = 5,
        },

        // Same as for Part One
        Solution = 1737,
    };
}
