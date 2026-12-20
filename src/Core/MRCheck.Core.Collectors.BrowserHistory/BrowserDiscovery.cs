using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;

namespace MRCheck.Core.Collectors.BrowserHistory;

[SupportedOSPlatform("windows")]
public sealed class BrowserDiscovery
{
	private static readonly byte[] SqliteMagic = Encoding.ASCII.GetBytes("SQLite format 3\0");

	private const string ChromiumDb = "History";

	private const string FirefoxDb = "places.sqlite";

	private readonly IReadOnlyList<BrowserSpec> _catalog;

	private readonly IReadOnlyCollection<string> _allowMarkers;

	private readonly IReadOnlyCollection<string> _denyMarkers;

	private readonly int _maxDepth;

	private readonly int _budgetMs;

	public BrowserDiscovery(IReadOnlyList<BrowserSpec> catalog, IReadOnlyCollection<string> allowMarkers, IReadOnlyCollection<string> denyMarkers, int maxDepth, int budgetMs)
	{
		_catalog = catalog;
		_allowMarkers = allowMarkers;
		_denyMarkers = denyMarkers;
		_maxDepth = maxDepth;
		_budgetMs = budgetMs;
	}

	public DiscoveryResult Find(string? localAppData, string? roaming, string? steamPath, IReadOnlyList<string> scanRoots)
	{
		List<DiscoveredDb> list = new List<DiscoveredDb>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (BrowserSpec item in _catalog)
		{
			string text = ResolveBase(item.Base, localAppData, roaming, steamPath);
			if (text == null)
			{
				continue;
			}
			string text2 = Path.Combine(text, item.RelativeDir);
			if (!SafeDirExists(text2))
			{
				continue;
			}
			foreach (var (text3, profile) in ExpandProfiles(item, text2))
			{
				if (hashSet.Add(NormPath(text3)) && IsSqlite(text3))
				{
					list.Add(new DiscoveredDb(item.Vendor, profile, item.Kind, item.Engine, text3));
				}
			}
		}
		int dirsVisited = 0;
		bool budgetExhausted = false;
		if (list.Count == 0 && _budgetMs > 0 && _maxDepth > 0)
		{
			Stopwatch sw = Stopwatch.StartNew();
			foreach (string scanRoot in scanRoots)
			{
				string text4 = ResolveBase(ParseBase(scanRoot), localAppData, roaming, steamPath);
				if (text4 != null && SafeDirExists(text4))
				{
					Recurse(text4, 0, sw, hashSet, list, ref dirsVisited, ref budgetExhausted);
					if (budgetExhausted)
					{
						break;
					}
				}
			}
		}
		return new DiscoveryResult(list, dirsVisited, budgetExhausted);
	}

	private static IEnumerable<(string DbPath, string Profile)> ExpandProfiles(BrowserSpec spec, string vendorRoot)
	{
		switch (spec.Layout)
		{
		case ProfileLayout.FirefoxProfilesIni:
			foreach (var item2 in FirefoxProfiles(vendorRoot))
			{
				yield return item2;
			}
			break;
		case ProfileLayout.ChromiumUserData:
		case ProfileLayout.SingleDir:
			foreach (string item3 in FindFiles(vendorRoot, "History", 2))
			{
				string directoryName = Path.GetDirectoryName(item3);
				string item = (string.Equals(NormPath(directoryName), NormPath(vendorRoot), StringComparison.OrdinalIgnoreCase) ? new DirectoryInfo(vendorRoot).Name : new DirectoryInfo(directoryName).Name);
				yield return (DbPath: item3, Profile: item);
			}
			break;
		}
	}

	private static IEnumerable<(string DbPath, string Profile)> FirefoxProfiles(string firefoxRoot)
	{
		string text = Path.Combine(firefoxRoot, "profiles.ini");
		if (!SafeFileExists(text))
		{
			yield break;
		}
		string[] source;
		try
		{
			source = File.ReadAllLines(text);
		}
		catch
		{
			yield break;
		}
		string text2 = null;
		string text3 = null;
		bool flag = true;
		bool flag2 = false;
		foreach (string item in source.Append("[]"))
		{
			string line = item.Trim();
			if (line.StartsWith('['))
			{
				if (flag2 && text2 != null)
				{
					string text4 = (flag ? Path.Combine(firefoxRoot, text2.Replace('/', '\\')) : text2);
					string text5 = Path.Combine(text4, "places.sqlite");
					if (SafeFileExists(text5))
					{
						yield return (DbPath: text5, Profile: text3 ?? new DirectoryInfo(text4).Name);
					}
				}
				flag2 = line.StartsWith("[Profile", StringComparison.OrdinalIgnoreCase);
				text2 = (text3 = null);
				flag = true;
			}
			else
			{
				if (!flag2)
				{
					continue;
				}
				int num = line.IndexOf('=');
				if (num > 0)
				{
					string text6 = line.Substring(0, num).Trim();
					string text7 = line;
					int num2 = num + 1;
					string text8 = text7.Substring(num2, text7.Length - num2).Trim();
					if (text6.Equals("Path", StringComparison.OrdinalIgnoreCase))
					{
						text2 = text8;
					}
					else if (text6.Equals("Name", StringComparison.OrdinalIgnoreCase))
					{
						text3 = text8;
					}
					else if (text6.Equals("IsRelative", StringComparison.OrdinalIgnoreCase))
					{
						flag = text8 != "0";
					}
				}
			}
		}
	}

