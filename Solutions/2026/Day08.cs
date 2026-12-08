namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 08: Word Pass https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Word Pass")]
[GenerateVisualiser]
public partial class Day08
{

	public static string Part1(string[] input)
	{
		string seed = input[0].TrimmedSplit(':')[^1];
		int passwordStart = int.Parse(input[1].TrimmedSplit(':')[^1]);
		int passwordLength = int.Parse(input[2].TrimmedSplit(':')[^1]);

		Password password = Password.Seed(seed);

		while (password.Length < passwordStart + passwordLength) {
			password = password.Iterate();
		}

		return password.Value[(passwordStart - 1)..(passwordStart - 1 + passwordLength)];
	}
	[DebuggerDisplay("{Value} (Step: {Step}, Length: {Length})")]
	internal sealed partial record Password()
	{
		public required string Value { get; init; }
		public int Step { get; private set; }

		public int Length => Value.Length;

		public static Password Seed(string seed) => new() { Value = seed, Step = 1 };

		public Password Iterate()
			=> this with
			{
				Value = $"{Value}{new([.. Value[(Step - 1)..((Step * 2) - 1)].Reverse()])}",
				Step = Step + 1
			};
	}
}
