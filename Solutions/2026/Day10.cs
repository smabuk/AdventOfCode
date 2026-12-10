using IceRegion = Smab.Helpers.Grid<char>;

namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 10: Icy Expanse
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("Icy Expanse")]
[GenerateVisualiser]
public partial class Day10 {
	const char ROBOT = '@';
	const char SHELTER = 'S';
	const char WALL = '#';

	[Init] public static void LoadInstructions(string[] input) => _iceRegions =
		[.. input.SplitByEmpty().Select(region => region.To2dGrid())];

	private static List<IceRegion> _iceRegions = [];

	public static long Part1()
	{
		List<long> products =
			[..
			_iceRegions
			.Index()
			.ForEachContinue(region => VisualiseGrid(region.Item, $"Ice Region: {region.Index} Robots: {region.Item.AsString().Count(ROBOT)}"))
			.Select(region => FewestStepsToReachAllShelters(region.Item))
			.ToList()
			];

		return products.Product();
	}

	public static object Part2()
	{
		if (_iceRegions.Count > 3) {
			// Actual input has more than 3 regions, and isn't working
			return NO_SOLUTION_MESSAGE;
		}

		Dictionary<int, List<(Point Robot, Point Shelter)>> reachableShelters =
			_iceRegions
			.Index()
			.ForEachContinue(region => VisualiseGrid(region.Item, $"Ice Region: {region.Index} Robots: {region.Item.AsString().Count(ROBOT)}"))
			.ToDictionary(region => region.Index, region => FindSheltersReachableByRobots(region.Item).ToList());

		var products =
			//[..
			_iceRegions
			.Index()
			.ForEachContinue(region => VisualiseGrid(region.Item, $"Ice Region: {region.Index} Robots: {region.Item.AsString().Count(ROBOT)}"))
			.Select(region => DijkstrasForAllRobotsAtOnce(
					region.Item,
					[.. reachableShelters[region.Index].Select(r => r.Robot)],
					[.. reachableShelters[region.Index].Select(r => r.Shelter)])
					.ForEachContinue(x => VisualiseString($"Dijkstra result: {x}"))
					.Min(t => t.Value))
			.ToList()
			//]
			;

		return products.Product();
	}

	static IEnumerable<(Point Robot, Point Shelter)> FindSheltersReachableByRobots(IceRegion region)
	{
		List<Point> robots   = [.. region.ForEachCell(c => c == ROBOT  ).Select(c => c.Index)];
		List<Point> shelters = [.. region.ForEachCell(c => c == SHELTER).Select(c => c.Index)];
		Dictionary<Point, List<(int Steps, Point Robot, Point Shelter)>> stepsToShelter = [];
		Dictionary<Point, HashSet<Point>> reachable
			= robots.ToDictionary(r => r, r => shelters.ToHashSet());
		Dictionary<Point, HashSet<Point>> unreachable
			= robots.ToDictionary(r => r, (r => robots.Where(o => o != r).ToHashSet()));

		foreach (Point robot in robots) {
			foreach (Point shelter in shelters) {
				if (unreachable[robot].Contains(shelter)) { continue; }
				int steps = DijkstrasWithCost1(region, robot, shelter).GetValueOrDefault(shelter, int.MaxValue);
				VisualiseString($"{(steps != int.MaxValue ? steps : "Failed"),6} steps from robot {robot,30} to shelter {shelter,30}");
				if (steps is int.MaxValue) {
					unreachable[robot] = [.. unreachable[robot], shelter];
					unreachable[shelter] = [.. unreachable.GetValueOrDefault(shelter, []), robot];
					foreach (Point otherPoints in reachable[robot]) {
						unreachable[otherPoints] = [.. unreachable.GetValueOrDefault(otherPoints, []), shelter];
					}
					continue;
				}

				foreach (Point otherPoints in reachable[robot]) {
					reachable[otherPoints] = [.. reachable.GetValueOrDefault(otherPoints, []), shelter];
				}
				foreach (Point otherPoints in unreachable[robot]) {
					unreachable[otherPoints] = [.. unreachable.GetValueOrDefault(otherPoints, []), shelter];
				}
				stepsToShelter[robot] = [.. stepsToShelter.GetValueOrDefault(robot, []), (steps, robot, shelter)];
				yield return (robot, shelter);
				break;
			}
		}

		yield break;
	}

