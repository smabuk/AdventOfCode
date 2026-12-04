namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 04: Perilous Pier https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Perilous Pier")]
[GenerateVisualiser]
public partial class Day04
{

	public static int Part1(string[] input) => input.As<Barcode>().Sum(FigureOutFewestInstructions);
	public static int Part2(string[] input) => string.Join("", input).As<Barcode>().FewestInstructions();

	internal static int FigureOutFewestInstructions(Barcode barcode)
	{
		if (barcode.UniqueColorsCount == 0) {
			VisualiseString($"{1,3} Barcode {barcode.Pattern,-15} matches instructions ?");
			return 1;
		}

		int maxLength = barcode.Pattern.TrimEnd('?').Length;

		for (int i = barcode.UniqueColorsCount; i <= maxLength; i++) {
			string subPattern = barcode.Pattern[..i];

			int questionMarkCount = subPattern.Count(c => c == '?');

			if (questionMarkCount == 0) {
				if (barcode.InstructionsMatch(subPattern)) {
					VisualiseString($"{subPattern.Length,3} Barcode {barcode.Pattern,-15} matches instructions {subPattern}");
					return subPattern.Length;
				} else {
					continue;
				}
			}

			foreach (string instructions in GenerateInstructions(subPattern, barcode.UniqueColors, barcode)) {

				if (instructions.Distinct().Count() < barcode.UniqueColorsCount) {
					continue;
				}

				if (barcode.InstructionsMatch(instructions)) {
					VisualiseString($"{instructions.Length,3} Barcode {barcode.Pattern,-15} matches instructions {instructions}");
					return instructions.Length;
				}
			}
		}

		throw new NotImplementedException($"No instructions found for barcode {barcode.Pattern}");
	}

	internal static IEnumerable<string> GenerateInstructions(string pattern, string uniqueColours, Barcode barcode)
	{
		int questionMarkCount = pattern.Count(c => c == '?');

		if (questionMarkCount == 0) {
			yield return pattern;
			yield break;
		}

		int qIndex = pattern.IndexOf('?');

		foreach (char instruction in uniqueColours) {
			char[] possiblePattern = pattern.ToCharArray();

			possiblePattern[qIndex] = instruction;
			if (!barcode.InstructionsCanMatch(new(possiblePattern))) {
				continue;
			}

			if (possiblePattern.Any(c => c == '?')) {
				foreach (string result in GenerateInstructions(new(possiblePattern), uniqueColours, barcode)) {
					yield return result;
				}
			}

			if (possiblePattern.Distinct().Count() < uniqueColours.Length) {
				continue;
			}

			yield return new(possiblePattern);
		}
	}


	internal static bool InstructionsMatch(Barcode barcode, string instructions)
	{
		int index = 0;

		foreach (char code in barcode.Pattern) {
			if (code is not '?' && code != instructions[index]) {
				return false;
			}

			index = (index + 1) % instructions.Length;
		}

		return true;
	}

	internal static bool InstructionsCanMatch(Barcode barcode, string instructions)
	{
		int index = 0;

		foreach (char code in barcode.Pattern) {
			if (code is not '?' && instructions[index] is not '?' && code != instructions[index]) {
				return false;
			}

			index = (index + 1) % instructions.Length;
		}

		return true;
	}


	[GenerateIParsable]
	internal sealed partial record Barcode(string Pattern)
	{
		public int UniqueColorsCount = Pattern.Replace("?", "").Distinct().Count();
		public string UniqueColors = string.Concat(Pattern.Replace("?", "").Distinct());

		public static Barcode Parse(string s) => new(s);
	}

}

file static class Day04Extensions
{
	extension(Day04.Barcode barcode)
	{
		public bool InstructionsMatch(string instructions) => Day04.InstructionsMatch(barcode, instructions);
		public bool InstructionsCanMatch(string instructions) => Day04.InstructionsCanMatch(barcode, instructions);
		public int FewestInstructions() => Day04.FigureOutFewestInstructions(barcode);
	}

	extension(IEnumerable<Day04.Barcode> barcodes)
	{
		public int FewestInstructions() => barcodes.Sum(Day04.FigureOutFewestInstructions);
	}
}
