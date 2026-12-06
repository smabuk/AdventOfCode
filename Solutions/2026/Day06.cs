namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 06: Obscured Airfield
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("Obscured Airfield")]
[GenerateVisualiser]
public partial class Day06 {

	[Init]
	public static void LoadInstructions(string[] input) => _instructions = [.. input.As<Instruction>()];
	private static IEnumerable<Instruction> _instructions = [];

	public static int Part1()
	{
		Dictionary<int, HashSet<int>> lightConnections = [];

		foreach (Instruction instruction in _instructions) {
			HashSet<int>? existingIds = [];

			if (lightConnections.TryGetValue(instruction.LightId, out  existingIds)) {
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

		int gridSize = (lightConnections.Count(lm => lm.Value.Count == 3) / 4) + 2;
		Point centre = new(gridSize / 2, gridSize / 2);

		//VisualiseString($"\nNo of corners = {lightConnections.Count(lm => lm.Value.Count == 2)}");
		//VisualiseString($"No of edges = {lightConnections.Count(lm => lm.Value.Count == 3)}");
		//VisualiseString($"No of middle = {lightConnections.Count(lm => lm.Value.Count == 4)}");
		//VisualiseString($"Grid size = {gridSize} x {gridSize}");
		//VisualiseString($"Centre = {centre}");

		Grid<int> lightMap = Untangle(lightConnections);

		return lightMap[centre];
	}

	private static Grid<int> Untangle(Dictionary<int, HashSet<int>> lightConnections)
	{
		int gridSize = (lightConnections.Count(lm => lm.Value.Count == 3) / 4) + 2;
		Grid<int> lightMap = new(gridSize, gridSize);

		List<int> corners = [.. lightConnections.Where(lm => lm.Value.Count == 2).Select(lm => lm.Key)];
		List<int> edges = [.. lightConnections.Where(lm => lm.Value.Count == 3).Select(lm => lm.Key)];
		List<int> middle = [.. lightConnections.Where(lm => lm.Value.Count == 4).Select(lm => lm.Key)];

		// Start with a corner and work around the edges in a clockwise direction, filling in the light map
		Point index = new(0, 0);
		lightMap[index] = corners[0];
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

				if (index.X == 0 && index.Y == 0 ) {
					break;
				}

				int nextLightId = i == gridSize - 2
					? lightConnections[lightMap[previousIndex]].First(lid => corners.Contains(lid))
					: lightConnections[lightMap[previousIndex]].First(lid => edges.Contains(lid));

				if (i == gridSize - 1) {
					_ = corners.Remove(lightMap[previousIndex]);
				} else {
					_ = edges.Remove(lightMap[previousIndex]);
				}

				lightMap[index] = nextLightId;
			}
		}

		// Fill in the middle of the light map
		for (int y = 1; y < gridSize - 1; y++) {
			for (int x = 1; x < gridSize - 1; x++) {
				Point previousIndex = new(x, y - 1);
				Point leftIndex = new(x - 1, y);
				int nextLightId = lightConnections[lightMap[previousIndex]].First(lid => middle.Contains(lid) && lightConnections[lid].Contains(lightMap[leftIndex]));
				_ = middle.Remove(nextLightId);
				lightMap[x, y] = nextLightId;
			}
		}

		VisualiseLightMap(lightMap);

		return lightMap;
	}

	private static void VisualiseLightMap(Grid<int> lightMap)
	{
		if(_visualise is null) { return; }

		Grid<char> visualGrid = new(lightMap.Width, lightMap.Height);
		List<string> lines = [];

		StringBuilder line = new();
		foreach (int y in lightMap.RowIndexes()) {
			_ = line.Clear();
			foreach (int x in lightMap.ColIndexes()) {
				string cell = ($"{lightMap[x, y]}" ?? "");
				if (x != 0) {
					cell = cell.PadLeft(5, '-');
				} else {
					cell = cell.PadLeft(5, ' ');
				}
				_ = line.Append(cell);
			}

			lines.Add(line.ToString());
		}

		foreach (Cell<int> cell in lightMap.ForEachCell()) {
			visualGrid[cell.Index] = cell.Value.ToString()[^1];
		}

		VisualiseStrings(lines, "Light Map");
	}

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;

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
