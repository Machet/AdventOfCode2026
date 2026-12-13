namespace Utils;

public record LongRange(long start, long end)
{
	public long Length => end - start + 1;

	public bool Contains(long number) => start <= number && number <= end;
	public bool Contains(LongRange other) => start <= other.start && other.end <= end;
	public bool Overlaps(LongRange other) => start <= other.end && other.start <= end;
	public bool IsAdjacent(LongRange other) => end + 1 == other.start || other.end + 1 == start;

	public IEnumerable<LongRange> Merge(LongRange other)
	{
		if (!Overlaps(other) && !IsAdjacent(other))
		{
			yield return this;
			yield return other;
			yield break;
		}

		var newStart = Math.Min(start, other.start);
		var newEnd = Math.Max(end, other.end);
		yield return new LongRange(newStart, newEnd);
	}
}

public record UnboundedRange(long? Start, long? End)
{
	public long? Length => Start.HasValue && End.HasValue ? End - Start + 1 : null;

	public bool Contains(long number) => StartIsLower(number) && EndIsHigher(number);

	public bool Contains(UnboundedRange other)
		=> (!Start.HasValue || (other.Start.HasValue && StartIsLower(other.Start.Value)))
		&& (!End.HasValue || (other.End.HasValue && EndIsHigher(other.End.Value)));

	public bool Overlaps(UnboundedRange other)
		=> (!other.End.HasValue || StartIsLower(other.End.Value))
		&& (!other.Start.HasValue || EndIsHigher(other.Start.Value));

	public bool IsAdjacent(UnboundedRange other)
		=> (End < long.MaxValue && End + 1 == other.Start)
		|| (other.End < long.MaxValue && other.End + 1 == Start);

	public UnboundedRange? CommonPart(UnboundedRange other)
	{
		if (!Overlaps(other))
		{
			return null;
		}

		var newStart = !Start.HasValue || !other.Start.HasValue
			? (Start ?? other.Start)
			: Math.Max(Start.Value, other.Start.Value);

		var newEnd = !End.HasValue || !other.End.HasValue
			? (End ?? other.End)
			: Math.Min(End.Value, other.End.Value);

		return new UnboundedRange(newStart, newEnd);
	}

	public IEnumerable<UnboundedRange> Merge(UnboundedRange other)
	{
		if (!Overlaps(other) && !IsAdjacent(other))
		{
			var thisFirst = other.Start.HasValue && StartIsLower(other.Start.Value);
			yield return thisFirst ? this : other;
			yield return thisFirst ? other : this;
			yield break;
		}

		var newStart = Start.HasValue && other.Start.HasValue ? Math.Min(Start.Value, other.Start.Value) : default(long?);
		var newEnd = End.HasValue && other.End.HasValue ? Math.Max(End.Value, other.End.Value) : default(long?);
		yield return new UnboundedRange(newStart, newEnd);
	}

	public static UnboundedRange operator +(UnboundedRange r, long v) => checked(new UnboundedRange(r.Start + v, r.End + v));
	public static UnboundedRange operator -(UnboundedRange r, long v) => checked(new UnboundedRange(r.Start - v, r.End - v));
	public static UnboundedRange operator -(UnboundedRange r) => new UnboundedRange(-r.End, -r.Start);

	private bool StartIsLower(long number)
	{
		return !Start.HasValue || Start <= number;
	}

	private bool EndIsHigher(long number)
	{
		return !End.HasValue || number <= End;
	}

	public static IEnumerable<UnboundedRange> MergeAll(IEnumerable<UnboundedRange> values)
	{
		var ordered = values.OrderBy(v => v.Start);
		UnboundedRange? toCompare = null;
		foreach (var val in ordered)
		{
			if (toCompare == null)
			{
				toCompare = val;
				continue;
			}

			var mergeResult = toCompare.Merge(val).ToList();
			if (mergeResult.Count == 2)
			{
				yield return mergeResult[0];
				toCompare = mergeResult[1];
			}
			else
			{
				toCompare = mergeResult[0];
			}
		}

		if (toCompare != null) yield return toCompare;
	}
}