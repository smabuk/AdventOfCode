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
		const int ITERATIONS = 8;

		VisualiseStrings([$"Rooms count: {_rooms.Count}", $"Room names {string.Join(",", _rooms.Keys)}"]);

		Room targetRoom = _rooms[TARGET_ROOM];

		return CalculateFewestSteps(
			targetRoom,
			targetRoom.MapLeft,
			targetRoom.MapRight,
			ITERATIONS,
			_rooms,
			[]);
	}

	public static string Part2() => "⭐ CONGRATULATIONS ⭐";

	static long CalculateFewestSteps(Room room, Position from, Position to, int level, Rooms rooms, Cache cache)
	{
		// values are the same either way, so we can just swap them to reduce the number of cache entries
		if (from.Direction > to.Direction) {
			(from, to) = (to, from);
		}

		if (cache.TryGetValue((room, from, to, level), out long cached)) {
			return cached;
		}

		HashSet<Position> seen = [];

		PriorityQueue<Position, long> q = new();
		q.Enqueue(from, 0);

		while (q.TryDequeue(out Position? position, out long distance)) {
			if (seen.Contains(position)) {
				continue;
			}

			if (position == to) {
				VisualiseGrid(room.Map, $"{room.Name}: Level: {level}   Distance: {distance,15}",
					clearScreen: _visualise.IsWebOutput());

				cache.Add((room, from, to, level), distance);
				return distance;
			}

			_ = seen.Add(position);

			foreach (Direction direction in Directions.UDLR) {
				Position newPosition;
				if (position.Direction == direction) {
					Direction newSide = direction.Reverse();
					Point newCoord = position.Index.Move(direction);
					newPosition = new Position(newSide, newCoord);
				} else {
					newPosition = new Position(direction, position.Index);
				}

				if (room.Template.IsOutOfBounds(newPosition.Index)) {
					continue;
				}

				long cost;

				if (level < 0) {
					if (room.Map[newPosition.Index] is WALL) {
						cost = NO_ROUTE;
					} else if (newPosition.Index == position.Index) {
						cost = 0;
					} else {
						cost = 1;
					}
				} else {
					if (newPosition.Index == position.Index) {
						Room     newRoom = rooms[room.Template[newPosition.Index]];
						Position newFrom = room.DirectionToSidePosition(position.Direction);
						Position newTo   = room.DirectionToSidePosition(direction);
						cost = CalculateFewestSteps(newRoom, newFrom, newTo, level - 1, rooms, cache);
					} else {
						cost = 1;
					}
				}

				if (cost is not NO_ROUTE) {
					q.Enqueue(newPosition, distance + cost);
				}
			}
		}

		cache.Add((room, from, to, level), NO_ROUTE);
		return NO_ROUTE;
	}

	class Cache : Dictionary<(Room, Position, Position, int), long>;

	record Room(char Name, Grid<char> Template, Grid<char> Map)
	{
		public readonly Position MapTop    = new (Direction.Up   , new Point(Map.Width / 2, 0           ));
		public readonly Position MapRight  = new (Direction.Right, new Point(Map.Width - 1, Map.Width / 2));
		public readonly Position MapBottom = new (Direction.Down , new Point(Map.Width / 2, Map.Width - 1));
		public readonly Position MapLeft   = new (Direction.Left , new Point(0            , Map.Width / 2));

		public Position DirectionToSidePosition(Direction Direction)
		{
			return Direction switch
			{
				Direction.Up    => MapTop,
				Direction.Right => MapRight,
				Direction.Down  => MapBottom,
				Direction.Left  => MapLeft,
				_ => throw new Exception()
			};
		}

		public static Room Parse(List<string>[] sArray)
		{
			char name = sArray[0][0][6];

			Grid<char> template = sArray[1].To2dGrid();
			Grid<char> map      = sArray[2].To2dGrid();

			return new(name, template, map);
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

	record Position(Direction Direction, Point Index);
}
