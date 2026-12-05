using Utils;

var buttons = File.ReadAllText("input.txt")
	.Split(" ");

var buttonActions = buttons
	.Select(x => x.Trim('[', ']'))
	.Select(GetAction)
	.ToList();

var after3Presses = StateGenerator.GenerateAllValidStates(
	new State(0, 3),
	state => buttonActions.Select(a => state.Press(a)),
	state => state.AvailablePresses >= 0);

Console.WriteLine("1: " + after3Presses.Select(s => s.Value).Distinct().Sum());

var all4Digit = StateGenerator.GenerateAllValidStates(
	0L,
	value => buttonActions.Select(a => a(value)),
	value => value < 10000);

Console.WriteLine("2: " + all4Digit.Sum());

Func<long, long> GetAction(string button)
{
	long value1 = GetValueAt(button, 0) ?? GetValueAt(button, 1) ?? 0;
	return button switch
	{
		"oct" => (x) => long.Parse(Convert.ToString(x, 8)),
		"bksp" => (x) => x / 10,
		['*', _] => (x) => x * value1,
		['/', _] => (x) => x / value1,
		[_, '-', '>', _] => (x) => long.Parse(x.ToString().Replace(button[0], button[3])),
		_ => (x) => x * 10 + value1
	};
}

long? GetValueAt(string button, int pos) => long.TryParse(button[pos].ToString(), out var r) ? r : null;

record State(long Value, int AvailablePresses)
{
	internal State Press(Func<long, long> action)
	{
		return new State(action(Value), AvailablePresses - 1);
	}
}