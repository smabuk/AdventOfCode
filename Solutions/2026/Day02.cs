namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 02: Fulminating Farmland https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Fulminating Farmland")]
public partial class Day02
{

	const string WAYPOINTS = "roygbv";
	const int WAYPOINTS_LENGTH = 6;
	static readonly Dictionary<char, int> _waypointPositions = WAYPOINTS.Index().ToDictionary(c => c.Item, c => c.Index);
	static string _program = "";

	[Init] public static void InitProgram(string[] input) => _program = input[0];

	public static int Part1()
	{
		int distance = 0;
		int robotPosition = 0;

		foreach (char command in _program) {
			int cmdDistance = _waypointPositions[command] - robotPosition;

			distance += cmdDistance switch
			{
				< 0 => WAYPOINTS_LENGTH + cmdDistance,
				  0 => WAYPOINTS_LENGTH,
				  _ => cmdDistance
			};

			robotPosition = _waypointPositions[command];
		}

		return distance;
	}

	public static int Part2()
	{
		HashSet<char> seen = [.. WAYPOINTS.Except(_program.Distinct())];

		int robotPosition = 0;
		char command = WAYPOINTS[robotPosition];

		int distance = _program.Length * WAYPOINTS_LENGTH;

		while (true) {
			_ = seen.Add(command);
			if (seen.Count is WAYPOINTS_LENGTH) {
				break;
			}

			command = WAYPOINTS
				.Where(seen.DoesNotContain)
				.Select(cmd => (Command: cmd, Distance: _waypointPositions[cmd] - robotPosition))
				.OrderByDescending(c => c.Distance)
				.First()
				.Command;

			// subtract the distance offset because we double counted the first time that command appears in the program,
			// and we don't want to count the distance to get to that command again
			distance -= WAYPOINTS_LENGTH - ((WAYPOINTS_LENGTH + _waypointPositions[command] - robotPosition) % WAYPOINTS_LENGTH);

			robotPosition = _waypointPositions[command];
		}

		return distance;
	}
}
