namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_08_Word_Pass
{
	const int DAY = 08;

	[Theory]
	[InlineData("""
		Seed: abcde
		Password start: 60
		Password length: 8
		""", "dceacbed")]
	public void Part1(string input, string expected)
	{
		string actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}

	[Theory]
	[InlineData("""
		Seed: abcde
		Password start: 60
		Password length: 8
		""", "dceacbed")]
	public void Part2(string input, string expected)
	{
		string actual = SolveProblem(YEAR, DAY, PART2, input);
		actual.ShouldBe(expected);
	}
}
