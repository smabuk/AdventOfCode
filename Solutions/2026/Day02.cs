namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 02: Fulminating Farmland https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Fulminating Farmland")]
public partial class Day02
{

	const string ROBOT_PATH = "roygbv";
	const int ROBOT_PATH_LENGTH = 6;
	static readonly Dictionary<char, int> _robotPositions = ROBOT_PATH.Index().ToDictionary(c => c.Item, c => c.Index);
	static string _program = "";

	[Init]
	public static void InitProgram(string[] input) => _program = input[0];

	public static int Part1()
	{
		int distance = 0;
		int robotIndex = 0;

		foreach (char command in _program) {
			int cmdDistance = _robotPositions[command] - robotIndex;

			distance += cmdDistance switch
			{
				< 0 => ROBOT_PATH_LENGTH + cmdDistance,
				  0 => ROBOT_PATH_LENGTH,
				  _ => cmdDistance
			};

			robotIndex = _robotPositions[command];
		}

		return distance;
	}

	public static int Part2()
	{
		int distance = 0;
		int robotIndex = 0;

		HashSet<char> seen = [.. ROBOT_PATH.Except(_program.Distinct())];

		char command = ROBOT_PATH[robotIndex];

		while (true) {
			distance += _program.Count(c => c == command) * ROBOT_PATH_LENGTH;

			_ = seen.Add(command);
			if (seen.Count == ROBOT_PATH_LENGTH) {
				break;
			}

			command = ROBOT_PATH
				.Where(seen.DoesNotContain)
				.Select(cmd => (Command: cmd, Distance: _robotPositions[cmd] - robotIndex))
				.OrderByDescending(c => c.Distance)
				.First()
				.Command;

			// subtract the distance offset because we are going to double count the first time that command appears in the program,
			// and we don't want to count the distance to get to that command again
			distance -= ROBOT_PATH_LENGTH - ((ROBOT_PATH_LENGTH + _robotPositions[command] - robotIndex) % ROBOT_PATH_LENGTH);

			robotIndex = _robotPositions[command];
		}

		return distance;
	}
}