	private void Recurse(string dir, int depth, Stopwatch sw, HashSet<string> seen, List<DiscoveredDb> found, ref int dirsVisited, ref bool budgetExhausted)
	{
		if (sw.ElapsedMilliseconds > _budgetMs)
		{
			budgetExhausted = true;
		}
		else
		{
			if (depth > _maxDepth)
			{
				return;
			}
			dirsVisited++;
			try
			{
				foreach (string item in Directory.EnumerateFiles(dir))
				{
					string fileName = Path.GetFileName(item);
					BrowserEngine? browserEngine = (fileName.Equals("History", StringComparison.OrdinalIgnoreCase) ? new BrowserEngine?(BrowserEngine.Chromium) : (fileName.Equals("places.sqlite", StringComparison.OrdinalIgnoreCase) ? new BrowserEngine?(BrowserEngine.Firefox) : null));
					if (!browserEngine.HasValue)
					{
						continue;
					}
					BrowserEngine valueOrDefault = browserEngine.GetValueOrDefault();
					if (!seen.Contains(NormPath(item)) && IsSqlite(item))
					{
						ClassifiedSource classifiedSource = BrowserSourceClassifier.Classify(item, valueOrDefault, _catalog, _allowMarkers, _denyMarkers);
						if ((object)classifiedSource != null)
						{
							seen.Add(NormPath(item));
							string name = new DirectoryInfo(Path.GetDirectoryName(item)).Name;
							found.Add(new DiscoveredDb(classifiedSource.Vendor, name, classifiedSource.Kind, classifiedSource.Engine, item));
						}
					}
				}
			}
			catch
			{
			}
			if (depth == _maxDepth)
			{
				return;
			}
			IEnumerable<string> enumerable;
			try
			{
				enumerable = Directory.EnumerateDirectories(dir);
			}
			catch
			{
				return;
			}
			foreach (string item2 in enumerable)
			{
				if (sw.ElapsedMilliseconds > _budgetMs)
				{
					budgetExhausted = true;
					break;
				}
				try
				{
					if ((new DirectoryInfo(item2).Attributes & FileAttributes.ReparsePoint) != 0)
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				Recurse(item2, depth + 1, sw, seen, found, ref dirsVisited, ref budgetExhausted);
				if (budgetExhausted)
				{
					break;
				}
			}
		}
	}

	public static bool IsSqlite(string path)
	{
		try
		{
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			byte[] array = new byte[16];
			if (fileStream.Read(array, 0, 16) < 16)
			{
				return false;
			}
			for (int i = 0; i < 16; i++)
			{
				if (array[i] != SqliteMagic[i])
				{
					return false;
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static IEnumerable<string> FindFiles(string root, string fileName, int maxDepth)
	{
		Stack<(string Dir, int Depth)> stack = new Stack<(string, int)>();
		stack.Push((root, 0));
		while (stack.Count > 0)
		{
			var (dir, depth) = stack.Pop();
			string[] array;
			try
			{
				array = Directory.GetFiles(dir, fileName);
			}
			catch
			{
				array = Array.Empty<string>();
			}
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				yield return array2[i];
			}
			if (depth >= maxDepth)
			{
				continue;
			}
			IEnumerable<string> enumerable;
			try
			{
				enumerable = Directory.EnumerateDirectories(dir);
			}
			catch
			{
				continue;
			}
			foreach (string item in enumerable)
			{
				try
				{
					if ((new DirectoryInfo(item).Attributes & FileAttributes.ReparsePoint) != 0)
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				stack.Push((item, depth + 1));
			}
		}
	}

	private static string? ResolveBase(BrowserBase? b, string? localAppData, string? roaming, string? steamPath)
	{
		return b switch
		{
			BrowserBase.LocalAppData => localAppData, 
			BrowserBase.Roaming => roaming, 
			BrowserBase.Steam => steamPath, 
			_ => null, 
		};
	}

	private static BrowserBase? ParseBase(string name)
	{
		switch (name.Trim().ToLowerInvariant())
		{
		case "localappdata":
		case "local":
			return BrowserBase.LocalAppData;
		case "appdata":
		case "roaming":
			return BrowserBase.Roaming;
		case "steam":
			return BrowserBase.Steam;
		default:
			return null;
		}
	}

	private static string NormPath(string p)
	{
		try
		{
			return Path.GetFullPath(p).TrimEnd('\\');
		}
		catch
		{
			return p;
		}
	}

	private static bool SafeDirExists(string p)
	{
		try
		{
			return Directory.Exists(p);
		}
		catch
		{
			return false;
		}
	}

	private static bool SafeFileExists(string p)
	{
		try
		{
			return File.Exists(p);
		}
		catch
		{
			return false;
		}
	}
}
