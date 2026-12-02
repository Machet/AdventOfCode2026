var pattern = "roygbv";
var program = File.ReadAllText("input.txt");
var distance = RunProgram(program, pattern);

var fixedProgram = GetFurthestProgram(program, pattern);
var fixedDistance = RunProgram(fixedProgram, pattern);

Console.WriteLine("1: " + distance);
Console.WriteLine("2: " + fixedDistance);

static int RunProgram(string program, string pattern)
{
	return program
		.Select((c, i) => GetDistance(i > 0 ? program[i-1] : 'r', c, pattern))
		.Sum();
}

static int GetDistance(char start, char end, string pattern)
{
	int startPos = pattern.IndexOf(start);
	int endPos = pattern.IndexOf(end);
	return startPos < endPos
		? endPos - startPos
		: pattern.Length - startPos + endPos;
}

static string GetFurthestProgram(string program, string pattern)
{
	return new string(program.OrderByDescending(c => GetDistance('r', c, pattern)).ToArray());
}