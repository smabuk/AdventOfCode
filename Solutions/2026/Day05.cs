using static AdventOfCode.Solutions._2026.Day05;

namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 05: Title
/// https://adventofcode.com/
/// Samples and examples and tests
/// </summary>
[Description("")]
[GenerateVisualiser]
public partial class Day05 {

	[Init] public static void LoadMicrowave(string[] input) => _microwave = input[0].As<Microwave>();
	private static Microwave _microwave = default!;

	public static int Part1()
	{
		List<Button> buttons = _microwave.Buttons;

		List<Button[]> combinationOfButtons = [
			.. buttons.CombinationsWithReplacement(1).SelectMany(x => x.Permute()).DistinctBy(b => string.Concat(b.Select(bc => bc.Name))),
			.. buttons.CombinationsWithReplacement(2).SelectMany(x => x.Permute()).DistinctBy(b => string.Concat(b.Select(bc => bc.Name))),
			.. buttons.CombinationsWithReplacement(3).SelectMany(x => x.Permute()).DistinctBy(b => string.Concat(b.Select(bc => bc.Name))),
			];

		Dictionary<int, string> results = [];
		results.Add(0, "(No buttons pushed)");
		VisualiseString($"{0,4}: (No buttons pushed)");

		foreach (IEnumerable<Button> buttonCombo in combinationOfButtons) {
			Microwave microwave = new(string.Concat(buttonCombo.Select(bc => bc.Name)), [.. buttonCombo]);
			int value = microwave.Buttons.Aggregate(microwave, (mw, b) => mw.PressButton(b)).Value;
			if (!results.ContainsKey(value)) {
				results[value] = microwave.Name;
				VisualiseString($"{value,4}: {microwave.Name}");
			}
		}

		return results.Keys.Sum();
	}

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;

	[GenerateIParsable]
	internal sealed partial record Microwave(string Name, List<Button> Buttons)
	{
		private int _currentValue = 0;
		public int Value => _currentValue;

		public Microwave PressButton(Button button)
		{
			_currentValue = button switch
			{
				ButtonAppend(var _, var a) => (_currentValue * 10) + a,
				ButtonMultiply(var _, var a) => _currentValue * a,
				ButtonDivide(var _, var a) => (int)Math.Floor((double)_currentValue / a),
				ButtonReplaceAll(var _, var a, var b) => int.Parse(_currentValue.ToString().Replace(a.ToString(), b.ToString())),
				ButtonOctal(var _) => Convert.ToInt32(Convert.ToString(_currentValue, 8)),
				ButtonBackspace(var _) => _currentValue / 10,
			};

			return this;
		}


		public static Microwave Parse(string s)
		{
			List<Button> buttons = [.. s.Split().As<Button>()];
			return new Microwave(s, buttons);
		}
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
