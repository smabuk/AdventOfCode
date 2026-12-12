namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 11: Sprawling Warehouse https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Sprawling Warehouse")]
[GenerateVisualiser]
public partial class Day11
{
	[Init] public static void LoadInstructions(string[] input) => _instructions = [.. input.As<Instruction>()];
	private static IEnumerable<Instruction> _instructions = [];

	public static long Part1()
		=> _instructions
			.Aggregate(new Computer(2026), (comp, instr) => comp.Execute(instr))
			.Acc;

	public static string Part2()
	{
		return NO_SOLUTION_MESSAGE;

		// Pretty sure this is going to need the overlapping regions algorithm I've previously implemented




		//List<long> answers = [412, 415, 416, 421, 422, 423, 424, 429, 430, 433, 438, 441, 442, 447,
		//					  448, 449, 450, 455, 456, 459, 460, 463, 464, 469, 470, 471, 472, 477,
		//					  478, 481, 486, 489, 490, 495, 496, 497, 498, 503, 504, 507];

		//Dictionary<Instruction, HashSet<long>> instructionResults = _instructions.ToDictionary(instr => instr, instr => new HashSet<long>());

		//foreach (long answer in answers) {
		//	Computer computer = new(answer);
		// _ = instructionResults[null].Add(computer.Acc);
		//  VisualiseString($"Computer with Starting Acc={computer.Acc,10}");
		//	foreach (Instruction instruction in _instructions) {
		//		computer = computer.Execute(instruction);
		//		_ = instructionResults[instruction].Add(computer.Acc);
		//		//VisualiseString($"Computer after execution: Acc={computer.Acc}");
		//	}
		//	if (computer.Acc == 2026) {
		//		VisualiseString($"Found answer: {answer}\n");
		//	}
		//}

		//VisualiseStrings(["\nInstruction Results:", ..instructionResults.Select(kvp => $"{kvp.Key} => [{string.Join(", ", kvp.Value.Order())}]")]);

		//List<long> possibleStarts = [.. FindPossibleStarts(new Computer(2026), [.._instructions]).Order()];

#pragma warning disable CS0162 // Unreachable code detected
		Dictionary<Instruction, HashSet<long>> instructionResults = _instructions.ToDictionary(instr => instr, instr => new HashSet<long>());
#pragma warning restore CS0162 // Unreachable code detected

		List<Computer> computers = [new(2026)];
		foreach (Instruction instruction in _instructions.Reverse()) {
			//List<Instruction> undoInstructions = instruction.Undo();
			computers = [.. computers.OrderBy(comp => comp.Acc).SelectMany(comp => comp.Undo(instruction))];
			instructionResults[instruction].UnionWith(computers.Select(comp => comp.Acc));
		}

		VisualiseStrings(["\nInstruction Results:", ..instructionResults.Select(kvp => $"{kvp.Key,-50} => [{string.Join(", ", kvp.Value.Order())}]")]);
		return computers.Select(comp => comp.Acc).Distinct().Count().ToString();
	}

	private static IEnumerable<long> FindPossibleStarts(Computer computer, List<Instruction> instructions)
	{
		// Base case: if there are no more instructions, yield the current accumulator value
		// Find all the possible starting values that lead to the current accumulator value

		if (instructions.Count == 1) {
			yield return computer.Acc;
			yield break;
		}

		Instruction instruction = instructions[^1];
		//Instruction nextInstruction = instructions[^2];

		List<long> possibleStarts = instruction switch
		{
			InstrAdd(long value, null) => [.. FindPossibleStarts(new Computer(computer.Acc - value), instructions[..^1])],
			InstrSub(long value, null) => [.. FindPossibleStarts(new Computer(value - computer.Acc), instructions[..^1])],
			InstrAdd(long value, IfClause predicate) => predicate switch
			{
				LessThan(long byValue) when computer.Acc < byValue => [
								.. FindPossibleStarts(new Computer(computer.Acc - value), instructions[..^1]),
								.. FindPossibleStarts(computer, instructions[..^1]),
							],
				GrtrThan(long byValue) when computer.Acc > byValue => [
					.. FindPossibleStarts(new Computer(computer.Acc - value), instructions[..^1]),
					.. FindPossibleStarts(computer, instructions[..^1]),
					],
				_ => [
					.. FindPossibleStarts(new Computer(computer.Acc - value), instructions[..^1]),
					.. FindPossibleStarts(computer, instructions[..^1]),
					],
			},
			InstrSub(long value, IfClause predicate) => predicate switch
			{
				LessThan(long byValue) when computer.Acc < byValue => [
					.. FindPossibleStarts(new Computer(value - computer.Acc), instructions[..^1]),
					.. FindPossibleStarts(computer, instructions[..^1]),
				],
				GrtrThan(long byValue) when computer.Acc > byValue => [
					.. FindPossibleStarts(new Computer(value - computer.Acc), instructions[..^1]),
					.. FindPossibleStarts(computer, instructions[..^1]),
					],
				_ => [
						.. FindPossibleStarts(new Computer(value - computer.Acc), instructions[..^1]),
						.. FindPossibleStarts(computer, instructions[..^1]),
						]
			},
			_ => throw new NotImplementedException($"Instruction not implemented: {instruction}")
		};

		//possibleStarts.AddRange(FindPossibleStarts(computer, instructions[..^1]));

		foreach (long start in possibleStarts.Distinct()) {
			yield return start;
		}

	}

