namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 05: Title
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("")]
[GenerateVisualiser]
public partial class Day05 {

	public static int Part1(string[] input)
	{
		List<Button> buttons = input[0].As<Microwave>().Buttons;

		List<Button[]> combinationOfButtons = [
			.. buttons.CombinationsWithReplacement(1).SelectMany(x => x.Permute()).DistinctBy(ButtonsAsString),
			.. buttons.CombinationsWithReplacement(2).SelectMany(x => x.Permute()).DistinctBy(ButtonsAsString),
			.. buttons.CombinationsWithReplacement(3).SelectMany(x => x.Permute()).DistinctBy(ButtonsAsString),
			];

		HashSet<int> results = [0];
		VisualiseString($"{0,4}: (No buttons pushed)");

		foreach (IEnumerable<Button> buttonCombo in combinationOfButtons) {
			Microwave microwave = new([.. buttonCombo]);
			int value = microwave.Buttons.Aggregate(microwave, (mw, b) => mw.PressButton(b)).Value;
			if (results.Add(value)) {
				VisualiseString($"{value,4}: {ButtonsAsString(buttonCombo)}");
			}
		}

		return results.Sum();
	}

	public static int Part2(string[] input)
	{
		HashSet<int> results = [0];
		VisualiseString($"{0,4}: (No buttons pushed)");
		_ = TryButtonPresses(input[0].As<Microwave>(), results).ToList();

		return results.Sum();
	}

	static IEnumerable<Microwave> TryButtonPresses(Microwave microwave, HashSet<int> results)
	{
		foreach (Button button in microwave.Buttons) {
			Microwave newMicrowave = microwave.PressButton(button);
			if (results.Add(newMicrowave.Value)) {
				VisualiseString($"{newMicrowave.Value,4}: {ButtonsAsString(newMicrowave.Buttons)}");
				yield return newMicrowave;

				foreach (Microwave deeperMicrowave in TryButtonPresses(newMicrowave, results)) {
					yield return deeperMicrowave;
				}
			}
		}
	}

	private static string ButtonsAsString(IEnumerable<Button> buttons) => string.Concat(buttons.Select(bc => bc.Name));

	[GenerateIParsable]
	internal sealed partial record Microwave(List<Button> Buttons)
	{
		public int Value { get; init; } = 0;

		public Microwave PressButton(Button button)
		{
			int newValue = button switch
			{
				ButtonAppend(var _, int a)            => (Value * 10) + a,
				ButtonMultiply(var _, int a)          => Value * a,
				ButtonDivide(var _, int a)            => (int)Math.Floor((double)Value / a),
				ButtonReplaceAll(var _, int a, int b) => int.Parse(Value.ToString().Replace(a.ToString(), b.ToString())),
				ButtonOctal(var _)                    => Convert.ToInt32(Convert.ToString(Value, 8)),
				ButtonBackspace(var _)                => Value / 10,
			};

			if (newValue > 9999 ) {
				newValue = Value;
			}

			return this with {Value = newValue};
		}

		public static Microwave Parse(string s) => new([.. s.Split().As<Button>()]);
	}

	[GenerateIParsable]
	internal closed partial record Button(string Name)
	{
		public static Button Parse(string s)
		{
			string[] parts = s.TrimmedSplit(["[", "]", "*", "/", "->"]);
			return s switch
			{
				_ when s.Contains("oct")  => new ButtonOctal(s),
				_ when s.Contains("bksp") => new ButtonBackspace(s),
				_ when s.Contains('*')    => new ButtonMultiply(s, int.Parse(parts[0])),
				_ when s.Contains('/')    => new ButtonDivide(s, int.Parse(parts[0])),
				_ when s.Contains("->")   => new ButtonReplaceAll(s, int.Parse(parts[0]), int.Parse(parts[1])),
				_                         => new ButtonAppend(s, int.Parse(parts[0]))
			};
		}
	}

	internal record ButtonAppend(string Name, int A) : Button(Name);
	internal record ButtonMultiply(string Name, int A) : Button(Name);
	internal record ButtonDivide(string Name, int A) : Button(Name);
	internal record ButtonReplaceAll(string Name, int A, int B) : Button(Name);
	internal record ButtonOctal(string Name) : Button(Name);
	internal record ButtonBackspace(string Name) : Button(Name);
}
