namespace AdventOfCode.Tests.Year2026;

[SupportTestOutput]
public partial class Tests_11_Sprawling_Warehouse
{
	const int DAY = 11;

	[Theory]
	[InlineData("""
		acc = acc + 48 if acc < 460
		acc = 1538 - acc
		acc = 2109 - acc if acc > 1055
		acc = acc + 513
		acc = acc + -8 if acc > 1554
		acc = 3937 - acc
		acc = 4773 - acc if acc > 2385
		acc = acc + 1 if acc > 2380
		acc = 4765 - acc if acc < 2382
		acc = acc + -1 if acc < 2384
		acc = 4769 - acc if acc < 2385
		acc = acc + -359
		""", 3545)]
	public void Part1(string input, long expected)
	{
		long result = SolveProblem(YEAR, DAY, PART1, input);
		result.ShouldBe(expected);
	}

	[Theory]
	[InlineData("""
		acc = acc + 48 if acc < 460
		acc = 1538 - acc
		acc = 2109 - acc if acc > 1055
		acc = acc + 513
		acc = acc + -8 if acc > 1554
		acc = 3937 - acc
		acc = 4773 - acc if acc > 2385
		acc = acc + 1 if acc > 2380
		acc = 4765 - acc if acc < 2382
		acc = acc + -1 if acc < 2384
		acc = 4769 - acc if acc < 2385
		acc = acc + -359
		""", 40)]
	public void Part2(string input, long expected)
	{
		ProblemResult result = SolveProblem(YEAR, DAY, PART2, input);
		if (result is long actual) {
			actual.ShouldBe(expected);
		} else {
			result.ToString().ShouldBe("");
		}
	}

