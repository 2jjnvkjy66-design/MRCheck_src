using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Core.Platform;
using Microsoft.Win32;

namespace MRCheck.Core.Collectors.Windows;

[SupportedOSPlatform("windows")]
public sealed class WindowsInfoCollector : IArtifactCollector
{
	private const string CurrentVersion = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion";

	private const string Setup = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Setup";

	private const string PrefetchParams = "SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management\\PrefetchParameters";

	public string TaskId => "windows";

	public object Collect(CollectionContext context)
	{
		try
		{
			DateTimeOffset? windowsInstallDate = null;
			if (TryToLong(RegistryReader.ReadValue(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", "InstallDate"), out var result))
			{
				windowsInstallDate = WindowsTimestamps.FromRegistryValue(result);
			}
			if (!windowsInstallDate.HasValue && TryToLong(RegistryReader.ReadValue(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", "InstallTime"), out var result2))
			{
				windowsInstallDate = WindowsTimestamps.FromRegistryValue(result2);
			}
			int? obj;
			if (windowsInstallDate.HasValue)
			{
				DateTimeOffset valueOrDefault = windowsInstallDate.GetValueOrDefault();
				obj = (int)(DateTimeOffset.UtcNow - valueOrDefault).TotalDays;
			}
			else
			{
				obj = null;
			}
			int? windowsAgeDays = obj;
			string productName = RegistryReader.ReadString(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", "ProductName");
			string build = RegistryReader.ReadString(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", "CurrentBuild");
			string homeDir = context.HomeDir;
			Timestamps timestamps = FileTimestamps.Of(homeDir);
			Timestamps timestamps2 = FileTimestamps.Of("C:\\");
			int? prefetchEnabledValue = null;
			if (TryToInt(RegistryReader.ReadValue(RegistryHive.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management\\PrefetchParameters", "EnablePrefetcher"), out var result3))
			{
				prefetchEnabledValue = result3;
			}
			return new WindowsInfoResult
			{
				WindowsInstallDate = windowsInstallDate,
				WindowsAgeDays = windowsAgeDays,
				ProductName = productName,
				Build = build,
				UserProfile = homeDir,
				UserProfileCreated = timestamps.Created,
				VolumeCCreated = timestamps2.Created,
				SourceOsBuilds = CollectSourceOsBuilds(),
				PrefetchEnabledValue = prefetchEnabledValue
			};
		}
		catch (Exception ex)
		{
			return new WindowsInfoResult
			{
				Error = ex.Message
			};
		}
	}

	private static List<SourceOsEntry> CollectSourceOsBuilds()
	{
		List<(string, IReadOnlyDictionary<string, object>)> list = new List<(string, IReadOnlyDictionary<string, object>)>();
		foreach (string item in RegistryReader.ReadSubKeyNames(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Setup"))
		{
			list.Add((item, RegistryReader.ReadValues(RegistryHive.LocalMachine, "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Setup\\" + item)));
		}
		return BuildSourceOsBuilds(list);
	}

	public static List<SourceOsEntry> BuildSourceOsBuilds(IEnumerable<(string Name, IReadOnlyDictionary<string, object?> Values)> subKeys)
	{
		List<SourceOsEntry> list = new List<SourceOsEntry>();
		foreach (var (text, readOnlyDictionary) in subKeys)
		{
			if (text.StartsWith("Source OS", StringComparison.OrdinalIgnoreCase))
			{
				DateTimeOffset? installDate = null;
				if (readOnlyDictionary.TryGetValue("InstallDate", out var value) && TryToLong(value, out var result))
				{
					installDate = WindowsTimestamps.FromRegistryValue(result);
				}
				list.Add(new SourceOsEntry
				{
					KeyName = text,
					ProductName = Get(readOnlyDictionary, "ProductName"),
					Build = (Get(readOnlyDictionary, "CurrentBuildNumber") ?? Get(readOnlyDictionary, "CurrentBuild")),
					DisplayVersion = (Get(readOnlyDictionary, "DisplayVersion") ?? Get(readOnlyDictionary, "ReleaseId")),
					InstallDate = installDate
				});
			}
		}
		return list;
	}

	private static string? Get(IReadOnlyDictionary<string, object?> values, string name)
	{
		if (!values.TryGetValue(name, out object value))
		{
			return null;
		}
		return value as string;
	}

	private static bool TryToLong(object? value, out long result)
	{
		if (!(value is int num))
		{
			if (!(value is long num2))
			{
				if (!(value is uint num3))
				{
					if (value is string s && long.TryParse(s, out var result2))
					{
						result = result2;
						return true;
					}
					result = 0L;
					return false;
				}
				uint num4 = num3;
				result = num4;
				return true;
			}
			long num5 = num2;
			result = num5;
			return true;
		}
		int num6 = num;
		result = num6;
		return true;
	}

	private static bool TryToInt(object? value, out int result)
	{
		if (!(value is int num))
		{
			if (!(value is long num2))
			{
				if (value is string s && int.TryParse(s, out var result2))
				{
					result = result2;
					return true;
				}
				result = 0;
				return false;
			}
			long num3 = num2;
			result = (int)num3;
			return true;
		}
		int num4 = num;
		result = num4;
		return true;
	}
}
