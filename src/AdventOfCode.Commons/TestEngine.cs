using Shouldly;

using Xunit;

namespace AdventOfCode.Commons;

/// <summary>
/// Test engine for the implemented <typeparamref name="TSolver"/>
/// </summary>
public abstract partial class TestEngine<TSolver, TInput, TResult>
  where TSolver : Solver<TInput, TResult>, new()
{
    /// <summary>
    /// The name of the solver, used to prefix skip messages. Static fields of a generic
    /// class exist once per closed type, so each test class gets its own solver name.
    /// </summary>
    private static readonly string SolverName = typeof(TSolver).Name;

    /// <summary>
    /// The solver to use to solve the puzzle
    /// </summary>
    private readonly TSolver _solver = new();

    /// <summary>
    /// The example, expected parsing and actual solution of the first part of the puzzle.
    /// </summary>
    public abstract Puzzle PartOne { get; }

    /// <summary>
    /// The example, expected parsing and actual solution of the second part of the puzzle.
    /// </summary>
    public abstract Puzzle PartTwo { get; }

    /// <summary>
    /// Prefixes a message with the name of the solver under test.
    /// </summary>
    private static string Prefixed(string message) => $"{SolverName} - {message}";

    /// <summary>
    /// Skips the running test when the condition is met, with the message prefixed by the solver name.
    /// </summary>
    private static void SkipWhen(bool condition, string message) =>
        Assert.SkipWhen(condition, Prefixed(message));

    /// <summary>
    /// Tells whether the puzzle has an actual solution. <c>default(TResult)</c> is the
    /// "not solved yet" placeholder used while developing the solver with TDD.
    /// </summary>
    private static bool IsSolved(Puzzle puzzle) =>
        !EqualityComparer<TResult>.Default.Equals(puzzle.Solution, default!);

    /// <summary>
    /// Skips the running test once the puzzle is solved or when <c>ShouldSkipTests</c> is set.
    /// While the solution is <c>default(TResult)</c> every test runs, so the failing solution test reveals the answer.
    /// </summary>
    private static void SkipIfSolvedOrDisabled(Puzzle puzzle)
    {
        SkipWhen(IsSolved(puzzle), "Solution already found, test skipped");
        SkipWhen(puzzle.ShouldSkipTests, "Puzzle.ShouldSkipTests has been set to true, test skipped");
    }

    /// <summary>
    /// Checks that the raw example input is parsed into the expected input.
    /// The test is skipped when no raw input was provided.
    /// </summary>
    private void VerifyParsing(Puzzle puzzle)
    {
        SkipIfSolvedOrDisabled(puzzle);
        SkipWhen(puzzle.Example.RawInput.Length == 0, "No raw example input provided, test skipped");

        var result = _solver.ParseInput(puzzle.Example.RawInput);

        result.ShouldBeEquivalentTo(puzzle.Example.Input, Prefixed("Parsed example input is not the expected one"));
    }

    /// <summary>
    /// Checks that solving the example input gives the expected example result.
    /// </summary>
    private static void VerifyExample(Puzzle puzzle, Func<TInput, TResult> solve)
    {
        SkipIfSolvedOrDisabled(puzzle);

        var result = solve(puzzle.Example.Input);

        result.ShouldBe(puzzle.Example.Result, Prefixed("Example result is not the expected one"));
    }

    /// <summary>
    /// Checks that solving the actual puzzle input gives the known solution. While the solution is
    /// still <c>default(TResult)</c>, this test fails on purpose and shows the answer to use.
    /// </summary>
    private void VerifySolution(Puzzle puzzle, Func<TInput, TResult> solve)
    {
        SkipIfSolvedOrDisabled(puzzle);

        var input = GetPuzzleInputOrSkip();

        var result = solve(input);

        Assert.Fail(
            Prefixed(
                $"Your solution is {result}."
                + "If this is the correct answer, set it with WithTheActualSolutionBeing({result})"));
    }

    /// <summary>
    /// Returns the puzzle input, skipping the running test if it is unavailable.
    /// The trailing <c>throw;</c> is required because the compiler doesn't treat <c>Assert.Skip</c> as non-returning.
    /// </summary>
    private TInput GetPuzzleInputOrSkip()
    {
        try
        {
            return _solver.PuzzleInput.Value;
        }
        catch (PuzzleInputUnavailableException exception)
        {
            Assert.Skip(Prefixed(exception.Message));
            throw;
        }
    }
}
