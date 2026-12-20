using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace MRCheck.Core.Platform;

[SupportedOSPlatform("windows")]
public static class RegistryReader
{
	private static readonly RegistryView[] Views = new RegistryView[3]
	{
		RegistryView.Default,
		RegistryView.Registry64,
		RegistryView.Registry32
	};

	private static readonly IReadOnlyDictionary<string, object?> EmptyValues = new Dictionary<string, object>();

	public static object? ReadValue(RegistryHive hive, string subKey, string valueName)
	{
		RegistryView[] views = Views;
		foreach (RegistryView view in views)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, view);
				using RegistryKey registryKey2 = registryKey.OpenSubKey(subKey);
				object obj = registryKey2?.GetValue(valueName);
				if (obj != null)
				{
					return obj;
				}
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	public static string? ReadString(RegistryHive hive, string subKey, string valueName)
	{
		return ReadValue(hive, subKey, valueName) as string;
	}

	public static IReadOnlyDictionary<string, object?> ReadValues(RegistryHive hive, string subKey)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(subKey);
			if (registryKey2 == null)
			{
				return EmptyValues;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
			string[] valueNames = registryKey2.GetValueNames();
			foreach (string text in valueNames)
			{
				dictionary[text] = registryKey2.GetValue(text);
			}
			return dictionary;
		}
		catch (Exception)
		{
			return EmptyValues;
		}
	}

	public static IReadOnlyList<string> ReadSubKeyNames(RegistryHive hive, string subKey)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(subKey);
			return (registryKey2 == null) ? ((IReadOnlyList<string>)Array.Empty<string>()) : ((IReadOnlyList<string>)registryKey2.GetSubKeyNames());
		}
		catch (Exception)
		{
			return Array.Empty<string>();
		}
	}
}
