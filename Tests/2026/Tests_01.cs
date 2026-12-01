namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_01_Dusty_Shed
{
	const int DAY = 01;

	private const string TEST_DATA = """
		57
		57
		55
		57
		76
		78
		57
		45
		43
		78
		43
		76
		43
		78
		57
		45
		57
		76
		43
		43
		76
		""";

	[Theory]
	[InlineData(TEST_DATA, 186276)]
	public void Part1(string input, int expected)
	{
		int actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}
}
