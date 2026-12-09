namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_09_Peaceful_Parlor
{
	const int DAY = 09;

	[Theory]
	[InlineData("""
		...#..
		......
		F...F.
		L..7..
		......
		...#..
		""", 290521)]
	[InlineData("""
		F-7
		|#|
		L-J
		""", 50104)]
	[InlineData("""
		..........
		.|.F..|...
		..|....-..
		...L.F-..J
		L...#...-.
		.....-...|
		..7#L..|..
		|.........
		..||..-.-.
		..........
		""", 1853455)]
	public void Part1(string input, long expected)
	{
		long actual = SolveProblem(YEAR, DAY, PART1, input);
		actual.ShouldBe(expected);
	}
}
