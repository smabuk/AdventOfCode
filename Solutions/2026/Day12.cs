using System.Numerics;

namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 12: Title https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("")]
[GenerateVisualiser]
public partial class Day12
{
	const char WALL = '#';
	const char EMPTY = '.';
	const long WALL_COST = long.MaxValue;

	[Init]
	public static void LoadRoomsSchematic(string[] input)
	{
		List<List<string>[]> roomsInput = [.. input.SplitBy(s => s == "").Chunk(3)];
		_schematics = roomsInput
			.Select(Schematic.Parse)
			.ToDictionary(s => s.Name);
	}

	private static Dictionary<char, Schematic> _schematics = [];

	public static long Part1()
	{
		// entrances and exits are at the middle of left, top, right and bottom
		// examing paths across the rooms the always enter and exit at the mid points
		// need to generate "heat maps" for each room, and then combine them to find the shortest path from entrance to exit
		// at each recursion we reduce the value of the room, and then we can combine the heat maps to find the shortest path

		Dictionary<char, List<RouteCost>> costs = [];
		Dictionary<char, Grid<List<RouteCost>>> costs2 = [];

		foreach (Schematic schematic in _schematics.Values) {
			VisualiseGrid(schematic.MundaneRoom, $"Room {schematic.Name} Mundane Grid");
			VisualiseGrid(schematic.Recursive, $"Room {schematic.Name} Recursive Grid");

			List<RouteCost> reduced = Reduce(schematic.MundaneRoom.Map(c => c switch
			{
				WALL => WALL_COST,
				_ => 1
			}), _schematics);

			Grid<long> mundane = MundaneExpansion(schematic, _schematics);

			costs[schematic.Name] = FindSuccesfulCosts(mundane);
			costs2[schematic.Name] = Grid<List<RouteCost>>.CreateGrid(1, 1, (x, y) => FindSuccesfulCosts(mundane));
			//costs[schematic.Name] = FindSuccesfulCosts(schematic.MundaneRoom.Map(c => c switch
			//{
			//	WALL => WALL_COST,
			//	_ => 1
			//}));

			// combine heat maps to find shortest path from entrance to exit
			// at each recursion we reduce the value of the room
			// we can combine the heat maps to find the shortest path

			Grid<char> recursive = RecursiveExpansion(schematic, _schematics);
			//Debug.Assert(recursive.Width == 25, $"Expected recursive grid to be 25 wide, got {recursive.Width}");

		}

		//Debug.Assert(costs['T'].Min(v => v.Cost) == 40L, $"Expected room T to have shortest path of 40, got {costs.Count}");
		//return costs['T'].Min(v => v.Cost);
		return costs2['T'][0, 0].Min(v => v.Cost);
	}

	internal static List<RouteCost> Reduce(Grid<long> grid, Dictionary<char, Schematic> schematics)
	{
		List<RouteCost> gridCosts = FindSuccesfulCosts(grid);
		int midPoint = grid.Width / 2;
		gridCosts = [.. gridCosts.Select(cost => new RouteCost(cost.Start / midPoint, cost.End / midPoint, cost.Cost))];
		gridCosts = [.. gridCosts, .. gridCosts.Select(c => new RouteCost(c.End, c.Start, c.Cost))];
		return gridCosts;
	}

	internal static List<RouteCost> Reduce(Grid<List<RouteCost>> grid, Dictionary<char, Schematic> schematics)
	{
		List<RouteCost> gridCosts = FindSuccesfulCosts(grid);
		int midPoint = grid.Width / 2;
		gridCosts = [.. gridCosts.Select(cost => new RouteCost(cost.Start / midPoint, cost.End / midPoint, cost.Cost))];
		gridCosts = [.. gridCosts, .. gridCosts.Select(c => new RouteCost(c.End, c.Start, c.Cost))];
		return gridCosts;
	}

	internal static Grid<long> MundaneExpansion(Schematic schematic, Dictionary<char, Schematic> schematics)
	{
		//VisualiseGrid(schematic.Recursive, $"Room {schematic.Name} Recursive Grid");

		// pattern of expansion is taken from Recursive grid

		Grid<char> expanded = new(schematic.MundaneRoom.Width * schematic.Recursive.Width, schematic.MundaneRoom.Height * schematic.Recursive.Height);
		Grid<char> recursive = schematic.Recursive;

		for (int recursiveY = 0; recursiveY < recursive.Height; recursiveY++) {
			for (int recursiveX = 0; recursiveX < recursive.Width; recursiveX++) {
				char recursiveName = recursive[recursiveX, recursiveY];
				int offsetX = recursiveX * schematic.MundaneRoom.Width;
				int offsetY = recursiveY * schematic.MundaneRoom.Height;
				for (int mundaneY = 0; mundaneY < schematic.MundaneRoom.Height; mundaneY++) {
					for (int mundaneX = 0; mundaneX < schematic.MundaneRoom.Width; mundaneX++) {
						expanded[offsetX + mundaneX, offsetY + mundaneY] = schematics[recursiveName].MundaneRoom[mundaneX, mundaneY];
					}
				}
			}
		}

		//VisualiseGrid(expanded, $"Room {schematic.Name} Expanded Grid");

		return expanded.Map(c => c switch
		{
			WALL => WALL_COST,
			_ => 1
		});

	}

