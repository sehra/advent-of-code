namespace AdventOfCode.Year2026;

[MemoryDiagnoser]
public class Day8Bench
{
	private string[] _input;

	[GlobalSetup]
	public void Setup()
	{
		_input = Program.GetEmbeddedInput(2026, 8).ToLines();
	}

	[Benchmark]
	public string Part1() => new Day8(_input).Part1();

	[Benchmark]
	public string Part2() => new Day8(_input).Part2();
}
