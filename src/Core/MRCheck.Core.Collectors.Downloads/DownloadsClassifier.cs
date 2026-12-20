using System;
using System.Collections.Generic;
using System.IO;

namespace MRCheck.Core.Collectors.Downloads;

public static class DownloadsClassifier
{
	private static readonly HashSet<string> SignatureEligible = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"exe", "dll", "sys", "msi", "msix", "appx", "appxbundle", "scr", "com", "cpl",
		"ocx", "efi"
	};

	private static readonly HashSet<string> ImageExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"jpg", "jpeg", "png", "gif", "webp", "bmp", "ico", "svg", "heic", "heif",
		"tiff", "tif"
	};

	private static readonly HashSet<string> MediaExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"mp4", "mkv", "mov", "avi", "webm", "wmv", "flv", "m4v", "mp3", "wav",
		"m4a", "flac", "ogg", "aac", "wma", "opus"
	};

	private static readonly HashSet<string> DocumentExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"pdf", "doc", "docx", "xls", "xlsx", "ppt", "pptx", "txt", "rtf", "csv",
		"md", "odt", "ods", "odp", "json", "yaml", "yml", "xml", "html", "htm",
		"log", "epub", "djvu"
	};

	public static string NormalizeExtension(string fileName)
	{
		string extension = Path.GetExtension(fileName);
		if (string.IsNullOrEmpty(extension))
		{
			return "";
		}
		return extension.TrimStart('.').ToLowerInvariant();
	}

	public static bool IsShown(string fileName, IReadOnlyCollection<string> shownExtensions)
	{
		if (shownExtensions.Count == 0)
		{
			return true;
		}
		string text = NormalizeExtension(fileName);
		foreach (string shownExtension in shownExtensions)
		{
			if (text.Equals(shownExtension.TrimStart('.'), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSignatureEligible(string fileName)
	{
		return SignatureEligible.Contains(NormalizeExtension(fileName));
	}

	public static string Category(string fileName)
	{
		string item = NormalizeExtension(fileName);
		if (ImageExts.Contains(item))
		{
			return "image";
		}
		if (MediaExts.Contains(item))
		{
			return "media";
		}
		if (DocumentExts.Contains(item))
		{
			return "document";
		}
		return "other";
	}
}
