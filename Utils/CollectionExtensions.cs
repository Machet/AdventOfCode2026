namespace Utils;

public static class CollectionExtensions
{
	public static List<T> With<T>(this List<T> colection, T? element)
	{
		if (element != null)
		{
			colection.Add(element);
		}

		return colection;
	}
}
