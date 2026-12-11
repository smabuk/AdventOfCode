namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_11_Sprawling_Warehouse
{
	const int DAY = 11;

	[Theory]
	[InlineData("""
		acc = acc + 48 if acc < 460
		acc = 1538 - acc
		acc = 2109 - acc if acc > 1055
		acc = acc + 513
		acc = acc + -8 if acc > 1554
		acc = 3937 - acc
		acc = 4773 - acc if acc > 2385
		acc = acc + 1 if acc > 2380
		acc = 4765 - acc if acc < 2382
		acc = acc + -1 if acc < 2384
		acc = 4769 - acc if acc < 2385
		acc = acc + -359
		""", 3545)]
	public void Part1(string input, long expected)
	{
		long result = SolveProblem(YEAR, DAY, PART1, input);
		result.ShouldBe(expected);
	}
}
