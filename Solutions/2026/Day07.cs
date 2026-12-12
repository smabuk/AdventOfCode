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

	public static string Part1()
	{
		return _instructions
		.SolveForTargetLocation("SHOVEL")
		.AsResultString();
	}

	public static string Part2()
	{
		VisualiseString("");
		return NO_SOLUTION_MESSAGE;
#pragma warning disable CS0162 // Unreachable code detected
		return _instructions
			//.PruneFor("X")
			.ToList()
			.DebugStep1()
			.Clean()
			.SolveForTargetLocation("X")
			.AsResultString()
			;
#pragma warning restore CS0162 // Unreachable code detected
	}

	internal static Point SolveForTargetLocation(string targetName, List<Instruction> instructions, Dictionary<string, InstructionOrLocation> results, Instruction? prev = null)
	{
		InstructionOrLocation? existingResult = results.GetValueOrDefault(targetName);
		if (existingResult is null) {
			List<Instruction> targetInstructions = [.. instructions.Where(i => i.Name == targetName)];

			if (targetInstructions.Count == 0) {
				targetInstructions = [..instructions.Where(i =>
					i.Name == targetName
					|| (i is InstrDistanceFrom dist && dist.NameA == targetName)
					|| (i is InstrBetween between && (between.NameA == targetName || between.NameB == targetName))
					|| (i is InstrLocation location && location.Name == targetName)
					)];

				if (targetInstructions.Count > 1) {
					foreach (Instruction inst in targetInstructions) {
						VisualiseString($"Multiple target instructions {targetName}: {inst}");
					}
				}

				List<InstrDistanceFrom> froms = [.. targetInstructions.OfType<InstrDistanceFrom>()];
				List<InstrBetween> betweens = [.. targetInstructions.OfType<InstrBetween>()];

				if (froms.Count == 1) {
					VisualiseString($"Single Distance-from for {targetName}: {froms[0]}");
					InstrDistanceFrom dist = froms[0];
					if (dist.Name == prev?.Name) {
						VisualiseString($"Skipping previous instruction for {targetName}: {prev}");
					} else {
						VisualiseString($"Single Solve for {targetName} with same distance: {dist}");
						Distance result = SolveForTargetLocation(dist.NameA, [.. instructions], results, dist);
						results[dist.NameA] = result;
						results[targetName] = result;
					}
				//} else if (froms.Count > 1) {
				//	if (froms.All(d => d.DistanceFrom == froms[0].DistanceFrom && d.NameA == froms[0].NameA)) {
				//		VisualiseString($"Multiple Distance-from for {targetName} with same distance: {froms[0]}");
				//		InstrDistanceFrom dist = froms.Single(f => f.DistanceFrom == froms[0].DistanceFrom && f.Name != froms[0].Name);
				//		if (froms.Contains(prev)) {
				//			InstrDistanceFrom newDistanceFrom = new(prev!.Name, Distance.Zero, dist.Name);
				//			instructions = [.. instructions.Except(froms)];
				//			targetName = prev!.Name;
				//			results[targetName] = newDistanceFrom;
				//			VisualiseString($"c Multiple Skipping previous instruction for {targetName}: {prev}");
				//		}
				//	} else {
				//		throw new InvalidOperationException($"Multiple distance-from instructions found for target: {targetName} {froms}");
				//	}
				} else if (betweens.Count == 1) {
					InstrBetween between = betweens[0];
					instructions = [.. instructions.Except(betweens)];
					VisualiseString($"Between for {targetName}: {between}");
					string nameA = between.NameA == targetName ? between.Name : between.NameA;
					string nameB = between.NameB == targetName ? between.Name : between.NameB;
					Point aLocation = SolveForTargetLocation(nameA, instructions, results);
					results[nameA] = aLocation;
					Point bLocation = SolveForTargetLocation(nameB, instructions, results);
					results[nameB] = bLocation;
					results[targetName] = new Point((aLocation.X + bLocation.X) / 2, (aLocation.Y + bLocation.Y) / 2);
				} else if (betweens.Count > 1) {
					InstrBetween between = betweens[0];
					InstrBetween betweenKeep = betweens[1];
					instructions = [.. instructions.Except([betweenKeep])];
					VisualiseString($"Between for {targetName}: {between}");
					if (betweens.Count != 2 || betweens[0].NameA != betweens[1].NameA) {
						throw new InvalidOperationException($"Too many betweens");
					}

					results[between.Name] = new InstrDistanceFrom(between.Name, Distance.Zero, betweenKeep.Name);
					results[between.NameB] = new InstrDistanceFrom(between.NameB, Distance.Zero, betweenKeep.NameB);

					Point aLocation = SolveForTargetLocation(between.Name, instructions, results);
					Point bLocation = SolveForTargetLocation(between.NameB, instructions, results);
					results[targetName] = new Point((aLocation.X + bLocation.X) / 2, (aLocation.Y + bLocation.Y) / 2);
				}

			} else if (targetInstructions.Count > 1) {
				VisualiseString($"Multiple instructions found for target: {targetName}");
				throw new InvalidOperationException($"Multiple instructions found for target: {targetName}");
			} else {
				VisualiseString($"Single instruction for {targetName}: {targetInstructions[0]}");
				results[targetName] = targetInstructions[0];
			}
		}


		if (results.GetValueOrDefault(targetName) is Instruction instruction) {
			if (instruction is InstrLocation loc) {
				results[targetName] = loc.Location;
			} else if (instruction is InstrDistanceFrom dist) {
				Point otherLocation = SolveForTargetLocation(dist.NameA, instructions, results, instruction);
				results[targetName] = new Point(otherLocation.X + dist.DistanceFrom.X, otherLocation.Y + dist.DistanceFrom.Y);
			} else if (instruction is InstrBetween between) {
				Point aLocation = SolveForTargetLocation(between.NameA, instructions, results, instruction);
				Point bLocation = SolveForTargetLocation(between.NameB, instructions, results, instruction);
				results[targetName] = new Point((aLocation.X + bLocation.X) / 2, (aLocation.Y + bLocation.Y) / 2);
			} else {
				throw new InvalidOperationException($"Unknown instruction type: {instruction.GetType().Name}");
			}
		}

		Debug.Assert(results.GetValueOrDefault(targetName) is not null, $"No result found for {targetName}");

		return results[targetName] switch
		{
			Point location => location,
			_ => throw new InvalidOperationException($"Unexpected result for {targetName}: {results[targetName]}")
		};
	}

	internal static IEnumerable<Instruction> DebugStep1(List<Instruction> instructions)
	{
		Dictionary<string, List<InstructionOrLocation>> allIKnow = [];

		foreach (Instruction instr in instructions) {
			switch (instr) {
				case InstrLocation loc:
					allIKnow[loc.Name] = [.. allIKnow.GetValueOrDefault(loc.Name, []), loc];
					break;
				case InstrDistanceFrom dist:
					allIKnow[dist.Name] = [.. allIKnow.GetValueOrDefault(dist.Name, []), dist];
					allIKnow[dist.NameA] = [.. allIKnow.GetValueOrDefault(dist.NameA, []), new InstrDistanceFrom(dist.NameA, -dist.DistanceFrom, dist.Name)];
					break;
				case InstrBetween between:
					allIKnow[between.Name] = [.. allIKnow.GetValueOrDefault(between.Name, []), between];
					allIKnow[between.NameA] = [.. allIKnow.GetValueOrDefault(between.NameA, []), between];
					allIKnow[between.NameB] = [.. allIKnow.GetValueOrDefault(between.NameB, []), between];
					break;
				default:
					throw new InvalidOperationException($"Unknown instruction type: {instr.GetType().Name}");
			}

		}


		return [.. instructions];
	}

	internal static IEnumerable<Instruction> Clean(List<Instruction> instructions)
	{
		VisualiseString($"\nCleaningX");

		List<InstrBetween> betweens = [.. instructions.OfType<InstrBetween>()];

		var groupOfDistanceFrom = instructions.OfType<InstrDistanceFrom>().GroupBy(f => (f.NameA)).ToList();
		foreach (var group in groupOfDistanceFrom) {
			if (group.Count() > 1) {
				VisualiseString($"Multiple distance-from instructions found for target: {group.Key}\n  {group.First()}\n  {group.Last()}");
				InstrDistanceFrom dist1 = group.First();
				InstrDistanceFrom dist2 = group.Last();
				List<Instruction> any = [.. instructions.Where(i => i.Name == dist1.Name)];
				_ = instructions.Remove(dist1);
				_ = instructions.Remove(dist2);
				if (group.Count() > 2) {
					throw new InvalidOperationException($"Multiple distance-from instructions found for target: {group.Key} {group.ToList()}");
				}
				instructions.Add(new InstrDistanceFrom(dist1.Name, dist1.DistanceFrom - dist2.DistanceFrom, dist2.NameA));
			}
		}

		var groupOfBetween = instructions.OfType<InstrBetween>().GroupBy(f => (f.NameA)).ToList();
		foreach (var group in groupOfBetween) {
			if (group.Count() > 1) {
				VisualiseString($"Multiple between instructions found for target: {group.Key} {group.ToList()}");
				InstrBetween between1 = group.First();
				InstrBetween between2 = group.Last();
				_ = instructions.Remove(between2);
				//_ = instructions.Remove(between2);
				instructions.Add(new InstrDistanceFrom(between1.Name, Distance.Zero, between2.Name));
				instructions.Add(new InstrDistanceFrom(between1.NameB, Distance.Zero, between2.NameB));
			}
		}

		return instructions;
	}

	internal static IEnumerable<Instruction> PruneFor(string targetName, List<Instruction> instructions)
	{
		VisualiseString($"\nPruning");
		List<Instruction> prunedInstructions = [.. instructions.NotWhere(i => i.Name == targetName || (i is InstrDistanceFrom dist && dist.NameA == targetName) || (i is InstrBetween between && (between.NameA == targetName || between.NameB == targetName)))];
		VisualiseString($"{targetName} {prunedInstructions[0]}");


		return prunedInstructions;
	}

	internal static IEnumerable<Instruction> DebugInstructions(string targetName, List<Instruction> instructions)
	{
		VisualiseString($"\nDebugging");
		List<Instruction> prunedInstructions = [.. instructions.Where(i => i.Name == targetName || (i is InstrDistanceFrom dist && dist.NameA == targetName) || (i is InstrBetween between && (between.NameA == targetName || between.NameB == targetName)))];
		VisualiseString($"{targetName} {prunedInstructions[0]}");
		targetName = "BFD";
		prunedInstructions = [.. instructions.Where(i =>
			i.Name == targetName
					|| (i is InstrDistanceFrom dist && dist.NameA == targetName)
					|| (i is InstrBetween between && (between.NameA == targetName || between.NameB == targetName))
					|| (i is InstrLocation location && location.Name == targetName)
					)];
		VisualiseString($"{targetName} {prunedInstructions[0]}");

		List<InstrDistanceFrom> dists = [.. instructions.OfType<InstrDistanceFrom>()];
		List<InstrDistanceFrom> duplicateFroms = [];

		foreach (InstrDistanceFrom dist in dists) {
			if (dists.Any(d => dist.Name != dist.Name && d.DistanceFrom == dist.DistanceFrom && d.NameA == dist.NameA)) {
				VisualiseString($"Duplicate distance-from instruction found for {dist.NameA}: {dist.Name}");
				duplicateFroms.Add(dist);
			} else {
				duplicateFroms.Add(dist);
			}
		}

		return prunedInstructions;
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
		public IEnumerable<Day07.Instruction> PruneFor(string targetName) => Day07.PruneFor(targetName, [.. instructions]);
		public IEnumerable<Day07.Instruction> Clean() => Day07.Clean([.. instructions]);
		public IEnumerable<Day07.Instruction> DebugStep1() => Day07.DebugStep1([.. instructions]);
	}

	extension(Point location)
	{
		public string AsResultString() => $"{location.X},{location.Y}";
	}
}
