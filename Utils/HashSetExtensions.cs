namespace Utils;

public static class HashSetExtensions
{
	public static HashSet<T> AddRange<T>(this HashSet<T> set, IEnumerable<T> items)
	{
		foreach (var item in items)
		{
			set.Add(item);
		}

		return set;
	}

	public static HashSet<T> RemoveRange<T>(this HashSet<T> set, IEnumerable<T> items)
	{
		foreach (var item in items)
		{
			set.Remove(item);
		}

		return set;
	}

	public static HashSet<T> Difference<T>(this IEnumerable<T> source, IReadOnlySet<T> toExclude)
	{
		var result = new HashSet<T>();
		foreach (var item in source)
		{
			if (!toExclude.Contains(item)) result.Add(item);
		}

		return result;
	}
}
