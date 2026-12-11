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

	[Init]
	public static void LoadIceRegions(string[] input)
	{
		_iceRegions = [.. input.SplitByEmpty().Select(region => region.To2dGrid())];
		_reachableShelters =
			_iceRegions
			.Index()
			.ForEachContinue(region => VisualiseGrid(region.Item, $"Ice Region: {region.Index} Robots: {region.Item.AsString().Count(ROBOT)}"))
			.ToDictionary(region => region.Index, region => FindSheltersReachableByRobots(region.Item).ToList());
	}

	private static List<IceRegion> _iceRegions = [];
	private static Dictionary<int, List<(Point Robot, Point Shelter)>> _reachableShelters = [];


	public static long Part1()
	{
		List<long> products =
			[.. _iceRegions
				.Index()
				.Select(region => FewestStepsToReachShelters(
										region.Item,
										_reachableShelters[region.Index]))
			];

		return products.Product();
	}

	public static object Part2()
	{
		if (_iceRegions.Count > 3) {
			// Actual input has more than 3 regions, and isn't working
			return NO_SOLUTION_MESSAGE;
		}

		List<long> products =
			[.. _iceRegions
				.Index()
				.Select(region => FindStepsBroadcast(
						region.Item,
						_reachableShelters[region.Index])
						.ForEachContinue(x => VisualiseString($"Steps: {x.Value}"))
						.Min(t => t.Value))];

		return products.Product();
	}

	static IEnumerable<(Point Robot, Point Shelter)> FindSheltersReachableByRobots(IceRegion region)
	{
		List<Point> robots   = [.. region.ForEachCell(c => c == ROBOT  ).Select(c => c.Index)];
		List<Point> shelters = [.. region.ForEachCell(c => c == SHELTER).Select(c => c.Index)];
		Dictionary<Point, HashSet<Point>> reachable
			= robots.ToDictionary(r => r, r => shelters.ToHashSet());
		Dictionary<Point, HashSet<Point>> unreachable
			= robots.ToDictionary(r => r, (r => robots.Where(o => o != r).ToHashSet()));

		foreach (Point robot in robots) {
			foreach (Point shelter in shelters) {
				if (unreachable[robot].Contains(shelter)) { continue; }
				int steps = FindRouteSteps(region, robot, shelter).GetValueOrDefault(shelter, int.MaxValue);
				if (steps is int.MaxValue) {
					VisualiseString($"Failed from robot {robot,30} to shelter {shelter,30}");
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
				VisualiseString($"Robot {robot,30} can reach shelter {shelter,30}");
				yield return (robot, shelter);
				break;
			}
		}
	}

	/// <summary>
	/// All robots are in their own area and can't reach each other.
	/// </summary>
	/// <param name="region"></param>
	/// <returns>The fewest steps to reach all robots</returns>
	/// <exception cref="ApplicationException"></exception>
	static int FewestStepsToReachShelters(IceRegion region, List<(Point Robot, Point Shelter)> robotsAndShelters)
	{
		Dictionary<Point, List<(int Steps, Point Robot, Point Shelter)>> stepsToShelter = [];

		foreach ((Point robot, Point shelter) in robotsAndShelters) {
			int steps = FindRouteSteps(region, robot, shelter).GetValueOrDefault(shelter, int.MaxValue);
			VisualiseString($"{(steps != int.MaxValue ? steps : "Failed"),6} steps from robot {robot,30} to shelter {shelter,30}");
			if (steps is int.MaxValue) {
				continue;
			}

			stepsToShelter[robot] = [.. stepsToShelter.GetValueOrDefault(robot, []), (steps, robot, shelter)];
		}

		int minSteps = stepsToShelter.Sum(s => s.Value[0].Steps);
		VisualiseString($"Fewest steps to reach all robots: {minSteps}");
		return minSteps;
	}

	public static Dictionary<Point, int> FindRouteSteps(IceRegion region, Point start, Point end)
	{
		PriorityQueue<Cell<char>, int> priorityQueue = new();
		priorityQueue.Enqueue(new(start, ROBOT), 0);
		Dictionary<Point, int> costs = new() { { start, 0 } };

		while (priorityQueue.Count > 0) {
			Cell<char> cell = priorityQueue.Dequeue();

			foreach (Cell<char> adjCell in region.GetAdjacentsAsCells(cell.Index)) {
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

	public static Dictionary<string, int> FindStepsBroadcast(IceRegion region, List<(Point Robot, Point Shelter)> robotsAndShelters)
	{
		static string CostString(IEnumerable<Point> points)
			=> string.Concat(points.Select(s => $"({s.X},{s.Y})"));

		string endsHash = CostString(robotsAndShelters.Select(p => p.Shelter));
		VisualiseString($"Starting Dijkstra's for all robots at once with starts: {CostString(robotsAndShelters.Select(p => p.Robot))} and ends: {CostString(robotsAndShelters.Select(p => p.Shelter))}");
		PriorityQueue<List<Cell<char>>, int> priorityQueue = new();
		priorityQueue.Enqueue([.. robotsAndShelters.Select(p => new Cell<char>(p.Robot, ROBOT))], 0);
		Dictionary<string, int> costs = new() { { CostString(robotsAndShelters.Select(p => p.Robot)), 0 } };

		while (priorityQueue.Count is > 0 /* and < 50_000 */) {
			List<Cell<char>> cells = priorityQueue.Dequeue();

			foreach (Direction direction in Directions.CardinalDirections) {
				List<Cell<char>> neighbours = [..
					cells.Select(c => region.GetCell(c.Index.Move(direction)) switch {
						{ Value: WALL  }              => c,
						{ Value: not WALL } neighbour => neighbour,
					})];
				if (neighbours.SequenceEqual(cells)) {
					//VisualiseString($"Skipping cells: {CostString(cells.Select(c => c.Index))} moving {direction}");
					continue;
				}
				//VisualiseString($"Current cells: {CostString(cells.Select(c => c.Index))} moving {direction}");
				string neighboursCosts = CostString(neighbours.Select(n => n.Index));
				if (!costs.ContainsKey(neighboursCosts)) {
					int cost = costs[CostString(cells.Select(c => c.Index))] + 1;
					costs[neighboursCosts] = cost;
					if (neighboursCosts == endsHash) {
						break;
					}
					//List<Cell<T>> neighbours = [.. cells.Select(c => grid[c.Index.Move(direction)])];
					priorityQueue.Enqueue(neighbours, cost);
				}
			}
		}

		return costs.Where(kv => kv.Key == endsHash).ToDictionary(kv => kv.Key, kv => kv.Value);
	}
}
