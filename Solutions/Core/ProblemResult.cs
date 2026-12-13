namespace AdventOfCode.Solutions.Core;

public readonly union ProblemResult(string, int, long)
{
	public static implicit operator string(ProblemResult result) => result switch
	{
		string s => s,
		int i => i.ToString(),
		long l => l.ToString(),
	};

	public static implicit operator int(ProblemResult result) => result switch
	{
		string s => int.Parse(s),
		int i => i,
		long l => (int)l,
	};

	public static implicit operator long(ProblemResult result) => result switch
	{
		string s => long.Parse(s),
		int i => i,
		long l => l,
	};

	public override string ToString() => (string)this;
}

public static class ProblemResultExtensions
{
	extension(ProblemResult result)
	{
		public string AsString() => (string)result;
		public int AsInt() => (int)result;
		public long AsLong() => (long)result;

		public bool StartsWith(char prefix) => result.AsString().StartsWith(prefix);
		public bool StartsWith(string prefix) => result.AsString().StartsWith(prefix);
	}
}
