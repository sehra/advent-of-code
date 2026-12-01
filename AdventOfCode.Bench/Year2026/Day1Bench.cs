namespace AdventOfCode.Year2026;

[MemoryDiagnoser]
public class Day1Bench
{
	private int[] _input;

	[GlobalSetup]
	public void Setup()
	{
		_input = Program.GetEmbeddedInput(2026, 1).ToLines().ToInt32();
	}

	[Benchmark]
	public int Part1() => new Day1(_input).Part1();

	[Benchmark]
	public int Part2() => new Day1(_input).Part2();
}
