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

		VisualiseStrings([
			$"Seed: {seed}",
			$"Password  start: {passwordStart}",
			$"Password length: {passwordLength}",
		]);

		Password password = Password.Seed(seed);

		while (password.Length < passwordStart + passwordLength) {
			password = password.Iterate();
		}

		return password.Value[(passwordStart - 1)..(passwordStart - 1 + passwordLength)];
	}

	public static string Part2(string[] input)
	{
		string seed = input[0].TrimmedSplit(':')[^1];
		long passwordStart = long.Parse(input[1].TrimmedSplit(':')[^1]);
		int passwordLength = int.Parse(input[2].TrimmedSplit(':')[^1]);

		// Test input starts with 'a', so we don't add the extra 100_000_000_000_000 offset.
		passwordStart += seed.StartsWith('a') ? 0 : 100_000_000_000_000;

		VisualiseStrings([
			$"Seed: {seed}",
			$"Password  start: {passwordStart}",
			$"Password length: {passwordLength}",
		]);

		List<long> stepLengths = GetStepLengths(seed, passwordStart, passwordLength);

		return GetPassword(seed, passwordStart - 1, passwordLength, stepLengths);
	}

	private static List<long> GetStepLengths(string seed, long passwordStart, int passwordLength)
	{
		List<long> lengths = [seed.Length];

		while (lengths[^1] <= passwordStart + passwordLength - 1) {
			long prevLen = lengths[^1];
			long stepNo = lengths.Count;
			long newLen = prevLen + stepNo;
			lengths.Add(newLen);
		}

		VisualiseString($"Steps: {lengths.Count - 1}");

		return lengths;
	}

	private static string GetPassword(string seed, long passwordStart, int passwordLength, List<long> lengths)
	{
		char[] result = new char[passwordLength];

		for (int index = 0; index < passwordLength; index++) {
			result[index] = GetCharAt(seed, passwordStart + index, lengths);
		}

		return new string(result);
	}

	private static char GetCharAt(string seed, long index, List<long> lengths)
	{
		// Work backwards from last step
		for (int step = lengths.Count - 1; step >= 1; step--) {
			long prevLen = lengths[step - 1];
			long stepNo = step;
			long appendStart = step - 1;
			long appendLen = stepNo;

			if (index >= prevLen) {
				// index is currently in the appended section
				long offsetInAppend = index - prevLen;
				index = appendStart + (appendLen - 1 - offsetInAppend);
			}
		}

		// index is in the seed
		return seed[(int)index];
	}

	[DebuggerDisplay("{Value} (Step: {Step}, Length: {Length})")]
	private sealed partial record Password()
	{
		public required string Value { get; init; }
		public int Step { get; private set; }
		public int Length => Value.Length;

		public static Password Seed(string seed) => new() { Value = seed, Step = 0 };

		public Password Iterate()
		{
			int nextStep = Step + 1;
			Password nextPassword = this with
			{
				Value = $"{Value}{new([.. Value[(Step)..((Step * 2) + 1)].Reverse()])}",
				Step = nextStep,
			};

			string[] visualiseStrings = [
				$"{Value}",
				$"{new string(' ', Step)}{new string('^', nextStep)}{new string(' ', nextPassword.Length - (Step + nextStep + nextStep))}{new string('v', nextStep)}",
				$"{nextPassword.Value}",
			];

			VisualiseStrings(visualiseStrings, $"Step {nextStep}");

			return nextPassword;
		}
	}
}

