using static AdventOfCode.Solutions._2026.Day07;

using Distance = Smab.Helpers.Point;

namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 07: Lava Flows https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Lava Flows")]
[GenerateVisualiser]
public partial class Day07
{

	[Init]
	public static void LoadInstructions(string[] input) => _instructions = [.. input.As<Instruction>()];
	private static IEnumerable<Instruction> _instructions = [];

	public static string Part1() => _instructions
		.SolveForTargetLocation("SHOVEL")
		.AsResultString();

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;

	internal static Point SolveForTargetLocation(string targetName, List<Instruction> instructions, Dictionary<string, InstructionOrLocation> results)
	{
		InstructionOrLocation? existingResult = results.GetValueOrDefault(targetName);
		if (existingResult is null) {
			List<Instruction> targetInstructions = [..instructions.Where(i => i.Name == targetName)];
			if (targetInstructions.Count == 0) {
				throw new InvalidOperationException($"No instruction found for target: {targetName}");
			} else if (targetInstructions.Count > 1) {
				VisualiseString($"Multiple instructions found for target: {targetName}");
				throw new InvalidOperationException($"Multiple instructions found for target: {targetName}");
			} else {
				results[targetName] = targetInstructions[0];
			}
		}

		if (results[targetName] is Instruction instruction) {
			if (instruction is InstrLocation loc) {
				results[targetName] = loc.Location;
			} else if (instruction is InstrDistanceFrom dist) {
				Point otherLocation = SolveForTargetLocation(dist.NameA, instructions, results);
				results[targetName] = new Point(otherLocation.X + dist.DistanceFrom.X, otherLocation.Y + dist.DistanceFrom.Y);
			} else if (instruction is InstrBetween between) {
				Point aLocation = SolveForTargetLocation(between.NameA, instructions, results);
				Point bLocation = SolveForTargetLocation(between.NameB, instructions, results);
				results[targetName] = new Point((aLocation.X + bLocation.X) / 2, (aLocation.Y + bLocation.Y) / 2);
			} else {
				throw new InvalidOperationException($"Unknown instruction type: {instruction.GetType().Name}");
			}
		}

		return results[targetName] switch {
			Point location => location,
			_ => throw new InvalidOperationException($"Unexpected result for {targetName}: {results[targetName]}")
		};
	}

	internal readonly union InstructionOrLocation(Point, Instruction);

	[GenerateIParsable]
	internal closed partial record Instruction(string Name)
	{
		public static Instruction Parse(string s)
		{
			string[] parts = s.TrimmedSplit([',', ' ']);
			return parts switch
			{
				[string name, "is", "at", string x, string y]
						=> new InstrLocation(name, new(int.Parse(x), int.Parse(y))),
				[string name, "is", string dx, string dy, "from", string other]
						=> new InstrDistanceFrom(name, new(int.Parse(dx), int.Parse(dy)), other),
				[string name, "is", "between", string a, "and", string b] => new InstrBetween(name, a, b),
				_ => throw new ArgumentException($"Invalid instruction: {s}")
			};
		}
	}
	private sealed record InstrLocation(string Name, Point Location) : Instruction(Name);
	private sealed record InstrDistanceFrom(string Name, Distance DistanceFrom, string NameA) : Instruction(Name);
	private sealed record InstrBetween(string Name, string NameA, string NameB) : Instruction(Name);
}

file static class Day07Extensions
{
	extension(IEnumerable<Day07.Instruction> instructions)
	{
		public Point SolveForTargetLocation(string targetName)
			=> Day07.SolveForTargetLocation(targetName, [.. instructions], []);
	}

	extension(Point location)
	{
		public string AsResultString() => $"{location.X},{location.Y}";
	}
}
