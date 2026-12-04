namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 04: Perilous Pier https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Perilous Pier")]
[GenerateVisualiser]
public partial class Day04
{

	const char ILLEGIBLE_COLOUR = '?';

	public static int Part1(string[] input)
		=> input
		.As<Barcode>()
		.FewestInstructions()
		.Sum();

	public static int Part2(string[] input)
		=> input
		.AsOneBigBarcode()
		.FewestInstructions()
		.Sum();

	internal static int FewestInstructions(Barcode barcode)
	{
		if (barcode.UniqueColours.Length == 0) {
			VisualiseString($"{1,3} Barcode {barcode.Pattern,-15} matches instructions ?");
			return 1;
		}

		for (int i = barcode.UniqueColours.Length; i <= barcode.Pattern.Length; i++) {
			string subPattern = barcode.Pattern[..i];

			if (subPattern.DoesNotContain(ILLEGIBLE_COLOUR)) {
				if (barcode.InstructionsMatch(subPattern)) {
					VisualiseString($"{subPattern.Length,3} Barcode {barcode.Pattern,-15} matches instructions {subPattern}");
					return subPattern.Length;
				} else {
					continue;
				}
			}

			foreach (string instructions in barcode.NextInstructionsAttempt(subPattern)) {
				if (instructions.Distinct().Count() < barcode.UniqueColours.Length) {
					continue;
				}

				if (barcode.InstructionsMatch(instructions)) {
					VisualiseString($"{instructions.Length,3} Barcode {barcode.Pattern,-15} matches instructions {instructions}");
					return instructions.Length;
				}
			}
		}

		throw new ApplicationException($"No instructions found for barcode {barcode.Pattern}");
	}

	internal static IEnumerable<string> NextInstructionsAttempt(string pattern, Barcode barcode)
	{
		if (pattern.DoesNotContain(ILLEGIBLE_COLOUR)) {
			yield return pattern;
			yield break;
		}

		int qIndex = pattern.IndexOf(ILLEGIBLE_COLOUR);

		foreach (char instruction in barcode.UniqueColours) {
			string possiblePattern = pattern.ReplaceAtIndex(qIndex, instruction);

			if (barcode.PatternCantMatch(possiblePattern)) {
				continue;
			}

			if (possiblePattern.Any(c => c == ILLEGIBLE_COLOUR)) {
				foreach (string result in barcode.NextInstructionsAttempt(possiblePattern)) {
					yield return result;
				}
			}

			if (possiblePattern.Distinct().Count() >= barcode.UniqueColours.Length) {
				yield return possiblePattern;
			}
		}
	}

	internal static bool InstructionsMatch(Barcode barcode, string instructions, bool checkIllegiblePatterns = false)
	{
		for (int i = 0; i < barcode.Pattern.Length; i++) {
			char code = barcode.Pattern[i];
			char expected = instructions[i % instructions.Length];

			if (code is not ILLEGIBLE_COLOUR && code != expected && (!checkIllegiblePatterns || expected is not ILLEGIBLE_COLOUR)) {
				return false;
			}
		}

		return true;
	}

	[GenerateIParsable]
	internal sealed partial record Barcode(string Pattern)
	{
		public string UniqueColours = string.Concat(Pattern.Distinct()).Replace($"{ILLEGIBLE_COLOUR}", "");

		public static Barcode Parse(string s) => new(s);
	}
}

file static class Day04Extensions
{
	extension(string s)
	{
		public string ReplaceAtIndex(int index, char c) => $"{s[..index]}{c}{s[(index + 1)..]}";
	}

	extension(IEnumerable<string> lines)
	{
		public Day04.Barcode AsOneBigBarcode() => new(string.Concat(lines));
	}

	extension(Day04.Barcode barcode)
	{
		public bool InstructionsMatch(string instructions) => Day04.InstructionsMatch(barcode, instructions);
		public bool PatternCantMatch(string instructions) => !Day04.InstructionsMatch(barcode, instructions, checkIllegiblePatterns: true);
		public IEnumerable<string> NextInstructionsAttempt(string pattern) => Day04.NextInstructionsAttempt(pattern, barcode);
		public IEnumerable<int> FewestInstructions() => [Day04.FewestInstructions(barcode)];
	}

	extension(IEnumerable<Day04.Barcode> barcodes)
	{
		public IEnumerable<int> FewestInstructions() => barcodes.Select(Day04.FewestInstructions);
	}
}
