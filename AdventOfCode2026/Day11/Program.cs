using Utils;

var instructions = File.ReadAllLines("input.txt");

var toProcess = instructions.Select(ParseInstruction).ToList();
var result1 = CalculateValue(toProcess, 2026);
Console.WriteLine("1: " + result1);

var reverseToProcess = instructions.Select(ParseReversedInstruction).Reverse().ToList();
var result2 = CalculateValueReverse(reverseToProcess, 2026);
Console.WriteLine("2: " + result2.Sum(r => r.Length));

static long CalculateValue(List<Func<long, long>> instructions, long acc)
{
	foreach (var instruction in instructions)
	{
		acc = instruction(acc);
	}

	return acc;
}

List<UnboundedRange> CalculateValueReverse(List<Func<UnboundedRange, List<UnboundedRange>>> reverseToProcess, long result)
{
	var potentialValues = new List<UnboundedRange>() { new UnboundedRange(result, result) };
	var n = 0;
	foreach (var instruction in reverseToProcess)
	{
		n++;
		potentialValues = UnboundedRange.MergeAll(potentialValues.SelectMany(v => instruction(v))).ToList();
	}

	return potentialValues;
}

static Func<long, long> ParseInstruction(string text)
{
	var parts = text.Replace("acc = ", string.Empty).Split(" if ");
	var cal = ParseCalculation(parts[0]);
	return parts.Length > 1 ?
		ParseIf(cal, parts[1])
		: cal;
}

static Func<long, long> ParseCalculation(string text)
{
	var parts = text.Split(" ");
	var operation = parts[1];
	var p1 = parts[0];
	var p2 = parts[2];
	var value = p1 == "acc" ? long.Parse(p2) : long.Parse(p1);

	if (operation == "+")
	{
		return (long x) => x + value;
	}

	return p1 == "acc"
		? (long x) => x - value
		: (long x) => value - x;
}

static Func<long, long> ParseIf(Func<long, long> cal, string text)
{
	var parts = text.Split(" ");
	var operation = parts[1];
	var p1 = parts[0];
	var p2 = long.Parse(parts[2]);

	return operation == ">"
		? (long x) => x > p2 ? cal(x) : x
		: (long x) => x < p2 ? cal(x) : x;
}

static Func<UnboundedRange, List<UnboundedRange>> ParseReversedInstruction(string text)
{
	var parts = text.Replace("acc = ", string.Empty).Split(" if ");
	var cal = ParseReversedCalculation(parts[0]);
	return parts.Length > 1 ?
		ParseReversedIf(cal, parts[1])
		: (UnboundedRange x) => [cal(x)];
}

static Func<UnboundedRange, UnboundedRange> ParseReversedCalculation(string text)
{
	var parts = text.Split(" ");
	var operation = parts[1];
	var p1 = parts[0];
	var p2 = parts[2];
	var value = p1 == "acc" ? long.Parse(p2) : long.Parse(p1);

	if (operation == "+")
	{
		return (UnboundedRange x) => x - value;
	}

	return p1 == "acc"
		? (UnboundedRange x) => x + value
		: (UnboundedRange x) => -x + value;
}

static Func<UnboundedRange, List<UnboundedRange>> ParseReversedIf(Func<UnboundedRange, UnboundedRange> cal, string text)
{
	var parts = text.Split(" ");
	var operation = parts[1];
	var p1 = parts[0];
	var p2 = long.Parse(parts[2]);

	var applyTo = operation == ">"
		? new UnboundedRange(p2 + 1, null)
		: new UnboundedRange(null, p2 - 1);

	var notApplyTo = operation == ">"
		? new UnboundedRange(null, p2)
		: new UnboundedRange(p2, null);

	return x =>
	{
		var result = new List<UnboundedRange>();
		var passingThrough = x.CommonPart(notApplyTo);
		var result2 = cal(x).CommonPart(applyTo);
		return result.With(passingThrough).With(result2);
	};
}