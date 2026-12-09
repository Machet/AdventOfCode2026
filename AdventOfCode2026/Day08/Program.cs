using System.Text;
var input = File.ReadAllLines("input.txt");

var seed = input[0].Split(":")[1].Trim();
var passwordStart = int.Parse(input[1].Split(":")[1]);
var passwordLength = int.Parse(input[2].Split(":")[1]);

string password = GenerateAndGetPart(seed, passwordStart, passwordLength);
Console.WriteLine("1: " + password);

var superLong = passwordStart + 100000000000000 - 1;
var newPass = Enumerable.Range(0, passwordLength)
	.Select(x => CharAt(superLong + x, seed))
	.ToArray();

Console.WriteLine("2: " + new string(newPass));


static string GenerateAndGetPart(string seed, int passwordStart, int passwordLength)
{
	var s = new StringBuilder(seed);
	var n = 1;
	while (s.Length < passwordStart + passwordLength)
	{
		var next = GetNext(s, n);
		s.Append(next);
		n++;
	}
	var password = s.ToString(passwordStart - 1, passwordLength);
	return password;
}

static string GetNext(StringBuilder password, int n)
{
	var part = password.ToString(n - 1, n);
	return new string(part.Reverse().ToArray());
}


// a(n) = n*(n+1)/2 + seed.length
// n * (n+1)= (a(n) - seed.length) * 2
static char CharAt(long pos, string seed)
{
	if (pos < seed.Length)
	{
		return seed[(int)pos];
	}

	var iteration = FindIteration(pos, seed);
	var iEnd = CalculateLengthAfterIteration(seed, iteration);
	var iStart = iEnd - iteration + 1;
	var iPos = pos - iStart;
	var sourceStart = iteration - 1;
	var sourceEnd = sourceStart + iteration;
	var sourcePos = sourceEnd - iPos - 1;
	return CharAt(sourcePos, seed);
}

static long FindIteration(long pos, string seed)
{
	if (pos < seed.Length)
	{
		return 0;
	}

	var value = (pos - seed.Length + 1) * 2;
	long candidate = (long)Math.Sqrt(value);
	var end = CalculateLengthAfterIteration(seed, candidate);
	var start = end - candidate;

	while (start < pos)
	{
		candidate++;
		end = CalculateLengthAfterIteration(seed, candidate);
		start = end - candidate;
	}

	while (start >= pos)
	{
		candidate--;
		end = CalculateLengthAfterIteration(seed, candidate);
		start = end - candidate;
	}

	return candidate;
}

static long CalculateLengthAfterIteration(string seed, long iteration)
{
	if (iteration <= 0) return 0;
	return (iteration * (iteration + 1)) / 2 + seed.Length - 1;
}

