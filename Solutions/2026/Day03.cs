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

	[Init] public static void MapTheFoggyForest(string[] input)
	{
		_forestMap = input.To2dGrid();

		VisualiseGrid(_forestMap, "");
		VisualiseString("");
	}

	private static Grid<char> _forestMap = new(1, 1);

	public static int Part1() => CountTheSquares();
	public static int Part2() => CountTheSquares(rotate: true);


	private static int CountTheSquares(bool rotate = false) =>
		_forestMap
		.ForEachCell()
		.Where(c => c.Value is TREE)
		.SelectMany(tree => FindSquares(tree, rotate))
		.Count();

	private static IEnumerable<Square> FindSquares(Cell<char> cell, bool rotate)
	{
		int x = cell.X;
		int y = cell.Y;

		if (_forestMap[x, y] is GROUND) { yield break; }

		for (int dX = 1; dX <= int.Min(_forestMap.XMax - x, _forestMap.YMax - y); dX++) {
			for (int dY = 0; dY <= (rotate ? _forestMap.YMax - y : 0); dY++) {

				Point topLeft     = new(x          , y          );
				Point topRight    = new(x + dX     , y + dY     );
				Point bottomLeft  = new(x - dY     , y + dX     );
				Point bottomRight = new(x + dX - dY, y + dY + dX);

				if (   _forestMap.IsInBounds(topRight)
					&& _forestMap.IsInBounds(bottomLeft)
					&& _forestMap.IsInBounds(bottomRight)
					&& _forestMap[topRight]    is TREE
					&& _forestMap[bottomLeft]  is TREE
					&& _forestMap[bottomRight] is TREE) {

					Square square = new(topLeft, topRight, bottomLeft, bottomRight);
					yield return square;

					VisualiseSquare(square);

				}
			}
		}
	}

	private static void VisualiseSquare(Square square)
	{
		string title = $"Found square with top-left corner at ({square.TopLeft.X,3}, {square.TopLeft.Y,3}) and size ({square.TopRight.X - square.TopLeft.X,3}, {square.BottomLeft.Y - square.TopLeft.Y,3}).";

		Grid<char> forest = _forestMap.Copy();
		forest[square.TopLeft] = 'S';
		forest[square.TopRight] = 'S';
		forest[square.BottomLeft] = 'S';
		forest[square.BottomRight] = 'S';

		if (_visualise.IsCapableOfMarkup()) {
			VisualiseGridWithMarkup(forest, title, true, [("S", "[cyan]"), ($"{TREE}", "[gray]"), ($"{GROUND}", "[gray]")]);
		} else {
			VisualiseGrid(forest, title);
		}

	}

	private sealed partial record Square(Point TopLeft, Point TopRight, Point BottomLeft, Point BottomRight);
}
