using Mainboard = Smab.Helpers.Grid<char>;
namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 09: Peaceful Parlor https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Peaceful Parlor")]
[GenerateVisualiser]
public partial class Day09
{
	const char OBSTRUCTION = '#';
	const char DAMAGED_TRACE = '.';
	const char VERTICAL_TRACE = '|';
	const char HORIZONTAL_TRACE = '-';

	const char TL_CORNER = 'F';
	const char TR_CORNER = '7';
	const char BL_CORNER = 'L';
	const char BR_CORNER = 'J';

	static readonly List<char> TILES = [
		OBSTRUCTION, DAMAGED_TRACE, VERTICAL_TRACE, HORIZONTAL_TRACE,
		TL_CORNER, TR_CORNER, BL_CORNER, BR_CORNER
	];

	const char REPL_OBSTRUCTION = '█';
	const char REPL_DAMAGED_TRACE = ' '; // lighter block
	const char REPL_VERTICAL_TRACE = '│';
	const char REPL_HORIZONTAL_TRACE = '─';
	const char REPL_TL_CORNER = '┌';
	const char REPL_TR_CORNER = '┐';
	const char REPL_BL_CORNER = '└';
	const char REPL_BR_CORNER = '┘';

	static readonly List<char> REPL_TILES = [
		REPL_OBSTRUCTION, REPL_DAMAGED_TRACE, REPL_VERTICAL_TRACE, REPL_HORIZONTAL_TRACE,
		REPL_TL_CORNER, REPL_TR_CORNER, REPL_BL_CORNER, REPL_BR_CORNER
	];

	static readonly List<(string, string)> REPLACEMENTS = [.. TILES.Zip(REPL_TILES).Select(pair => ($"{pair.First}", $"{pair.Second}"))];

	[Init] public static void LoadMainboard(string[] input) => _mainboard = input.To2dGrid();
	private static Mainboard _mainboard = default!;

