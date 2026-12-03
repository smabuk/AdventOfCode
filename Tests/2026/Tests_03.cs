namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_03_Foggy_Forest
{
	const int DAY = 03;

	[Theory]
	[InlineData("""
		#...#
		.....
		.....
		.....
		#...#
		""", 1)]
	[InlineData("""
		.#..#
		.....
		.....
		.#..#
		.....
		""", 1)]
	[InlineData("""
		.....
		.....
		.##..
		.##..
		.....
		""", 1)]
	[InlineData("""
		#.###
		.##.#
		##.##
		.#.#.
		.##.#
		""", 1)]
	[InlineData("""
		#..#
		.##.
		.##.
		#..#
		""", 2)]
	[InlineData("""
		#...#
		.....
		..#.#
		.....
		#.#.#
		""", 2)]
	[InlineData("""
		#...#..
		.......
		..#...#
		.......
		#...#..
		.......
		..#...#
		""", 2)]
	[InlineData("""
		.##..
		.##.#
		.....
		#.##.
		..##.
		""", 2)]
	[InlineData("""
		#.#.#
		.....
		#.#.#
		.....
		#.#.#
		""", 5)]
	[InlineData("""
		#####
		#####
		#####
		#####
		#####
		""", 30)]
	public void Part1(string input, int expected)
	{
		int actual = SolveProblem(YEAR, DAY, PART1, input.TrimmedSplit(Environment.NewLine));
		actual.ShouldBe(expected);
	}
}
