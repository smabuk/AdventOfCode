namespace AdventOfCode.Tests.Year2026;

public partial class Tests_02_Fulminating_Farmland
{
	const int DAY = 02;

	[Theory]
	[InlineData("obbvb", 16)]
	[InlineData("roygbv", 11)]
	[InlineData("vbgyor", 30)]
	[InlineData("vvvvvv", 35)]
	public void Part1(string input, int expected)
	{
		int actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}
}
