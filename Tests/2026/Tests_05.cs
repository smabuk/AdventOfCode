namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_05_Rhythmic_Factory
{
	const int DAY = 05;

	[Theory]
	[InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
	public void Part1(string input, int expected)
	{
		int actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}

	[Theory]
	[InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
	public void Part2(string input, int expected)
	{
		int actual = SolveProblem(YEAR, DAY, PART2, input);
		actual.ShouldBe(expected);
	}
}
