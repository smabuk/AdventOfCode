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
			int cmd_distance = robotPositions[command] - robotIndex;
			if (cmd_distance < 0) {
				cmd_distance = ROBOT_PATH_LENGTH + cmd_distance;
			} else if (cmd_distance == 0) {
				cmd_distance = ROBOT_PATH_LENGTH;
			}

			distance += cmd_distance;
			robotIndex = robotPositions[command];
		}

		return distance;
	}

	public static string Part2() => NO_SOLUTION_WRITTEN_MESSAGE;

}