	internal record Computer(long Acc)
	{
		public Computer Execute(Instruction instruction)
		{
			Computer computer = instruction switch
			{
				InstrAdd(long value, null) => new Computer(Acc + value),
				InstrSub(long value, null) => new Computer(value - Acc),
				InstrSubUndo(long value, null) => new Computer((value - Acc)),
				InstrAdd(long value, IfClause predicate) => predicate switch
				{
					LessThan(long byValue) when Acc < byValue => new Computer(Acc + value),
					GrtrThan(long byValue) when Acc > byValue => new Computer(Acc + value),
					_ => this,
				},
				InstrSub(long value, IfClause predicate) => predicate switch
				{
					LessThan(long byValue) when Acc < byValue => new Computer(value - Acc),
					GrtrThan(long byValue) when Acc > byValue => new Computer(value - Acc),
					_ => this,
				},
				InstrSubUndo(long value, IfClause predicate) => predicate switch
				{
					LessThan(long byValue) when Acc < byValue => new Computer((value - Acc)),
					GrtrThan(long byValue) when Acc > byValue => new Computer((value - Acc)),
					_ => this,
				},
			};

			VisualiseString($"Acc {Acc,10} => {computer.Acc,10} - Instruction: {instruction}");
			return computer;
		}

		public List<Computer> Undo(Instruction instruction)
		{
			List<Instruction> undoInstructions = instruction.Undo();

			List<Computer> computers = instruction switch
			{
				InstrAdd(long value, null) => [new Computer(Acc - value)],
				InstrSub(long value, null) => [new Computer(value - Acc)],
				InstrAdd(long value, IfClause ifClause) => ifClause switch
				{
					LessThan(long byValue) when Acc < byValue => [new Computer(Acc - value), this],
					GrtrThan(long byValue) when Acc > byValue => [new Computer(Acc - value), this],
					_ => [new Computer(value - Acc), this],
				},
				InstrSub(long value, IfClause ifClause) => ifClause switch
				{
					LessThan(long byValue) when Acc < byValue => [new Computer(value - Acc), this],
					GrtrThan(long byValue) when Acc > byValue => [new Computer(value - Acc), this],
					_ => [new Computer(value - Acc), this],
				},
				//InstrSubUndo(long value, null) => new Computer((value - Acc)),
				//InstrAdd(long value, IfClause ifClause) => ifClause switch
				//{
				//	LessThan(long byValue) when Acc < byValue => new Computer(Acc + value),
				//	GrtrThan(long byValue) when Acc > byValue => new Computer(Acc + value),
				//	_ => this,
				//},
				//InstrSub(long value, IfClause ifClause) => ifClause switch
				//{
				//	LessThan(long byValue) when Acc < byValue => new Computer(value - Acc),
				//	GrtrThan(long byValue) when Acc > byValue => new Computer(value - Acc),
				//	_ => this,
				//},
				//InstrSubUndo(long value, IfClause ifClause) => ifClause switch
				//{
				//	LessThan(long byValue) when Acc < byValue => new Computer((value - Acc)),
				//	GrtrThan(long byValue) when Acc > byValue => new Computer((value - Acc)),
				//	_ => this,
				//},
				_ => throw new NotImplementedException($"Instruction not implemented: {instruction}")
			};

			VisualiseString($"Acc {Acc,10} => {Acc,10} - Instruction: {instruction}");
			return [.. computers.Where(comp => comp.Acc > 0)];
		}
	}

