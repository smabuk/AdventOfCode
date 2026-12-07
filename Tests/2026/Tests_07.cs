namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_07_Lava_Flows
{
	const int DAY = 07;

	[Theory]
	[InlineData("""
		A is at 10606,13707
		B is +17,-161 from A
		C is -91,+60 from D
		E is at 10379,13888
		G is +0,-0 from H
		SHOVEL is between F and C
		F is at 9960,13817
		D is between E and B
		""", "10185,13797")]
	public void Part1(string input, string expected)
	{
		string actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}

}
