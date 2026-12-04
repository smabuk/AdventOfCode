using static AdventOfCode.Solutions._2026.Day04;

namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 04: Perilous Pier https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Perilous Pier")]
[GenerateVisualiser]
public partial class Day04 {

	[Init]
	public static void LoadBarcodes(string[] input) => _barcodes = [.. input.As<Barcode>()];
	private static IEnumerable<Barcode> _barcodes = [];

	// 7951 too low
	// 8328 too high
	public static int Part1() => _barcodes.Sum(FigureOutFewestInstructions);

	internal static int FigureOutFewestInstructions(Barcode barcode)
	{
		if (barcode.UniqueColorsCount == 0) {
			VisualiseString($"{1,3} Barcode {barcode.Pattern,-15} matches instructions ?");
			return 1;
		}

		int fewestInstructions = barcode.UniqueColorsCount;
		int maxLength = barcode.Pattern.TrimEnd('?').Length;

		for (int i = barcode.UniqueColorsCount; i <= maxLength; i++) {
			string subPattern = barcode.Pattern[..i];

			// replace all of the ? with combinations of the unique colours
			int questionMarkCount = subPattern.Count(c => c == '?');
			string possiblePermutationColours = barcode.UniqueColors;
			for (int pI = 1; pI < i; pI++) {
				possiblePermutationColours = $"{possiblePermutationColours}{barcode.UniqueColors}";
			}
			List<char[]> permutations = [..possiblePermutationColours.Permute(questionMarkCount)];
			foreach (char[] permutation in permutations) {
				char[] possiblePattern = subPattern.ToCharArray();
				for (int qI = 0; qI < questionMarkCount; qI++) {
					possiblePattern[possiblePattern.IndexOf('?')] = permutation[qI];
				}

				string instructions = new(possiblePattern);
				if (barcode.InstructionsMatch(instructions)) {
					VisualiseString($"{instructions.Length,3} Barcode {barcode.Pattern,-15} matches instructions {instructions}");
					return instructions.Length;
				}
			}

		}


		throw new NotImplementedException($"No instructions found for barcode {barcode.Pattern}");
	}

	internal static bool InstructionsMatch(Barcode barcode, string instructions)
	{
		int index = 0;

		foreach (char code in barcode.Pattern) {
			if (code is '?') {

			} else if (code != instructions[index]) {
				return false;
			}

			index = (index + 1) % instructions.Length;
		}

		return true;
	}


	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;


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
	extension(Barcode barcode)
	{
		public bool InstructionsMatch(string instructions) => Day04.InstructionsMatch(barcode, instructions);
	}

	extension(IEnumerable<Barcode> barcodes)
	{
		public int FewestInstructions() => barcodes.Select(FigureOutFewestInstructions).Min();
	}
}