	/// <summary>
	/// All robots are in their own area and can't reach each other.
	/// </summary>
	/// <param name="region"></param>
	/// <returns>The fewest steps to reach all robots</returns>
	/// <exception cref="ApplicationException"></exception>
	static int FewestStepsToReachAllShelters(IceRegion region)
	{
		List<Point> robots = [.. region.ForEachCell(c => c == ROBOT).Select(c => c.Index)];
		List<Point> shelters = [.. region.ForEachCell(c => c == SHELTER).Select(c => c.Index)];
		Dictionary<Point, List<(int Steps, Point Robot, Point Shelter)>> stepsToShelter = [];
		Dictionary<Point, HashSet<Point>> reachable
			= robots.ToDictionary(r => r, r => shelters.ToHashSet());
		Dictionary<Point, HashSet<Point>> unreachable
			= robots.ToDictionary(r => r, (r => robots.Where(o => o != r).ToHashSet()));

		foreach (Point robot in robots) {
			foreach (Point shelter in shelters) {
				if (unreachable[robot].Contains(shelter)) { continue; }
				int steps = DijkstrasWithCost1(region, robot, shelter).GetValueOrDefault(shelter, int.MaxValue);
				VisualiseString($"{(steps != int.MaxValue ? steps : "Failed"),6} steps from robot {robot,30} to shelter {shelter,30}");
				if (steps is int.MaxValue) {
					unreachable[robot] = [.. unreachable[robot], shelter];
					unreachable[shelter] = [.. unreachable.GetValueOrDefault(shelter, []), robot];
					foreach (Point otherPoints in reachable[robot]) {
						unreachable[otherPoints] = [.. unreachable.GetValueOrDefault(otherPoints, []), shelter];
					}
					continue;
				}

				foreach (Point otherPoints in reachable[robot]) {
					reachable[otherPoints] = [.. reachable.GetValueOrDefault(otherPoints, []), shelter];
				}
				foreach (Point otherPoints in unreachable[robot]) {
					unreachable[otherPoints] = [.. unreachable.GetValueOrDefault(otherPoints, []), shelter];
				}
				stepsToShelter[robot] = [.. stepsToShelter.GetValueOrDefault(robot, []), (steps, robot, shelter)];
			}
		}

		if (stepsToShelter.All(s => s.Value.Count == 1)) {
			int steps = stepsToShelter.Sum(s => s.Value[0].Steps);
			VisualiseString($"Fewest steps to reach all robots: {steps}");
			return steps;
		}

		throw new ApplicationException("All robots are in their own area and can't reach eachother.");
	}

	public static Dictionary<Point, int> DijkstrasWithCost1(IceRegion grid, Point start, Point end)
	{
		PriorityQueue<Cell<char>, int> priorityQueue = new();
		priorityQueue.Enqueue(new(start, ROBOT), 0);
		Dictionary<Point, int> costs = new() { { start, 0 } };

		while (priorityQueue.Count > 0) {
			Cell<char> cell = priorityQueue.Dequeue();

			foreach (Cell<char> adjCell in grid.GetAdjacentsAsCells(cell.Index)) {
				Cell<char> neighbour = adjCell;
				if (neighbour.Value is WALL) {
					continue;
				}
				if (!costs.ContainsKey(neighbour.Index)) {
					int cost = costs[cell.Index] + 1;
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

	public static Dictionary<string, int> DijkstrasForAllRobotsAtOnce(Grid<char> grid, List<Point> starts, List<Point> ends)
	{
		static string CostString(IEnumerable<Point> points)
			=> string.Concat(points.Select(s => $"[({s.X},{s.Y})]"));

		VisualiseString($"Starting Dijkstra's for all robots at once with starts: {CostString(starts)} and ends: {CostString(ends)}");
		PriorityQueue<List<Cell<char>>, int> priorityQueue = new();
		priorityQueue.Enqueue([.. starts.Select(s => new Cell<char>(s, ROBOT))], 0);
		Dictionary<string, int> costs = new() { { CostString(starts), 0 } };

		while (priorityQueue.Count is > 0 /* and < 50_000 */) {
			List<Cell<char>> cells = priorityQueue.Dequeue();

			foreach (Direction direction in Directions.CardinalDirections) {
				List<Cell<char>> neighbours = [..
					cells.Select(c => grid.TryGetCell(c.Index.Move(direction), out Cell<char> temp)
						? temp.Value is WALL ? c : temp
						: throw new ApplicationException("Cell not found"))];
				if (neighbours.SequenceEqual(cells)) {
					//VisualiseString($"Skipping cells: {CostString(cells.Select(c => c.Index))} moving {direction}");
					continue;
				}
				//VisualiseString($"Current cells: {CostString(cells.Select(c => c.Index))} moving {direction}");
				string neighboursCosts = CostString(neighbours.Select(n => n.Index));
				if (!costs.ContainsKey(neighboursCosts)) {
					int cost = costs[CostString(cells.Select(c => c.Index))] + 1;
					costs[neighboursCosts] = cost;
					if (neighbours.Select(n => n.Index).SequenceEqual(ends)) {
						break;
					}
					//List<Cell<T>> neighbours = [.. cells.Select(c => grid[c.Index.Move(direction)])];
					priorityQueue.Enqueue(neighbours, cost);
				}
			}
		}

		string endString = CostString(ends);

		//if (priorityQueue.Count > 49_999) {
		//	return new Dictionary<string, int>() { { endString, 0 } };
		//}

		return costs.Where(kv => kv.Key == endString).ToDictionary(kv => kv.Key, kv => kv.Value);
	}
}
