namespace Utils;

public class StateGenerator
{
	public static IEnumerable<T> GenerateAllValidStates<T>(T initial, Func<T, IEnumerable<T>> getNext, Func<T, bool> isValid)
	{
		var states = new HashSet<T>();
		var toProcess = new Queue<T>([initial]);
		while (toProcess.Count > 0)
		{
			var state = toProcess.Dequeue();

			foreach (var newState in getNext(state))
			{
				if (states.Add(newState) && isValid(newState))
				{
					yield return newState;
					toProcess.Enqueue(newState);
				}
			}
		}
	}
}
