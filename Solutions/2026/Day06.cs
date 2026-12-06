using LightingGrid = Smab.Helpers.Grid<int>;
using LightingId = int;

namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 06: Obscured Airfield https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Obscured Airfield")]
[GenerateVisualiser]
public partial class Day06
{
	private static LightingGrid _lightingGrid = default!;

	[Init] public static void LoadLightMap(string[] input)
		=> _lightingGrid = input.As<Instruction>()
								.BuildConnections()
								.Untangle();

	public static LightingId Part1()
	{
		Point centre = new(_lightingGrid.XMax / 2, _lightingGrid.YMax / 2);
		VisualiseLightingGrid(_lightingGrid, centre);
		return _lightingGrid[centre];
	}

	public static string Part2()
	{
		(Point targetId1, Point targetId2, Point targetId3, LightingId targetId) = _lightingGrid.XMax < 5
			? (new Point(11, 20), new Point(10, 22), new Point(12, 20), 7)       // Test values
			: (new Point(47, 30), new Point(29, 59), new Point(56, 35), 2026);   // Actual values

		Point lightTargetId = _lightingGrid.FindTarget(targetId1, targetId2, targetId3, targetId);

		return $"{lightTargetId.X},{lightTargetId.Y}";
	}



	internal static Dictionary<LightingId, HashSet<LightingId>> BuildConnections(IEnumerable<Instruction> instructions)
	{
		Dictionary<LightingId, HashSet<LightingId>> lightConnections = [];

		foreach (Instruction instruction in instructions) {
			lightConnections[instruction.LightId] = [
				.. lightConnections.GetValueOrDefault(instruction.LightId, []),
				.. instruction.LightIds];

			foreach (LightingId lightId in instruction.LightIds) {
				lightConnections[lightId] = [
					.. lightConnections.GetValueOrDefault(lightId, []),
					instruction.LightId];
			}
		}

		return lightConnections;
	}

	internal static LightingGrid Untangle(Dictionary<LightingId, HashSet<LightingId>> lightConnections)
	{
		int gridSize = (lightConnections.Count(lm => lm.Value.Count == 3) / 4) + 2;

		LightingGrid lightingGrid
			= new LightingGrid(gridSize, gridSize)
			.FillInTheEdges(lightConnections)
			.FillInTheMiddle(lightConnections);

		return lightingGrid;
	}

	internal static LightingGrid FillInTheEdges(LightingGrid lightingGrid, Dictionary<LightingId, HashSet<LightingId>> lightConnections)
	{
		List<LightingId> corners = [.. lightConnections.Where(lc => lc.Value.Count is 2).Select(lc => lc.Key)];
		List<LightingId> edges   = [.. lightConnections.Where(lc => lc.Value.Count is 3).Select(lc => lc.Key)];

		Point index = Point.Zero;
		lightingGrid[index] = corners[0];
		_ = corners.Remove(lightingGrid[index]);

		foreach (Direction direction in new[] { Direction.Right, Direction.Down, Direction.Left, Direction.Up }) {
			for (int edgeIx = 0; edgeIx < lightingGrid.XMax; edgeIx++) {
				Point previousIndex = index;
				index = index.Move(direction);

				if (index.X == 0 && index.Y == 0) {
					break;
				}

				LightingId nextLightId = edgeIx == lightingGrid.XMax - 1
					? lightConnections[lightingGrid[previousIndex]].First(lid => corners.Contains(lid))
					: lightConnections[lightingGrid[previousIndex]].First(lid =>   edges.Contains(lid));

				if (edgeIx == lightingGrid.XMax) {
					_ = corners.Remove(lightingGrid[previousIndex]);
				} else {
					_ =   edges.Remove(lightingGrid[previousIndex]);
				}

				lightingGrid[index] = nextLightId;
			}
		}

		return lightingGrid;
	}

	internal static LightingGrid FillInTheMiddle(LightingGrid lightingGrid, Dictionary<LightingId, HashSet<LightingId>> lightConnections)
	{
		List<LightingId> middle = [.. lightConnections.Where(lc => lc.Value.Count == 4).Select(lc => lc.Key)];

		for (int y = 1; y < lightingGrid.YMax; y++) {
			for (int x = 1; x < lightingGrid.XMax; x++) {
				Point previousIndex = new(x, y - 1);
				Point leftIndex = new(x - 1, y);
				LightingId nextLightId = lightConnections[lightingGrid[previousIndex]]
					.First(lid => middle.Contains(lid) && lightConnections[lid].Contains(lightingGrid[leftIndex]));
				_ = middle.Remove(nextLightId);
				lightingGrid[x, y] = nextLightId;
			}
		}

		return lightingGrid;
	}

