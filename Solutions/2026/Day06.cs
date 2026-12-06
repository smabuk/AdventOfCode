namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 06: Obscured Airfield https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Obscured Airfield")]
[GenerateVisualiser]
public partial class Day06
{

	[Init]
	public static void LoadLightMap(string[] input)
	{
		IEnumerable<Instruction> _instructions = [.. input.As<Instruction>()];
		Dictionary<int, HashSet<int>> lightConnections = BuildConnections(_instructions);
		_lightingGrid = Untangle(lightConnections);
	}

	private static Grid<int> _lightingGrid = default!;

	public static int Part1() => _lightingGrid[_lightingGrid.Width / 2, _lightingGrid.Height / 2];

	public static string Part2()
	{
		bool isTest = _lightingGrid.Width < 5;

		Point targetId1 = new(47, 30);
		Point targetId2 = new(29, 59);
		Point targetId3 = new(56, 35);
		int targetId = 2026;

		if (isTest) {
			targetId1 = new(11, 20);
			targetId2 = new(10, 22);
			targetId3 = new(12, 20);
			targetId = 7;
		}

		Point lightTargetId = default!;
		for (int flip = 0; flip < 4; flip++) {
			Grid<int> flippedGrid = flip switch
			{
				0 => _lightingGrid,
				1 => _lightingGrid.FlipHorizontally(),
				2 => _lightingGrid.FlipVertically(),
				3 => _lightingGrid.FlipHorizontally().FlipVertically(),
				_ => _lightingGrid
			};

			foreach (int rotation in Enumerable.Sequence(0, 270, 90)) {
				Grid<int> rotatedGrid = flippedGrid.Rotate(rotation);

				Point id1 = (Point)rotatedGrid.FindAsPoint(lm => lm == 1)!;
				Point offset = id1 - targetId1;

				id1 -= offset;
				Point id2 = (Point)rotatedGrid.FindAsPoint(lm => lm == 2)! - offset;
				Point id3 = (Point)rotatedGrid.FindAsPoint(lm => lm == 3)! - offset;

				if (id1 == targetId1 && id2 == targetId2 && id3 == targetId3) {
					lightTargetId = (Point)rotatedGrid.FindAsPoint(lm => lm == targetId)! - offset;
					break;
				}
			}
		}

		return $"{lightTargetId.X},{lightTargetId.Y}";
	}

	private static Dictionary<int, HashSet<int>> BuildConnections(IEnumerable<Instruction> instructions)
	{
		Dictionary<int, HashSet<int>> lightConnections = [];

		foreach (Instruction instruction in instructions) {
			HashSet<int>? existingIds = [];

			if (lightConnections.TryGetValue(instruction.LightId, out existingIds)) {
				lightConnections[instruction.LightId] = [.. existingIds, .. instruction.LightIds];
			} else {
				lightConnections[instruction.LightId] = [.. instruction.LightIds];
			}

			foreach (int lightId in instruction.LightIds) {
				if (lightConnections.TryGetValue(lightId, out existingIds)) {
					lightConnections[lightId] = [.. existingIds, instruction.LightId];
				} else {
					lightConnections[lightId] = [instruction.LightId];
				}
			}
		}

		return lightConnections;
	}

	private static Grid<int> Untangle(Dictionary<int, HashSet<int>> lightConnections)
	{
		int gridSize = (lightConnections.Count(lm => lm.Value.Count == 3) / 4) + 2;
		Grid<int> lightingGrid = new(gridSize, gridSize);

		List<int> corners = [.. lightConnections.Where(lm => lm.Value.Count == 2).Select(lm => lm.Key)];
		List<int> edges = [.. lightConnections.Where(lm => lm.Value.Count == 3).Select(lm => lm.Key)];
		List<int> middle = [.. lightConnections.Where(lm => lm.Value.Count == 4).Select(lm => lm.Key)];

		// Start with a corner and work around the edges in a clockwise direction, filling in the light map
		Point index = new(0, 0);
		lightingGrid[index] = corners[0];
		_ = corners.Remove(corners[0]);

		for (int edge = 0; edge < 4; edge++) {
			Direction direction = edge switch
			{
				0 => Direction.Right,
				1 => Direction.Down,
				2 => Direction.Left,
				3 => Direction.Up,
				_ => throw new NotImplementedException()
			};

			for (int i = 0; i < gridSize - 1; i++) {
				Point previousIndex = index;
				index = index.Move(direction);

				if (index.X == 0 && index.Y == 0) {
					break;
				}

				int nextLightId = i == gridSize - 2
					? lightConnections[lightingGrid[previousIndex]].First(lid => corners.Contains(lid))
					: lightConnections[lightingGrid[previousIndex]].First(lid => edges.Contains(lid));

				if (i == gridSize - 1) {
					_ = corners.Remove(lightingGrid[previousIndex]);
				} else {
					_ = edges.Remove(lightingGrid[previousIndex]);
				}

				lightingGrid[index] = nextLightId;
			}
		}

		// Fill in the middle of the light map
		for (int y = 1; y < gridSize - 1; y++) {
			for (int x = 1; x < gridSize - 1; x++) {
				Point previousIndex = new(x, y - 1);
				Point leftIndex = new(x - 1, y);
				int nextLightId = lightConnections[lightingGrid[previousIndex]].First(lid => middle.Contains(lid) && lightConnections[lid].Contains(lightingGrid[leftIndex]));
				_ = middle.Remove(nextLightId);
				lightingGrid[x, y] = nextLightId;
			}
		}

		VisualiseLightMap(lightingGrid);

		return lightingGrid;
	}

	private static void VisualiseLightMap(Grid<int> lightingGrid)
	{
		if (_visualise is null) { return; }

		Grid<char> visualGrid = new(lightingGrid.Width, lightingGrid.Height);
		List<string> lines = [];

		StringBuilder line = new();
		foreach (int y in lightingGrid.RowIndexes()) {
			_ = line.Clear();
			foreach (int x in lightingGrid.ColIndexes()) {
				string cell = ($"{lightingGrid[x, y]}" ?? "");
				if (x != 0) {
					cell = cell.PadLeft(5, '-');
				} else {
					cell = cell.PadLeft(5, ' ');
				}
				_ = line.Append(cell);
			}

			lines.Add(line.ToString());
		}

		foreach (Cell<int> cell in lightingGrid.ForEachCell()) {
			visualGrid[cell.Index] = cell.Value.ToString()[^1];
		}

		VisualiseStrings(lines, "Light Map");
	}

	[GenerateIParsable]
	private sealed partial record Instruction(int LightId, List<int> LightIds)
	{
		public static Instruction Parse(string s)
		{
			string[] parts = s.TrimmedSplit('-', 2);
			int lightId = int.Parse(parts[0]);
			List<int> lightIds = [.. parts[1].TrimmedSplit(',').Select(int.Parse)];
			return new Instruction(lightId, lightIds);
		}
	}
}
