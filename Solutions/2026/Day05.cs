using System.Collections.Immutable;

namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 05: Rhythmic Factory
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("Rhythmic Factory")]
[GenerateVisualiser]
public partial class Day05 {

	public static int Part1(string[] input)
	{
		List<Button> buttons = [.. input[0].As<Microwave>().Buttons];

		List<Button[]> combinationOfButtons = [
			.. buttons.CombinationsWithReplacement(1).Distinct(),
			.. buttons.CombinationsWithReplacement(2).Distinct(),
			.. buttons.CombinationsWithReplacement(3).SelectMany(x => x.Permute()).Distinct(),
			];

		HashSet<int> seenValues = [0];

		VisualiseString($"\n{0,4}: (No buttons pushed)");

		foreach (IEnumerable<Button> buttonCombo in combinationOfButtons) {
			Microwave microwave = new([.. buttonCombo]);
			microwave = microwave.Buttons.Aggregate(microwave, (mw, b) => mw.PressButton(b));

			if (seenValues.Add(microwave.Value)) {
				microwave.Visualise(buttonCombo);
			}
		}

		return seenValues.Sum();
	}

	public static int Part2(string[] input)
	{
		HashSet<int> seenValues = [0];

		_ = TryButtonPresses(input[0].As<Microwave>(), seenValues).ToList();

		return seenValues.Sum();
	}

	static IEnumerable<Microwave> TryButtonPresses(Microwave microwave, HashSet<int> seenValues)
	{
		foreach (Button button in microwave.Buttons) {
			Microwave newMicrowave = microwave.PressButton(button);

			if (seenValues.Add(newMicrowave.Value)) {
				yield return newMicrowave;

				foreach (Microwave deeperMicrowave in TryButtonPresses(newMicrowave, seenValues)) {
					yield return deeperMicrowave;
				}
			}
		}
	}

	internal static void VisualiseMicrowave(Microwave microwave, IEnumerable<Button>? buttonCombo)
	{
		if(_visualise is null) { return; }

		VisualiseString($"{microwave.Value,4}: {buttonCombo.AsString()}");
	}

	[GenerateIParsable]
	internal sealed partial record Microwave(ImmutableList<Button> Buttons)
	{
		public int Value { get; private init; } = 0;

		public Microwave PressButton(Button button)
		{
			int newValue = button switch
			{
				ButtonOct                    => Convert.ToInt32(Convert.ToString(Value, 8)),
				ButtonBsp                    => Value / 10,
				ButtonApp(_, int a)          => (Value * 10) + a,
				ButtonMul(_, int a)          => Value * a,
				ButtonDiv(_, int a)          => Value / a,
				ButtonRep(_, char a, char b) => int.Parse(Value.ToString().Replace(a, b)),
			};

			if (newValue > 9999 ) {
				return this;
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
			return s[1..^1] switch
			{
				['o', 'c', 't']          => new ButtonOct(s),
				['b', 'k', 's', 'p']     => new ButtonBsp(s),
				['*', .. string a]       => new ButtonMul(s, int.Parse(a)),
				['/', .. string a]       => new ButtonDiv(s, int.Parse(a)),
				[var a, '-', '>', var b] => new ButtonRep(s, a, b),
				[.. string a]            => new ButtonApp(s, int.Parse(a)),
				_                        => throw new ArgumentException($"Invalid button string: {s}")
			};
		}
	}

	private sealed record ButtonOct(string Name) : Button(Name);
	private sealed record ButtonBsp(string Name) : Button(Name);
	private sealed record ButtonApp(string Name, int A) : Button(Name);
	private sealed record ButtonDiv(string Name, int A) : Button(Name);
	private sealed record ButtonMul(string Name, int A) : Button(Name);
	private sealed record ButtonRep(string Name, char A, char B) : Button(Name);
}




file static class Day05Extensions
{
	extension(Day05.Microwave microwave)
	{
		public void Visualise(IEnumerable<Day05.Button>? buttonCombo = null)
			=> Day05.VisualiseMicrowave(microwave, buttonCombo);
	}

	extension(IEnumerable<Day05.Button>? buttons)
	{
		public string AsString() => string.Join(' ',buttons?.Select(bc => bc.Name) ?? Array.Empty<string>());
	}
}