	internal static Point FindTarget(LightingGrid lightingGrid, Point targetId1, Point targetId2, Point targetId3, LightingId targetId)
	{
		for (int flip = 1; flip <= 3; flip++) {
			LightingGrid flippedGrid = flip switch
			{
				1 => lightingGrid,
				2 => lightingGrid.FlipHorizontally(),
				3 => lightingGrid.FlipVertically(),
				_ => throw new InvalidOperationException("Invalid flip value.")
			};

			foreach (int rotation in Enumerable.Sequence(0, 270, 90)) {
				LightingGrid rotatedGrid = flippedGrid.Rotate(rotation);

				Point id1 = (Point)rotatedGrid.FindAsPoint(id => id == 1)!;
				Point offset = id1 - targetId1;

				id1 -= offset;
				Point id2 = (Point)rotatedGrid.FindAsPoint(id => id == 2)! - offset;
				Point id3 = (Point)rotatedGrid.FindAsPoint(id => id == 3)! - offset;

				if (id1 == targetId1 && id2 == targetId2 && id3 == targetId3) {
					Point target = (Point)rotatedGrid.FindAsPoint(id => id == targetId)! - offset;
					VisualiseLightingGrid(rotatedGrid, id1 + offset, id2 + offset, id3 + offset, target + offset);
					return target;
				}
			}
		}

		throw new InvalidOperationException("Target not found.");
	}

	[GenerateIParsable]
	internal sealed partial record Instruction(LightingId LightId, List<LightingId> LightIds)
	{
		public static Instruction Parse(string s)
		{
			string[] parts = s.Split('-');
			LightingId lightId = LightingId.Parse(parts[0]);
			List<LightingId> lightIds = [.. parts[1].Split(',').Select(LightingId.Parse)];
			return new Instruction(lightId, lightIds);
		}
	}

	private static void VisualiseLightingGrid(LightingGrid lightingGrid, params Point[] centre)
	{
		if (_visualise is null) { return; }

		VisualiseString("\nLighting Grid");

		int padSize = (lightingGrid.Width * lightingGrid.Height).ToString().Length + 1;

		StringBuilder line = new();
		foreach (int y in lightingGrid.RowIndexes()) {
			_ = line.Clear();
			foreach (int x in lightingGrid.ColIndexes()) {
				string cell = ($"{lightingGrid[x, y]}" ?? "");
				string cellValue = $"{cell.PadLeft(padSize, x == 0 ? ' ' : '-')}";

				if (_visualise.IsCapableOfMarkup()) {
					if (centre.Contains(new Point(x, y))) {
						cellValue = $"[cyan][bold]{cellValue}[/][/]";
					}
				}

				_ = line.Append(cellValue);
			}

			if (_visualise.IsCapableOfMarkup()) {
				VisualiseStringWithMarkup(line.ToString());
			} else {
				VisualiseString(line.ToString());
			}
		}
	}
}

file static class Day06Extensions
{
	extension(LightingGrid grid)
	{
		public LightingGrid  FillInTheEdges(Dictionary<LightingId, HashSet<LightingId>> lightConnections) =>  Day06.FillInTheEdges(grid, lightConnections);
		public LightingGrid FillInTheMiddle(Dictionary<LightingId, HashSet<LightingId>> lightConnections) => Day06.FillInTheMiddle(grid, lightConnections);
		public Point FindTarget(Point targetId1, Point targetId2, Point targetId3, LightingId targetId) => Day06.FindTarget(grid, targetId1, targetId2, targetId3, targetId);
	}

	extension(IEnumerable<Day06.Instruction> instructions)
	{
		public Dictionary<LightingId, HashSet<LightingId>> BuildConnections() => Day06.BuildConnections(instructions);
	}

	extension(Dictionary<LightingId, HashSet<LightingId>> connections)
	{
		public LightingGrid Untangle() => Day06.Untangle(connections);
	}
}
