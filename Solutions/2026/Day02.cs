namespace AdventOfCode.Solutions._2026;

/// <summary>
/// Day 02: Fulminating Farmland https://adventofcode.com/ Samples and examples and tests
/// </summary>
[Description("Fulminating Farmland")]
[GenerateVisualiser]
public partial class Day02
{

	const string ROBOT_PATH = "roygbv";

	public static int Part1(string[] input)
	{
		int ROBOT_PATH_LENGTH = ROBOT_PATH.Length;

		Dictionary<char, int> robotPositions = ROBOT_PATH.Index().ToDictionary(c => c.Item, c => c.Index);

		string program = input[0];
		int distance = 0;
		int robotIndex = 0;

		foreach (char command in program) {
			int cmdDistance = robotPositions[command] - robotIndex;
			if (cmdDistance < 0) {
				cmdDistance = ROBOT_PATH_LENGTH + cmdDistance;
			} else if (cmdDistance == 0) {
				cmdDistance = ROBOT_PATH_LENGTH;
			}

			distance += cmdDistance;
			robotIndex = robotPositions[command];
		}

		return distance;
	}

	public static int Part2(string[] input)
	{
		int ROBOT_PATH_LENGTH = ROBOT_PATH.Length;

		Dictionary<char, int> robotPositions = ROBOT_PATH.Index().ToDictionary(c => c.Item, c => c.Index);

		string program = input[0];
		int distance = 0;
		int robotIndex = 0;

		HashSet<char> seen = [.. ROBOT_PATH.Except(program.Distinct())];

		char command = ROBOT_PATH[robotIndex];

		while (seen.Count < ROBOT_PATH_LENGTH) {
			distance += program.Count(c => c == command) * ROBOT_PATH_LENGTH;
			program = program.Replace(command.ToString(), "");

			_ = seen.Add(command);

			char[] unseenCommands = [.. ROBOT_PATH.ToCharArray().Where(c => !seen.Contains(c))];

			if (unseenCommands.Length == 0) {
				break;
			}

			(command, int offset) = unseenCommands
				.Select(uc => (NextCommand: uc, DistanceOffset: robotPositions[uc] - robotIndex))
				.OrderByDescending(c => c.DistanceOffset)
				.First();

			// subtract the distance offset because we are going to count the number of times that command appears in the program,
			// and we don't want to count the distance to get to that command again
			int distanceOffset = ROBOT_PATH_LENGTH - ((ROBOT_PATH_LENGTH + robotPositions[command] - robotIndex) % ROBOT_PATH_LENGTH);
			distance -= distanceOffset;

			robotIndex = robotPositions[command];
		}

		return distance;
	}
}
