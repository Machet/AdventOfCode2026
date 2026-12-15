using System.Collections.Immutable;

namespace Utils;

public class StateSearch
{
	public interface SearchState<T>
	{
		T Key { get; }
		long Length { get; }
		long ScoreHeuristic { get; }
		bool IsFinal { get; }
		long EstimatedLength => Length + ScoreHeuristic;

		IEnumerable<SearchState<T>> GetNextStates();
	}

	public static List<S> FindBestPaths<S, SK>(S initialState) where S : SearchState<SK>
	{
		var queue = new PriorityQueue<S, long>();
		queue.Enqueue(initialState, 0);

		var lowest = long.MaxValue;
		var bestScores = new Dictionary<SK, long>();
		var bestStates = new List<S>();

		while (queue.Count > 0)
		{
			var state = queue.Dequeue();
			if (state.IsFinal)
			{
				lowest = Math.Min(lowest, state.Length);
				bestStates.Add(state);
				continue;
			}

			var currentBest = bestScores.GetValueOrDefault(state.Key, long.MaxValue);

			if (state.Length >= currentBest || state.Length + state.ScoreHeuristic > lowest)
			{
				continue;
			}

			bestScores[state.Key] = state.Length;

			foreach (var nextState in state.GetNextStates())
			{
				queue.Enqueue((S)nextState, state.ScoreHeuristic);
			}
		}

		return bestStates.Where(s => s.Length == lowest).ToList();
	}

	public static S? FindBestPath<S, SK>(S initialState) where S : class, SearchState<SK>
	where SK : notnull
	{
		var queue = new PriorityQueue<S, long>();
		var bestLengths = new Dictionary<SK, long>();

		queue.Enqueue(initialState, initialState.EstimatedLength);
		bestLengths[initialState.Key] = initialState.Length;

		while (queue.Count > 0)
		{
			var state = queue.Dequeue();

			if (state.IsFinal)
				return state;

			if (bestLengths.TryGetValue(state.Key, out var best) && state.Length > best)
				continue;

			foreach (var nextState in state.GetNextStates())
			{
				var nextKey = nextState.Key;
				if (!bestLengths.TryGetValue(nextKey, out var knownLength) || nextState.Length < knownLength)
				{
					bestLengths[nextKey] = nextState.Length;
					queue.Enqueue((S)nextState, nextState.EstimatedLength);
				}
			}
		}

		return null;
	}
}
