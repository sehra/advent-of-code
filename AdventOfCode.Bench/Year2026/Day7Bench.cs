namespace AdventOfCode.Year2026;

[MemoryDiagnoser]
public class Day7Bench
{
	private string[] _input;

	[GlobalSetup]
	public void Setup()
	{
		_input = Program.GetEmbeddedInput(2026, 7).ToLines();
	}

	[Benchmark]
	public string Part1() => new Day7(_input).Part1();

	[Benchmark]
	public string Part2() => new Day7(_input).Part2();
}