	internal static List<RouteCost> FindSuccesfulCosts(Grid<List<RouteCost>> grid)
	{
		List<RouteCost> costs = [];
		int midPoint = grid.Width / 2;
		Point left = new(0, midPoint);
		Point right = new(grid.Width - 1, midPoint);
		Point top = new(midPoint, 0);
		Point bottom = new(midPoint, grid.Height - 1);

		List<Point> entrancesAndExits = [left, right, top, bottom];
		List<(Point Start, Point End)> pairs = [.. entrancesAndExits.Combinations(2).Select(p => (p[0], p[1]))];

		foreach ((Point start, Point end) in pairs) {
			if (DijkstrasBasedOnRoute(grid, start, end)
				.TryGetValue(end, out long cost)) {
				costs.Add(new RouteCost(start, end, cost));
				VisualiseString($"Cost from {start} to {end}: {cost}");
			} else {
				//VisualiseString($"No path from {start} to {end}");
			}
		}

		return costs;
	}

	internal static List<RouteCost> FindSuccesfulCosts(Grid<long> grid)
	{
		List<RouteCost> costs = [];
		int midPoint = grid.Width / 2;
		Point left = new(0, midPoint);
		Point right = new(grid.Width - 1, midPoint);
		Point top = new(midPoint, 0);
		Point bottom = new(midPoint, grid.Height - 1);

		List<Point> entrancesAndExits = [left, right, top, bottom];
		List<(Point Start, Point End)> pairs = [.. entrancesAndExits.Combinations(2).Select(p => (p[0], p[1]))];

		foreach ((Point start, Point end) in pairs) {
			if (DijkstrasBasedOnCellValue(grid, start, end)
				.TryGetValue(end, out long cost)) {
				costs.Add(new RouteCost(start, end, cost));
				VisualiseString($"Cost from {start} to {end}: {cost}");
			} else {
				//VisualiseString($"No path from {start} to {end}");
			}
		}

		return costs;
	}

	internal static Grid<char> RecursiveExpansion(Schematic schematic, Dictionary<char, Schematic> schematics)
	{
		//VisualiseGrid(schematic.Recursive, $"Room {schematic.Name} Recursive Grid");

		// pattern of expansion is taken from Recursive grid

		Grid<char> expanded = new(schematic.Recursive.Width * schematic.Recursive.Width, schematic.Recursive.Height * schematic.Recursive.Height);
		Grid<char> recursive = schematic.Recursive;

		for (int recursiveY = 0; recursiveY < recursive.Height; recursiveY++) {
			for (int recursiveX = 0; recursiveX < recursive.Width; recursiveX++) {
				char recursiveName = recursive[recursiveX, recursiveY];
				int offsetX = recursiveX * schematic.Recursive.Width;
				int offsetY = recursiveY * schematic.Recursive.Height;
				for (int y = 0; y < schematic.Recursive.Height; y++) {
					for (int x = 0; x < schematic.Recursive.Width; x++) {
						expanded[offsetX + x, offsetY + y] = schematics[recursiveName].Recursive[x, y];
					}
				}
			}
		}

		//VisualiseGrid(expanded, $"Room {schematic.Name} Expanded Recursive Grid");

		return expanded;
	}

	public static Dictionary<Point, T> DijkstrasBasedOnCellValue<T>(Grid<T> grid, Point start, Point end) where T : INumber<T>
	{

		PriorityQueue<Cell<T>, T> priorityQueue = new();
		priorityQueue.Enqueue(new(start, T.Zero), T.Zero);
		Dictionary<Point, T> costs = new() { { start, T.Zero } };

		while (priorityQueue.Count > 0) {
			Cell<T> cell = priorityQueue.Dequeue();

			foreach (Cell<T> neighbour in grid.GetAdjacentsAsCells(cell.Index)) {
				if (neighbour.Value is WALL_COST) {
					continue;
				}
				if (!costs.ContainsKey(neighbour.Index)) {
					T cost = costs[cell.Index] + neighbour.Value;
					costs[neighbour.Index] = cost;
					if (neighbour.Index == end) {
						break;
					}
					priorityQueue.Enqueue(neighbour, cost);
				}
			}
		}

		return costs;
	}

	internal static Dictionary<Point, long> DijkstrasBasedOnRoute(Grid<List<RouteCost>> grid, Point start, Point end)
	{

		PriorityQueue<Cell<List<RouteCost>>, long> priorityQueue = new();
		priorityQueue.Enqueue(new(start, [new(start, start, 0)]), 0);
		Dictionary<Point, long> costs = new() { { start, 0 } };

		while (priorityQueue.Count > 0) {
			Cell<List<RouteCost>> cell = priorityQueue.Dequeue();

			List<Point> exits = [.. cell.Value.Select(rc => rc.End).Distinct()];
			foreach (Cell<List<RouteCost>> neighbour in grid.GetAdjacentsAsCells(cell.Index)) {
				Point intersect = cell.Value.Select(rc => rc.End).Distinct().Intersect(neighbour.Value.Select(rc => rc.Start).Distinct()).FirstOrDefault();
				if (intersect == default) {
					continue;
				}
				if (!costs.ContainsKey(neighbour.Index)) {
					long cost = costs[cell.Index] + cell.Value.Single(n => n.Start == intersect && n.End == neighbour.Index).Cost;
					costs[neighbour.Index] = cost;
					if (neighbour.Index == end) {
						break;
					}
					priorityQueue.Enqueue(neighbour, cost);
				}
			}
		}

		return costs;
	}


	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;

	internal sealed record RouteCost(Point Start, Point End, long Cost);

	internal sealed partial record Schematic(char Name, Grid<char> MundaneRoom, Grid<char> Recursive)
	{
		public static Schematic Parse(List<string>[] s)
		{
			char name = s[0][0][6];

			Grid<char> recursive = s[1].To2dGrid<char>();
			Grid<char> mundaneRoom = s[2].To2dGrid<char>();

			return new(name, mundaneRoom, recursive);
		}
	}
}
