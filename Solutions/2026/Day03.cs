namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 03: Foggy Forest https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Foggy Forest")]
[GenerateVisualiser]
public partial class Day03
{

	const char TREE = '#';
	const char GROUND = '.';

	[Init] public static void LoadInstructions(string[] input) => _forestMap = input.To2dGrid();
	private static Grid<char> _forestMap = new(1, 1);

	public static int Part1()
	{
		int noOfSquares = 0;

		int width = _forestMap.Width;
		int height = _forestMap.Height;

		for (int x = 0; x < width; x++) {
			for (int y = 0; y < height; y++) {
				if (_forestMap[x, y] is GROUND) { continue; }

				for (int size = 1; size <= Math.Min(width - x - 1, height - y - 1); size++) {
					if (   _forestMap[x + size, y] is TREE
						&& _forestMap[x, y + size] is TREE
						&& _forestMap[x + size, y + size] is TREE) {
						noOfSquares++;
					}
				}
			}
		}

		return noOfSquares;
	}

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;
}
