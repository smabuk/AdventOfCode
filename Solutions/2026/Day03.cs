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

	public static int Part1() => _forestMap
		.ForEachCell()
		.Where(c => c.Value is TREE)
		.Sum(c => FindSquares(c.X, c.Y).Count());

	private static IEnumerable<Square> FindSquares(int x, int y) {
		int width = _forestMap.Width;
		int height = _forestMap.Height;

		if (_forestMap[x, y] is GROUND) { yield break; }

		for (int size = 1; size <= Math.Min(width - x - 1, height - y - 1); size++) {
			if (   _forestMap[x + size, y] is TREE
				&& _forestMap[x, y + size] is TREE
				&& _forestMap[x + size, y + size] is TREE) {
				yield return new Square(new Point(x, y), size);
			}
		}
	}

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;




	private sealed partial record Square(Point TopLeft, int Size);
}