	[GenerateIParsable]
	internal closed partial record Instruction(long Value, IfClause? IfClause = null)
	{
		internal List<Instruction> Undo()
		{
			List<Instruction> undoInstructions = this switch
			{
				InstrAdd(long value, null) => [new InstrAdd(-value, null)],
				InstrSub(long value, null) => [new InstrSubUndo(value, null)],
				InstrSubUndo(long value, null) => throw new NotImplementedException($"Cannot undo instruction: {this}"),
				InstrAdd(long value, IfClause ifClause) => ifClause switch
				{
					LessThan(long byValue) => [new InstrAdd(-value, ifClause.Undo(value)), new InstrAdd(0, null)],
					GrtrThan(long byValue) => [new InstrAdd(-value, ifClause.Undo(value)), new InstrAdd(0, null)],
				},
				InstrSub(long value, IfClause ifClause) => ifClause switch
				{
					LessThan(long byValue) => [new InstrSubUndo(value, ifClause.Undo(value)), new InstrAdd(0, null)],
					GrtrThan(long byValue) => [new InstrSubUndo(value, ifClause.Undo(value)), new InstrAdd(0, null)],
				},
				InstrSubUndo(long value, IfClause ifClause) => throw new NotImplementedException($"Cannot undo instruction: {this}"),
			};

			VisualiseStrings(["", $"Undoing: {this}", .. undoInstructions.Select(instr => instr.ToString())]);

			return undoInstructions;
		}

		public static Instruction Parse(string s)
		{
			string[] parts = s.TrimmedSplit();

			return parts[2..] switch
			{
				["acc", "+", var number] => new InstrAdd(number.As<long>()),
				[var number, "-", "acc"] => new InstrSub(number.As<long>()),
				["acc", "+", var number, "if", "acc", var op, var byNumber] => new InstrAdd(number.As<long>(), IfClause.ParseFromArray(op, byNumber)),
				[var number, "-", "acc", "if", "acc", var op, var byNumber] => new InstrSub(number.As<long>(), IfClause.ParseFromArray(op, byNumber)),
				_ => throw new NotImplementedException($"Instruction not implemented: {s}")
			};
		}
	}

	internal sealed record InstrAdd(long Value, IfClause? IfClause = null) : Instruction(Value, IfClause)
	{
		public override string ToString() => IfClause is null
			? $"{nameof(InstrAdd)}: Acc = Acc + {Value}"
			: $"{nameof(InstrAdd)}: Acc = Acc + {Value} if {IfClause}";
	}
	internal sealed record InstrSub(long Value, IfClause? IfClause = null) : Instruction(Value, IfClause)
	{
		public override string ToString() => IfClause is null
			? $"{nameof(InstrSub)}: Acc = {Value} - Acc"
			: $"{nameof(InstrSub)}: Acc = {Value} - Acc if {IfClause}";
	}

	internal sealed record InstrSubUndo(long Value, IfClause? IfClause = null) : Instruction(Value, IfClause)
	{
		public override string ToString() => IfClause is null
			? $"{nameof(InstrSubUndo)}: Acc = Acc - {Value}"
			: $"{nameof(InstrSubUndo)}: Acc = Acc - {Value} if {IfClause}";
	}

	[GenerateIParsable]
	internal closed partial record IfClause(long Value)
	{
		public IfClause Undo(long byValue) => this switch
		{
			LessThan(long value) => new LessThan(value - byValue + 1),
			GrtrThan(long value) => new GrtrThan(value + byValue),
		};

		public static IfClause Parse(string s) => ParseFromArray(s[0..1], s[2..]);
		public static IfClause ParseFromArray(string op, string value)
		{
			return op switch
			{
				">" => new GrtrThan(value.As<long>()),
				"<" => new LessThan(value.As<long>()),
				_ => throw new NotImplementedException($"IfClause not implemented: {op}")
			};
		}
	}

	internal sealed record LessThan(long Value) : IfClause(Value)
	{
		public override string ToString() => $"Acc < {Value}";
	}
	internal sealed record GrtrThan(long Value) : IfClause(Value)
	{
		public override string ToString() => $"Acc > {Value} ";
	}
}
