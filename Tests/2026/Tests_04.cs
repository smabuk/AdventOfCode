namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_04_Perilous_Pier
{
	const int DAY = 04;

	[Theory]
	[InlineData("rgbrgbrgbr", 3)]
	[InlineData("?rv", 2)]
	[InlineData("o??v???y", 5)]
	[InlineData("??bg?v??", 4)]
	[InlineData("??b?????", 1)]
	[InlineData("???", 1)]
	[InlineData("""
		rgbrgbrgbr
		?rv
		o??v???y
		??bg?v??
		??b?????
		???
		""", 16)]
	public void Part1(string input, int expected)
	{
		int actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}
}