	/*
	 * Possible routes a defined by the test data,
	 * and the output of the program is a list of all the possible starting values that lead
	 * to the final accumulator value of 2026.
	 *
	 * The program finds all the possible starting values by executing the instructions
	 * in reverse order and keeping track of all the unique accumulator values
	 * that can be reached at each step. The final result is the count of all the unique
	 * starting values that lead to the final accumulator value of 2026.
	 *

       Instruction Results:
	   Start:                                    => [412, 415, 416, 421, 422, 423, 424, 429, 430, 433, 438, 441, 442, 447, 448, 449, 450, 455, 456, 459, 460, 463, 464, 469, 470, 471, 472, 477, 478, 481, 486, 489, 490, 495, 496, 497, 498, 503, 504, 507]       InstrAdd: Acc = Acc + 48 if Acc < 460     => [460, 463, 464, 469, 470, 471, 472, 477, 478, 481, 486, 489, 490, 495, 496, 497, 498, 503, 504, 507]
       InstrSub: Acc = Acc - 1538                => [1031, 1034, 1035, 1040, 1041, 1042, 1043, 1048, 1049, 1052, 1057, 1060, 1061, 1066, 1067, 1068, 1069, 1074, 1075, 1078]
       InstrSub: Acc = Acc - 2109 if Acc > 1055  => [1031, 1034, 1035, 1040, 1041, 1042, 1043, 1048, 1049, 1052]
       InstrAdd: Acc = Acc + 513                 => [1544, 1547, 1548, 1553, 1554, 1555, 1556, 1561, 1562, 1565]
       InstrAdd: Acc = Acc + -8 if Acc > 1554    => [1544, 1547, 1548, 1553, 1554, 1557]
       InstrSub: Acc = Acc - 3937                => [2380, 2383, 2384, 2389, 2390, 2393]
       InstrSub: Acc = Acc - 4773 if Acc > 2385  => [2380, 2383, 2384]
       InstrAdd: Acc = Acc + 1 if Acc > 2380     => [2380, 2384, 2385]
       InstrSub: Acc = Acc - 4765 if Acc < 2382  => [2384, 2385]
       InstrAdd: Acc = Acc + -1 if Acc < 2384    => [2384, 2385]
       InstrSub: Acc = Acc - 4769 if Acc < 2385  => [2385]
       InstrAdd: Acc = Acc + -359                => [2026]

	   Acc        412 =>        460 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        460 =>       1078 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1078 =>       1031 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1031 =>       1544 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1544 =>       1544 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1544 =>       2393 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2393 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 412

       Acc        415 =>        463 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        463 =>       1075 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1075 =>       1034 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1034 =>       1547 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1547 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 415

       Acc        416 =>        464 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        464 =>       1074 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1074 =>       1035 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1035 =>       1548 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1548 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 416

       Acc        421 =>        469 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        469 =>       1069 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1069 =>       1040 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1040 =>       1553 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1553 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 421

       Acc        422 =>        470 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        470 =>       1068 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1068 =>       1041 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1041 =>       1554 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1554 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 422

       Acc        423 =>        471 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        471 =>       1067 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1067 =>       1042 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1042 =>       1555 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1555 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 423

       Acc        424 =>        472 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        472 =>       1066 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1066 =>       1043 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1043 =>       1556 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1556 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 424

       Acc        429 =>        477 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        477 =>       1061 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1061 =>       1048 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1048 =>       1561 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1561 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 429

       Acc        430 =>        478 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        478 =>       1060 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1060 =>       1049 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1049 =>       1562 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1562 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 430

       Acc        433 =>        481 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        481 =>       1057 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1057 =>       1052 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1052 =>       1565 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1565 =>       1557 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1557 =>       2380 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2380 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 433

       Acc        438 =>        486 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        486 =>       1052 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1052 =>       1052 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1052 =>       1565 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1565 =>       1557 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1557 =>       2380 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2380 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 438

       Acc        441 =>        489 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        489 =>       1049 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1049 =>       1049 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1049 =>       1562 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1562 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 441

       Acc        442 =>        490 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        490 =>       1048 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1048 =>       1048 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1048 =>       1561 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1561 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 442

       Acc        447 =>        495 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        495 =>       1043 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1043 =>       1043 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1043 =>       1556 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1556 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 447

       Acc        448 =>        496 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        496 =>       1042 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1042 =>       1042 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1042 =>       1555 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1555 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 448

       Acc        449 =>        497 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        497 =>       1041 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1041 =>       1041 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1041 =>       1554 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1554 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 449

       Acc        450 =>        498 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        498 =>       1040 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1040 =>       1040 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1040 =>       1553 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1553 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 450

       Acc        455 =>        503 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        503 =>       1035 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1035 =>       1035 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1035 =>       1548 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1548 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 455

       Acc        456 =>        504 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        504 =>       1034 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1034 =>       1034 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1034 =>       1547 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1547 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 456

       Acc        459 =>        507 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        507 =>       1031 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1031 =>       1031 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1031 =>       1544 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1544 =>       1544 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1544 =>       2393 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2393 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 459

       Acc        460 =>        460 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        460 =>       1078 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1078 =>       1031 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1031 =>       1544 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1544 =>       1544 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1544 =>       2393 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2393 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 460

       Acc        463 =>        463 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        463 =>       1075 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1075 =>       1034 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1034 =>       1547 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1547 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 463

       Acc        464 =>        464 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        464 =>       1074 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1074 =>       1035 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1035 =>       1548 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1548 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 464

       Acc        469 =>        469 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        469 =>       1069 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1069 =>       1040 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1040 =>       1553 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1553 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 469

       Acc        470 =>        470 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        470 =>       1068 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1068 =>       1041 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1041 =>       1554 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1554 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 470

       Acc        471 =>        471 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        471 =>       1067 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1067 =>       1042 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1042 =>       1555 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1555 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 471

       Acc        472 =>        472 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        472 =>       1066 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1066 =>       1043 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1043 =>       1556 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1556 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 472

       Acc        477 =>        477 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        477 =>       1061 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1061 =>       1048 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1048 =>       1561 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1561 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 477

       Acc        478 =>        478 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        478 =>       1060 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1060 =>       1049 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1049 =>       1562 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1562 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 478

       Acc        481 =>        481 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        481 =>       1057 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1057 =>       1052 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1052 =>       1565 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1565 =>       1557 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1557 =>       2380 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2380 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 481

       Acc        486 =>        486 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        486 =>       1052 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1052 =>       1052 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1052 =>       1565 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1565 =>       1557 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1557 =>       2380 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2380 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 486

       Acc        489 =>        489 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        489 =>       1049 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1049 =>       1049 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1049 =>       1562 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1562 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 489

       Acc        490 =>        490 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        490 =>       1048 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1048 =>       1048 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1048 =>       1561 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1561 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 490

       Acc        495 =>        495 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        495 =>       1043 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1043 =>       1043 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1043 =>       1556 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1556 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 495

       Acc        496 =>        496 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        496 =>       1042 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1042 =>       1042 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1042 =>       1555 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1555 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 496

       Acc        497 =>        497 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        497 =>       1041 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1041 =>       1041 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1041 =>       1554 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1554 =>       1554 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1554 =>       2383 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2383 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 497

       Acc        498 =>        498 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        498 =>       1040 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1040 =>       1040 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1040 =>       1553 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1553 =>       1553 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1553 =>       2384 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 498

       Acc        503 =>        503 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        503 =>       1035 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1035 =>       1035 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1035 =>       1548 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1548 =>       1548 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1548 =>       2389 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2389 =>       2384 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2384 =>       2385 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 503

       Acc        504 =>        504 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        504 =>       1034 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1034 =>       1034 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1034 =>       1547 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1547 =>       1547 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1547 =>       2390 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2390 =>       2383 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2383 =>       2384 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2384 =>       2384 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2384 =>       2384 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2384 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 504

       Acc        507 =>        507 - Instruction: InstrAdd: Acc = Acc + 48 if Acc < 460
       Acc        507 =>       1031 - Instruction: InstrSub: Acc = Acc - 1538
       Acc       1031 =>       1031 - Instruction: InstrSub: Acc = Acc - 2109 if Acc > 1055
       Acc       1031 =>       1544 - Instruction: InstrAdd: Acc = Acc + 513
       Acc       1544 =>       1544 - Instruction: InstrAdd: Acc = Acc + -8 if Acc > 1554
       Acc       1544 =>       2393 - Instruction: InstrSub: Acc = Acc - 3937
       Acc       2393 =>       2380 - Instruction: InstrSub: Acc = Acc - 4773 if Acc > 2385
       Acc       2380 =>       2380 - Instruction: InstrAdd: Acc = Acc + 1 if Acc > 2380
       Acc       2380 =>       2385 - Instruction: InstrSub: Acc = Acc - 4765 if Acc < 2382
       Acc       2385 =>       2385 - Instruction: InstrAdd: Acc = Acc + -1 if Acc < 2384
       Acc       2385 =>       2385 - Instruction: InstrSub: Acc = Acc - 4769 if Acc < 2385
       Acc       2385 =>       2026 - Instruction: InstrAdd: Acc = Acc + -359
       Found answer: 507

	 */
}
