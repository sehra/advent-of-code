namespace AdventOfCode.Year2026;

[MemoryDiagnoser]
public class Day6Bench
{
	private string[] _input;

	[GlobalSetup]
	public void Setup()
	{
		_input = Program.GetEmbeddedInput(2026, 6).ToLines();
	}

	[Benchmark]
	public int Part1() => new Day6(_input).Part1();

	[Benchmark]
	public string Part2() => new Day6(_input).Part2();
}
