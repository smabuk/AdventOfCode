namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 01: Dusty Shed
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("Dusty Shed")]
public partial class Day01 {

	[Init]
	public static void LoadIds(string[] input) => _countedContainerIds =
		[.. input
			.As<int>()
			.CountBy(id => id)
			.OrderBy(x => x.Value)
			.Select(x => x.Key)
		];

	private static List<int> _countedContainerIds = [];

	public static int Part1() => _countedContainerIds[^3..].Product();
	public static int Part2() => _countedContainerIds[..3].Product();
}
