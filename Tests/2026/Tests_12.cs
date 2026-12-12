namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_12_Unfathomable_Workshop
{
	const int DAY = 12;

	[Theory]
	[InlineData("""
		Room "T":

		92tt9
		2929t
		TTt2T
		ttt29
		99t9t

		##.##
		##..#
		..#..
		#...#
		##.##


		Room "t":

		t9tt9
		9t2tt
		t9t9t
		tt22t
		9tt29

		##.##
		##..#
		..#..
		#..##
		##.##


		Room "9":

		92229
		ttt9t
		t2ttt
		t9t29
		9tt9t

		##.##
		###.#
		..#..
		#.###
		##.##


		Room "2":

		92299
		222t2
		222t2
		9t222
		29229

		##.##
		#..##
		..#..
		##..#
		##.##
		""", 19_472_200)]
	public void Part1(string input, long expected)
	{
		long result = SolveProblem(YEAR, DAY, PART1, input);
		result.ShouldBe(expected);
	}
}