	public static long Part1()
	{
		VisualiseGrid(_mainboard, "Mainboard");

		Mainboard currBoard = _mainboard.Copy();

		List<char> tilesChanged = [];
		int iterationCounter = 0;
		do {
			tilesChanged = [];
			foreach (Cell<char> tile in currBoard.ForEachCell(t => t.Value is DAMAGED_TRACE)) {
				List<Cell<char>> adjacent = [.. currBoard.GetAdjacentsAsCells(tile)];

				List<Connection> connections = [];
				int damagedCount = 0;
				foreach (Direction d in Directions.UDLR) {
					Cell<char>? tileAdjacent = adjacent
						.FirstOrDefault(a => a.Index == tile.Index.Move(d) && a?.Value is not OBSTRUCTION);
					if (tileAdjacent is null) {
						continue;
					}

					if (tileAdjacent.Value is DAMAGED_TRACE) {
						damagedCount++;
						connections.Add(new(tileAdjacent.Value, d));
					} else if (tileAdjacent.Value is VERTICAL_TRACE && d is Direction.Up or Direction.Down) {
						connections.Add(new(tileAdjacent.Value, d));
					} else if (tileAdjacent.Value is HORIZONTAL_TRACE && d is Direction.Left or Direction.Right) {
						connections.Add(new(tileAdjacent.Value, d));
					} else if (tileAdjacent.Value is TL_CORNER or TR_CORNER or BL_CORNER or BR_CORNER) {
						if (tileAdjacent.Value is TL_CORNER && d is Direction.Up or Direction.Left) {
							connections.Add(new(tileAdjacent.Value, d));
						} else if (tileAdjacent.Value is TR_CORNER && d is Direction.Up or Direction.Right) {
							connections.Add(new(tileAdjacent.Value, d));
						} else if (tileAdjacent.Value is BL_CORNER && d is Direction.Down or Direction.Left) {
							connections.Add(new(tileAdjacent.Value, d));
						} else if (tileAdjacent.Value is BR_CORNER && d is Direction.Down or Direction.Right) {
							connections.Add(new(tileAdjacent.Value, d));
						}
					}
				}

				if (connections.Count is > 0) {
					// TL CORNER
					if (connections.Where(ct => ct.Direction is Direction.Right or Direction.Down).ToList() is [var tld, var tlr]) {
						if ((tlr.Value is TR_CORNER or BR_CORNER or HORIZONTAL_TRACE)
							&& (tld.Value is BL_CORNER or BR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = TL_CORNER;
							tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
							continue;
						}
					}

					// TR CORNER
					if (connections.Where(ct => ct.Direction is Direction.Left or Direction.Down).ToList() is [var trd, var trl]) {
						if ((trl.Value is TL_CORNER or BL_CORNER or HORIZONTAL_TRACE)
							&& (trd.Value is BL_CORNER or BR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = TR_CORNER;
							tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
							continue;
						}
					}

					// BL CORNER
					if (connections.Where(ct => ct.Direction is Direction.Right or Direction.Up).ToList() is [var blu, var blr]) {
						if ((blr.Value is TR_CORNER or BR_CORNER or HORIZONTAL_TRACE)
							&& (blu.Value is TL_CORNER or TR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = BL_CORNER;
							tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
							continue;
						}
					}

					// BR CORNER
					if (connections.Where(ct => ct.Direction is Direction.Left or Direction.Up).ToList() is [var bru, var brl]) {
						if ((brl.Value is TL_CORNER or BL_CORNER or HORIZONTAL_TRACE)
							&& (bru.Value is TL_CORNER or TR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = BR_CORNER;
							tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
							continue;
						}
					}

					// VERTICAL TRACE
					if (connections.Where(ct => ct.Direction is Direction.Up or Direction.Down).ToList() is [var vu, var vd]) {
						if (((vu.Value is TL_CORNER or TR_CORNER or VERTICAL_TRACE)
							 && (vd.Value is BL_CORNER or BR_CORNER or VERTICAL_TRACE))
							) {
							currBoard[tile.Index] = VERTICAL_TRACE;
							tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
							continue;
						}

						//if (connections.Count == 2) {
						//	currBoard[tile.Index] = VERTICAL_TRACE;
						//	tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
						//	continue;
						//}
					}

					// HORIZONTAL TRACE
					if (connections.Where(ct => ct.Direction is Direction.Left or Direction.Right).ToList() is [var hl, var hr]) {
						if (((hl.Value is TL_CORNER or BL_CORNER or HORIZONTAL_TRACE)
							 && (hr.Value is TR_CORNER or BR_CORNER or HORIZONTAL_TRACE))
							) {
							currBoard[tile.Index] = HORIZONTAL_TRACE;
							tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
							continue;
						}
					}

					currBoard[tile.Index] = connections switch
					{
						[(TL_CORNER or TR_CORNER, Direction.Up), (DAMAGED_TRACE, Direction.Down)] => VERTICAL_TRACE,
						[(DAMAGED_TRACE, Direction.Up), (BL_CORNER or BR_CORNER, Direction.Down)] => VERTICAL_TRACE,
						[(TR_CORNER or BR_CORNER, Direction.Left), (DAMAGED_TRACE, Direction.Right)] => HORIZONTAL_TRACE,
						[(DAMAGED_TRACE, Direction.Left), (TL_CORNER or BL_CORNER, Direction.Right)] => HORIZONTAL_TRACE,
						[(_, Direction.Up), (_, Direction.Down)] => VERTICAL_TRACE,
						[(_, Direction.Left), (_, Direction.Right)] => HORIZONTAL_TRACE,
						[(_, Direction.Down), (_, Direction.Right)] => TL_CORNER,
						[(_, Direction.Down), (_, Direction.Left)] => TR_CORNER,
						[(_, Direction.Up), (_, Direction.Right)] => BL_CORNER,
						[(_, Direction.Up), (_, Direction.Left)] => BR_CORNER,
						_ => currBoard[tile.Index]
					};

					if (currBoard[tile.Index] is not DAMAGED_TRACE) {
						tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
					}
				}
			}

			VisualiseGrid(currBoard, $"Mainboard: {++iterationCounter}");

		} while (tilesChanged is not []);

		VisualiseGrid(currBoard, $"Final Mainboard with replacements:", replacements: REPLACEMENTS);
		VisualiseGrid(currBoard, $"Final Mainboard: {++iterationCounter}");

		return
			currBoard.ForEachCell(t => t.Value is not (DAMAGED_TRACE or OBSTRUCTION))
			.Select(cell => (cell.Index, BaseTime: cell.Value switch
			{
				VERTICAL_TRACE => 2,
				HORIZONTAL_TRACE => 3,
				TL_CORNER => 5,
				TR_CORNER => 7,
				BL_CORNER => 11,
				BR_CORNER => 13,
				_ => 0
			}))
			.Sum(cell => cell.BaseTime * (1L + (cell.Index.X * 1000) + cell.Index.Y));
	}

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;


	[DebuggerDisplay("{Value} ({Direction})")]
	private sealed record Connection(char Value, Direction Direction);


}
