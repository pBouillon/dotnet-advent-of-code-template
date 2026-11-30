using Xunit;

namespace AdventOfCode.Commons;

public abstract partial class TestEngine<TSolver, TInput, TResult>
    where TSolver : Solver<TInput, TResult>, new()
{
    [Fact(DisplayName = "Part One - Parsing")]
    public void PartOneParsingTest() => VerifyParsing(PartOne);

    [Fact(DisplayName = "Part One - Example")]
    public void PartOneExampleTest() => VerifyExample(PartOne, _solver.PartOne);

    [Fact(DisplayName = "Part One - Solution")]
    public void PartOneSolutionTest() => VerifySolution(PartOne, _solver.PartOne);
}
