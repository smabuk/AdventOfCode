using static Smab.Helpers.Direction;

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
	const char REPL_DAMAGED_TRACE = ' ';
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

	static readonly List<(string, string)> REPLACEMENTS =
		[.. TILES.Zip(REPL_TILES).Select(pair => ($"{pair.First}", $"{pair.Second}"))];

	[Init] public static void LoadMainboard(string[] input) => _mainboard = input.To2dGrid();
	private static Mainboard _mainboard = default!;

	public static long Part1()
	{
		VisualiseGrid(_mainboard, "Mainboard");

		Mainboard currBoard = _mainboard.SolvePart1();

		VisualiseGrid(currBoard, $"Final Mainboard with replacements:", replacements: REPLACEMENTS);
		VisualiseGrid(currBoard, $"Final Mainboard:");

		return currBoard.PrintTime;
	}

	internal static long PrintTime(Mainboard currBoard)
	{
		return
			currBoard
			.ForEachCell(t => t.Value is not (DAMAGED_TRACE or OBSTRUCTION))
			.Select(cell => (cell.Index, BaseTime: cell.Value switch
			{
				VERTICAL_TRACE   =>  2,
				HORIZONTAL_TRACE =>  3,
				TL_CORNER        =>  5,
				TR_CORNER        =>  7,
				BL_CORNER        => 11,
				BR_CORNER        => 13,
				_ => 0
			}))
			.Sum(tileTime => tileTime.BaseTime * (1L + (tileTime.Index.X * 1000) + tileTime.Index.Y));
	}

	internal static Mainboard SolvePart1(Mainboard mainboard)
	{
		Mainboard currBoard = mainboard.Copy();

		List<char> tilesChanged = [];
		int iterationCounter = 0;
		do {
			tilesChanged = [];
			foreach (Cell<char> tile in currBoard.ForEachCell(t => t.Value is DAMAGED_TRACE)) {
				List<Connection> connections = [];
				foreach (Direction dir in Directions.UDLR) {
					if (!currBoard.TryGetValue(tile.Index.Move(dir), out char adjacentTile)) {
						continue;
					}

					Connection? connection = adjacentTile switch
					{
						DAMAGED_TRACE                              => new(adjacentTile, dir),
						VERTICAL_TRACE   when dir is Up   or Down  => new(adjacentTile, dir),
						HORIZONTAL_TRACE when dir is Left or Right => new(adjacentTile, dir),
						TL_CORNER        when dir is Up   or Left  => new(adjacentTile, dir),
						TR_CORNER        when dir is Up   or Right => new(adjacentTile, dir),
						BL_CORNER        when dir is Down or Left  => new(adjacentTile, dir),
						BR_CORNER        when dir is Down or Right => new(adjacentTile, dir),
						_ => null
					};

					if (connection is not null) {
						connections.Add(connection);
					}
				}

				currBoard[tile.Index] = connections switch
				{
					[(TL_CORNER or TR_CORNER, Up  ), (DAMAGED_TRACE         , Down )] => VERTICAL_TRACE,
					[(TR_CORNER or BR_CORNER, Left), (DAMAGED_TRACE         , Right)] => HORIZONTAL_TRACE,
					[(DAMAGED_TRACE         , Up  ), (BL_CORNER or BR_CORNER, Down )] => VERTICAL_TRACE,
					[(DAMAGED_TRACE         , Left), (TL_CORNER or BL_CORNER, Right)] => HORIZONTAL_TRACE,
					[(_, Up  ), (_, Down )] => VERTICAL_TRACE,
					[(_, Left), (_, Right)] => HORIZONTAL_TRACE,
					[(_, Down), (_, Right)] => TL_CORNER,
					[(_, Down), (_, Left )] => TR_CORNER,
					[(_, Up  ), (_, Right)] => BL_CORNER,
					[(_, Up  ), (_, Left )] => BR_CORNER,
					_ => currBoard[tile.Index]
				};

				if (currBoard[tile.Index] is not DAMAGED_TRACE) {
					tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
				}

				if (connections.Count is 3 or 4) {
					if (connections.AllConnectionsOf(Right, Down) is [var tld, var tlr]) {
						// TL CORNER - F
						if (   (tlr.Value is TR_CORNER or BR_CORNER or HORIZONTAL_TRACE)
							&& (tld.Value is BL_CORNER or BR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = TL_CORNER;
						}
					}

					if (connections.AllConnectionsOf(Left, Down) is [var trd, var trl]) {
						// TR CORNER: 7
						if (   (trl.Value is TL_CORNER or BL_CORNER or HORIZONTAL_TRACE)
							&& (trd.Value is BL_CORNER or BR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = TR_CORNER;
						}
					}

					if (connections.AllConnectionsOf(Right, Up) is [var blu, var blr]) {
						// BL CORNER: L
						if (   (blr.Value is TR_CORNER or BR_CORNER or HORIZONTAL_TRACE)
							&& (blu.Value is TL_CORNER or TR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = BL_CORNER;
						}
					}

					if (connections.AllConnectionsOf(Left, Up) is [var bru, var brl]) {
						// BR CORNER: J
						if (   (brl.Value is TL_CORNER or BL_CORNER or HORIZONTAL_TRACE)
							&& (bru.Value is TL_CORNER or TR_CORNER or VERTICAL_TRACE)) {
							currBoard[tile.Index] = BR_CORNER;
						}
					}

					if (connections.AllConnectionsOf(Up, Down) is [var vu, var vd]) {
						// VERTICAL TRACE: |
						if (    (vu.Value is TL_CORNER or TR_CORNER or VERTICAL_TRACE)
							 && (vd.Value is BL_CORNER or BR_CORNER or VERTICAL_TRACE)
							) {
							currBoard[tile.Index] = VERTICAL_TRACE;
						}
					}

					if (connections.AllConnectionsOf(Left, Right) is [var hl, var hr]) {
						// HORIZONTAL TRACE: -
						if (    (hl.Value is TL_CORNER or BL_CORNER or HORIZONTAL_TRACE)
							 && (hr.Value is TR_CORNER or BR_CORNER or HORIZONTAL_TRACE)
							) {
							currBoard[tile.Index] = HORIZONTAL_TRACE;
						}
					}

					if (currBoard[tile.Index] is not DAMAGED_TRACE) {
						tilesChanged.Add(new Cell<char>(tile.Index, currBoard[tile.Index]));
					}
				}
			}

			if (_visualise.IsWebOutput()) {
				VisualiseGrid(currBoard, $"Mainboard: {++iterationCounter}", true, replacements: REPLACEMENTS);
			} else {
				VisualiseGrid(currBoard, $"Mainboard: {++iterationCounter}");
			}

		} while (tilesChanged is not []);

		return currBoard;
	}

	internal static List<Connection> AllConnectionsOf(IEnumerable<Connection> connections, params Direction[] directions)
		=> [.. connections.Where(ct => directions.Contains(ct.Direction))];

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;


	[DebuggerDisplay("{Value} ({Direction})")]
	internal sealed record Connection(char Value, Direction Direction);
}

file static class Day09Extensions
{
	extension (Mainboard board)
	{
		public Mainboard SolvePart1() => Day09.SolvePart1(board);
		public long PrintTime => Day09.PrintTime(board);
	}

	extension (IEnumerable<Day09.Connection> connections)
	{
		public List<Day09.Connection> AllConnectionsOf(params Direction[] directions)
			=> Day09.AllConnectionsOf(connections, directions);
	}
}
