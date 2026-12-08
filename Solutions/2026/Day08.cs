namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 08: Word Pass https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Word Pass")]
[GenerateVisualiser]
public partial class Day08
{

	public static string Part1(string[] input) =>
		Password
			.Parse(input)
			.IteratePasswords()
			.ReturnValue;

	public static string Part2(string[] input) =>
		Password
			.Parse(input, true)
			.ReturnValue;

	internal sealed partial record Password()
	{
		public required string Value { get; init; }
		public int Step { get; private set; }
		public int Length => Value.Length;
		public bool HasReturnValue => Length >= returnStart + returnLength;

		List<long> StepLengths = [];

		public string ReturnValue
			=> isPart2 is false
				? Value[((int)returnStart - 1)..((int)returnStart - 1 + returnLength)]
				: GetPassword();

		bool isPart2 = false;
		long returnStart;
		int returnLength;

		// Part 1: Generate the password by iterating through the steps
		public Password IteratePasswords()
		{
			Password currentPassword = this;

			while (currentPassword.HasReturnValue is false) {
				currentPassword = currentPassword.Iterate();
			}

			return currentPassword;
		}

		public Password Iterate()
		{
			Password nextPassword = this with
			{
				Value = $"{Value}{new([.. Value[(Step)..((Step * 2) + 1)].Reverse()])}",
				Step = Step + 1,
			};

			VisualiseString($"\nStep {Step + 1}");
			if(_visualise.IsCapableOfMarkup()) {
				VisualiseStringWithMarkup($"{nextPassword.Value[..Step]}[cyan]{nextPassword.Value[(Step)..(Step + Step + 1)]}[/]{nextPassword.Value[(Step + Step + 1)..^(Step + 1)]}[cyan]{nextPassword.Value[^(Step + 1)..]}[/]");
			} else {
				VisualiseString($"{Value}");
				VisualiseString($"{new string(' ', Step)}{new string('^', Step + 1)}{new string(' ', nextPassword.Length - ((Step * 3) + 2))}{new string('v', (Step + 1))}");
				VisualiseString($"{nextPassword.Value}");
			}

			return nextPassword;
		}


		// Part 2: Get the password without generating the entire string
		private string GetPassword()
		{
			string seed = Value;
			char[] result = new char[returnLength];

			for (int index = 0; index < returnLength; index++) {
				result[index] = GetCharAt(seed, returnStart - 1 + index, StepLengths);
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


		// Parsing
		public static Password Parse(string[] input, bool isPart2 = false)
		{
			string seed = input[0].TrimmedSplit(':')[^1];
			long passwordStart = long.Parse(input[1].TrimmedSplit(':')[^1]);
			int passwordLength = int.Parse(input[2].TrimmedSplit(':')[^1]);

			passwordStart =
				seed == "abcde"
					? passwordStart
					: isPart2
						? passwordStart + 100_000_000_000_000
						: passwordStart;

			VisualiseStrings([
				$"Seed: {seed}",
				$"Password  start: {passwordStart}",
				$"Password length: {passwordLength}",
			]);

			return new()
			{
				Value = seed,
				Step = 0,
				returnStart = passwordStart,
				returnLength = passwordLength,
				StepLengths = GetStepLengths(seed, passwordStart, passwordLength),
				isPart2 = isPart2
			};
		}
	}
}
