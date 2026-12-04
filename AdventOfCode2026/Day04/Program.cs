var barcodes = File.ReadAllLines("input.txt");

var totalLength = barcodes.Select(GetMinPrintingLength).Sum();
Console.WriteLine("1: " + totalLength);

var megaCode = string.Join("", barcodes);
var megaLength = GetMinPrintingLength(megaCode);
Console.WriteLine("2: " + megaLength);


static int GetMinPrintingLength(string barcode)
{
	var charCounts = barcode.Where(c => c != '?').Distinct().Count();
	if (charCounts <= 1)
	{
		return 1;
	}

	for (int estimatedLength = charCounts; estimatedLength < barcode.Length; estimatedLength++)
	{
		if (MayBeReprintedIn(barcode, estimatedLength))
		{
			return estimatedLength;
		}
	}

	return barcode.Length;
}

static bool MayBeReprintedIn(string barcode, int estimatedLength)
{
	for (int pos = 0; pos < estimatedLength; pos++)
	{
		if (!HasRepeatingColor(barcode, pos, estimatedLength))
		{
			return false;
		}
	}

	return true;
}

static bool HasRepeatingColor(string barcode, int pos, int length)
{
	char? color = null;

	for (int i = pos; i < barcode.Length; i += length)
	{
		var probe = barcode[i];
		if (probe == '?')
		{
			continue;
		}

		color ??= probe;

		if (color != probe)
		{
			return false;
		}
	}

	return true;
}