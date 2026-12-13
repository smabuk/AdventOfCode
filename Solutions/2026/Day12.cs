namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 12: Unfathomable Workshop
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("Unfathomable Workshop")]
[GenerateVisualiser]
public partial class Day12
{
	const char WALL = '#';
	const long NO_ROUTE = long.MaxValue;

	static Rooms _rooms = [];

	[Init] public static void LoadRooms(string[] input) => _rooms = Rooms.Parse(input);

	public static long Part1()
	{
		const char TARGET_ROOM = 'T';
		const int  EXPANSIONS  = 8;

		VisualiseStrings([$"Rooms count: {_rooms.Count}", $"Room names {string.Join(",", _rooms.Keys)}"]);

		Room targetRoom = _rooms[TARGET_ROOM];

		return CalculateFewestSteps(
			targetRoom,
			targetRoom.Left,
			targetRoom.Right,
			EXPANSIONS,
			_rooms,
			[]).Distance;
	}

	public static string Part2() => "⭐ CONGRATULATIONS ⭐";

	static (long Distance, List<Point> Path) CalculateFewestSteps(Room room, Position start, Position end, int expansionLevel, Rooms rooms, Cache cache)
	{
		// values are the same either way, so we can just swap them to reduce the number of cache entries
		if (start.Direction > end.Direction) {
			(start, end) = (end, start);
		}

		if (cache.TryGetValue((room, start, end, expansionLevel), out long cached)) {
			return (cached, []);
		}

		HashSet<Position> seen = [];
		Dictionary<Position, Position?> cameFrom = [];
		cameFrom[start] = null;

		PriorityQueue<Position, long> q = new();
		q.Enqueue(start, 0);

		while (q.TryDequeue(out Position? position, out long distance)) {
			if (seen.Contains(position)) {
				continue;
			}

			if (position == end) {

				List<Point> path = GetPath(cameFrom, end);
				VisualiseMundaneWithPaths(room, expansionLevel, distance, start.Index, path);

				cache.Add((room, start, end, expansionLevel), distance);
				return (distance, path);
			}

			_ = seen.Add(position);

			foreach (Direction direction in Directions.UDLR) {
				Position newPosition;
				if (position.Direction == direction) {
					Direction newEdge = direction.Reverse();
					Point newIndex = position.Index.Move(direction);
					newPosition = new Position(newEdge, newIndex);
				} else {
					newPosition = new Position(direction, position.Index);
				}

				if (room.Recursive.IsOutOfBounds(newPosition.Index)) {
					continue;
				}

				long cost;

				if (expansionLevel < 0) {
					if (room.Mundane[newPosition.Index] is WALL) {
						cost = NO_ROUTE;
					} else if (newPosition.Index == position.Index) {
						cost = 0;
					} else {
						cost = 1;
					}
				} else {
					if (newPosition.Index == position.Index) {
						Room     newRoom = rooms[room.Recursive[newPosition.Index]];
						Position newStart = room.DirectionToEdgePosition(position.Direction);
						Position newEnd   = room.DirectionToEdgePosition(direction);
						(cost, _) = CalculateFewestSteps(newRoom, newStart, newEnd, expansionLevel - 1, rooms, cache);
					} else {
						cost = 1;
					}
				}

				if (cost is not NO_ROUTE) {
					if (!cameFrom.ContainsKey(newPosition)) {
						cameFrom[newPosition] = position;
					}
					q.Enqueue(newPosition, distance + cost);
				}
			}
		}

		cache.Add((room, start, end, expansionLevel), NO_ROUTE);
		return (NO_ROUTE, []);
	}

	private static List<Point> GetPath(Dictionary<Position, Position?> cameFrom, Position end)
	{
		// reconstruct path for the visualiser
		List<Position> path = [];
		Position? pathPosition = end;

		while (pathPosition is not null) {
			path.Add(pathPosition);
			pathPosition = cameFrom[pathPosition];
		}

		path = [.. path.DistinctBy(p => p.Index)];
		path.Reverse();
		return [.. path.Select(p => p.Index)];
	}

	class Cache : Dictionary<(Room, Position, Position, int), long>;

	record Room(char Name, Recursive Recursive, Mundane Mundane)
	{
		public readonly Position Top    = new(Direction.Up   , new Point(Mundane.Width / 2, 0               ));
		public readonly Position Right  = new(Direction.Right, new Point(Mundane.Width - 1, Mundane.Width / 2));
		public readonly Position Bottom = new(Direction.Down , new Point(Mundane.Width / 2, Mundane.Width - 1));
		public readonly Position Left   = new(Direction.Left , new Point(0                , Mundane.Width / 2));

		public Position DirectionToEdgePosition(Direction Direction)
		{
			return Direction switch
			{
				Direction.Up    => Top,
				Direction.Right => Right,
				Direction.Down  => Bottom,
				Direction.Left  => Left,
				_ => throw new Exception()
			};
		}

		public static Room Parse(List<string>[] sArray)
		{
			char name = sArray[0][0][6];

			Recursive recursive = sArray[1].To2dGrid().Copy<char, Recursive>();
			Mundane   mundane   = sArray[2].To2dGrid().Copy<char, Mundane>();

			return new(name, recursive, mundane);
		}
	};

	class Rooms : Dictionary<char, Room>
	{
		public static Rooms Parse(string[] sArray)
		{
			Rooms rooms = [];

			List<List<string>[]> roomsInput = [.. sArray.SplitByEmpty().Chunk(3)];

			foreach (List<string>[] roomInput in roomsInput) {
				Room room = Room.Parse(roomInput);
				rooms.Add(room.Name, room);
			}

			return rooms;
		}
	}

	record Mundane : Grid<char>;
	record Recursive : Grid<char>;

	record Position(Direction Direction, Point Index);

	private static void VisualiseMundaneWithPaths(Room room, int expansionLevel, long distance, Point startPosition, List<Point> path)
	{
		if (hasNoVisualiser) { return; }

		Grid<char> visualiseGrid = room.Mundane.Copy();
		path.ForEach(pos => visualiseGrid[pos] = 'O');
		visualiseGrid[startPosition] = 'S';

		(string Item, string Replacement)[] replacements = [("O", "[cyan]"), ("S", "[cyan]")];
		if (_visualise is not null) {
			replacements = _visualise.IsCapableOfMarkup()
				? [.. replacements.Select(m => (m.Replacement is (['[', .., ']'] and not [.., '/', ']']) ? ($"{m.Item}", $"{m.Replacement}{m.Item}[/]") : m))]
				: [.. replacements.Where(m => m.Replacement is not ['[', .., ']'])];

			string[] start = _visualise.IsCapableOfMarkup()
				? ["markup"]
				: [""];

			string[] output = [.. start,
				$"{room.Name}: Level: {expansionLevel}   Distance: {distance}",
				.. visualiseGrid.AsStrings(replacements),
				"",
				.. path.Chunk(10).Select(chunk => string.Join("->", chunk.Select(p => $"({p.X,2},{p.Y,2})")))
				];

			_visualise?.Invoke(output, _visualise.IsWebOutput());
		}
	}
}
