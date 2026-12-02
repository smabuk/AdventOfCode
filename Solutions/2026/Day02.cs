namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 02: Fulminating Farmland https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Fulminating Farmland")]
public partial class Day02
{
	static List<Command> _program = [];

	[Init] public static void Init(string[] input) => _program = [.. input[0].Select(c => new Command(c))];

	public static int Part1()
		=> _program
			.Aggregate(new Robot(), (robot, command) => robot.MoveTo(command))
			.Distance;

	public static int Part2()
	{
		Dictionary<char, int> commandCounts = _program
			.GroupBy(c => c.Colour)
			.ToDictionary(g => g.Key, g => g.Count());

		return "rvbgyo"
			.AsCommands()
			.Where(cmd => commandCounts.ContainsKey(cmd.Colour))
			.Aggregate(new Robot(), (robot, command) => robot.MoveTo(command, commandCounts[command.Colour]))
			.Distance;
	}


	static readonly List<Waypoint> WAYPOINTS = [.. "roygbv".AsWaypoints()];
	static readonly int WAYPOINTS_LENGTH = WAYPOINTS.Count;
	static readonly Dictionary<char, int> _waypointPositions = WAYPOINTS.ToDictionary(c => c.Colour, c => c.Position);


	private sealed partial record Robot()
	{
		public int Distance { get; init; } = 0;
		public int Position { get; init; } = 0;

		public Robot MoveTo(Command command, int noOfTimes = 1)
		{
			int cmdDistance = _waypointPositions[command.Colour] - Position;
			int distance = cmdDistance switch
			{
				< 0 => WAYPOINTS_LENGTH + cmdDistance,
				  0 => WAYPOINTS_LENGTH,
				  _ => cmdDistance
			}
			+ (WAYPOINTS_LENGTH * (noOfTimes - 1));

			return this with { Position = _waypointPositions[command.Colour], Distance = Distance + distance };
		}
	}

	internal sealed partial record Command(char Colour);
	internal sealed partial record Waypoint(char Colour, int Position);
}

file static class Day02Extensions
{
	extension(string str)
	{
		public IEnumerable<Day02.Waypoint> AsWaypoints()
			=> str.Index().Select(c => new Day02.Waypoint(c.Item, c.Index));

		public IEnumerable<Day02.Command> AsCommands()
			=> str.Select(c => new Day02.Command(c));
	}
}
