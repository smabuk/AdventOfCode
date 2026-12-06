namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_06_Obscured_Airfield
{
	const int DAY = 06;

	[Theory]
	[InlineData("""
		7-8
		6-9,8
		1-4,6
		5-7,6,2
		9-2,4
		3-1
		8-3
		""", 6)]
	public void Part1(string input, int expected)
	{
		int actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}

	[Theory]
	[InlineData("""
		7-8
		6-9,8
		1-4,6
		5-7,6,2
		9-2,4
		3-1
		8-3
		""", "12,22")]
	public void Part2(string input, string expected)
	{
		string actual = SolveProblem(YEAR, DAY, PART2, input);
		actual.ShouldBe(expected);
	}
}
