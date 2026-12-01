using Utils;

var input = File.ReadAllLines("input.txt")
	.Select(int.Parse)
	.ToList();

var results = input.GroupBy(x => x)
	.OrderByDescending(g => g.Count())
	.Select(g => g.Key)
	.Take(3);

Console.WriteLine("1: " + results.Multiply());

var results2 = input.GroupBy(x => x)
	.OrderBy(g => g.Count())
	.Select(g => g.Key)
	.Take(3);

Console.WriteLine("1: " + results2.Multiply());