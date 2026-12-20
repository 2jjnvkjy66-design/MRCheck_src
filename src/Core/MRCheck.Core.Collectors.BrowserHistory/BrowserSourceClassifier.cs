using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.BrowserHistory;

public static class BrowserSourceClassifier
{
	public static ClassifiedSource? Classify(string path, BrowserEngine engine, IReadOnlyList<BrowserSpec> catalog, IReadOnlyCollection<string> allowWebviewMarkers, IReadOnlyCollection<string> denyWebviewMarkers)
	{
		string lowerPath = Normalize(path);
		foreach (string denyWebviewMarker in denyWebviewMarkers)
		{
			if (Has(lowerPath, denyWebviewMarker))
			{
				return null;
			}
		}
		foreach (BrowserSpec item in catalog)
		{
			if (Has(lowerPath, item.PathMarker))
			{
				return new ClassifiedSource(item.Vendor, item.Kind, engine);
			}
		}
		foreach (string allowWebviewMarker in allowWebviewMarkers)
		{
			if (Has(lowerPath, allowWebviewMarker))
			{
				return new ClassifiedSource(VendorFromPath(path), "webview", engine);
			}
		}
		return null;
	}

	private static string Normalize(string path)
	{
		return path.Replace('/', '\\').ToLowerInvariant();
	}

	private static bool Has(string lowerPath, string marker)
	{
		string text = marker.Trim().Replace('/', '\\').ToLowerInvariant();
		if (text.Length > 0)
		{
			return lowerPath.Contains(text, StringComparison.Ordinal);
		}
		return false;
	}

	private static string VendorFromPath(string path)
	{
		string[] array = path.Replace('/', '\\').Split('\\', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length - 1; i++)
		{
			if (array[i].Equals("Local", StringComparison.OrdinalIgnoreCase) || array[i].Equals("Roaming", StringComparison.OrdinalIgnoreCase))
			{
				return array[i + 1];
			}
		}
		if (array.Length < 2)
		{
			return "webview";
		}
		return array[^2];
	}
}
