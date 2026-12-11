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

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;


	internal record Computer(long Acc)
	{
		public Computer Execute(Instruction instruction)
		{
			return instruction switch
			{
				InstrAdd(long value, null) => new Computer(Acc + value),
				InstrSub(long value, null) => new Computer(value - Acc),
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
			};
		}
	}

	[GenerateIParsable]
	internal closed partial record Instruction(long Value, IfClause? IfClause = null)
	{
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

	internal sealed record InstrAdd(long Value, IfClause? IfClause = null) : Instruction(Value, IfClause);
	internal sealed record InstrSub(long Value, IfClause? IfClause = null) : Instruction(Value, IfClause);

	[GenerateIParsable]
	internal closed partial record IfClause(long Value)
	{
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

	internal sealed record LessThan(long Value) : IfClause(Value);
	internal sealed record GrtrThan(long Value) : IfClause(Value);
}
