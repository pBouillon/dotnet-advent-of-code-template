using Xunit;

namespace AdventOfCode.Commons;

public abstract partial class TestEngine<TSolver, TInput, TResult>
    where TSolver : Solver<TInput, TResult>, new()
{
    [Fact(DisplayName = "Part Two - Parsing")]
    public void PartTwoParsingTest() => VerifyParsing(PartTwo);

    [Fact(DisplayName = "Part Two - Example")]
    public void PartTwoExampleTest() => VerifyExample(PartTwo, _solver.PartTwo);

    [Fact(DisplayName = "Part Two - Solution")]
    public void PartTwoSolutionTest() => VerifySolution(PartTwo, _solver.PartTwo);
}
