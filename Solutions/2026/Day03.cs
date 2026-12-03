namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 03: Foggy Forest https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Foggy Forest")]
[GenerateVisualiser]
public partial class Day03
{
	const char TREE   = '#';
	const char GROUND = '.';

	[Init] public static void LoadInstructions(string[] input) => _forestMap = input.To2dGrid();
	private static Grid<char> _forestMap = new(1, 1);

	public static int Part1() =>
		_forestMap
		.ForEachCell()
		.Where(c => c.Value is TREE)
		.SelectMany(FindSquares)
		.Count();

	public static int Part2() =>
		_forestMap
		.ForEachCell()
		.Where(c => c.Value is TREE)
		.SelectMany(FindRotatedSquares)
		.Count();


	private static IEnumerable<Square> FindSquares(Cell<char> cell)
	{
		int x = cell.X;
		int y = cell.Y;

		if (_forestMap[x, y] is GROUND) { yield break; }

		for (int size = 1; size <= Math.Min(_forestMap.XMax - x, _forestMap.YMax - y); size++) {

			Point topLeft     = new(x       , y       );
			Point topRight    = new(x + size, y       );
			Point bottomRight = new(x + size, y + size);
			Point bottomLeft  = new(x       , y + size);

			if (   _forestMap[topRight]    is TREE
				&& _forestMap[bottomLeft]  is TREE
				&& _forestMap[bottomRight] is TREE) {

				VisualiseString($"Found square with top-left corner at ({x,3}, {y,3}) and size {size}.");

				yield return new Square(topLeft, topRight, bottomLeft, bottomRight);
			}
		}
	}

	private static IEnumerable<Square> FindRotatedSquares(Cell<char> cell)
	{
		int x = cell.X;
		int y = cell.Y;

		if (_forestMap[x, y] is GROUND) { yield break; }

		for (int dX = 1; dX <= _forestMap.XMax - x; dX++) {
			for (int dY = 0; dY <= _forestMap.YMax - y; dY++) {

				Point topLeft     = new(x          , y          );
				Point topRight    = new(x + dX     , y + dY     );
				Point bottomRight = new(x + dX - dY, y + dY + dX);
				Point bottomLeft  = new(x - dY     , y + dX     );

				if (   _forestMap.IsInBounds(topRight)
					&& _forestMap.IsInBounds(bottomLeft)
					&& _forestMap.IsInBounds(bottomRight)
					&& _forestMap[topRight]    is TREE
					&& _forestMap[bottomLeft]  is TREE
					&& _forestMap[bottomRight] is TREE) {

					VisualiseString($"Found rotated square with top-left corner at ({x,3}, {y,3}) and size ({dX,3}, {dY,3}).");

					yield return new Square(topLeft, topRight, bottomLeft, bottomRight);
				}
			}
		}
	}

	private sealed partial record Square(Point TopLeft, Point TopRight, Point BottomLeft, Point BottomRight);
}
