namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 01: Dusty Shed
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("Dusty Shed")]
[GenerateVisualiser]
public partial class Day01 {

	[Init]
	public static void LoadInstructions(string[] input) => _containerIds = [.. input.As<int>()];
	private static List<int> _containerIds = [];

	public static int Part1()
	{
		List<int> top3 = [.. _containerIds.CountBy(id => id).OrderByDescending(x => x.Value).Take(3).Select(x => x.Key)];
		return top3[0] * top3[1] * top3[2];
	}

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;
}
