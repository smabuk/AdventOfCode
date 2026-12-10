using System.Numerics;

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
	public static void LoadInstructions(string[] input) => _iceRegions =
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

	public static Dictionary<Point, int> DijkstrasWithCost1<T>(Grid<T> grid, Point start, Point end) where T : INumber<T>
	{
		PriorityQueue<Cell<T>, int> priorityQueue = new();
		priorityQueue.Enqueue(new(start, T.Zero), 0);
		Dictionary<Point, int> costs = new() { { start, 0 } };

		while (priorityQueue.Count > 0) {
			Cell<T> cell = priorityQueue.Dequeue();

			foreach (Cell<T> adjCell in grid.GetAdjacentsAsCells(cell.Index)) {
				Cell<T> neighbour = adjCell;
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


	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;
}
