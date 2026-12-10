namespace AdventOfCode.Year2026;

[MemoryDiagnoser]
public class Day10Bench
{
	private string _input;

	[GlobalSetup]
	public void Setup()
	{
		_input = Program.GetEmbeddedInput(2026, 10);
	}

	[Benchmark]
	public long Part1() => new Day10(_input).Part1();

	[Benchmark]
	public long Part2() => new Day10(_input).Part2();
}
