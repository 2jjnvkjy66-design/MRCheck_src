using System.IO;
using System.Runtime.Versioning;
using MRCheck.Core.Platform;
using Microsoft.Win32;

namespace MRCheck.Core.Steam;

[SupportedOSPlatform("windows")]
public static class SteamPathLocator
{
	public static string? Find()
	{
		string[] array = new string[4]
		{
			RegistryReader.ReadString(RegistryHive.CurrentUser, "Software\\Valve\\Steam", "SteamPath"),
			RegistryReader.ReadString(RegistryHive.LocalMachine, "SOFTWARE\\Valve\\Steam", "InstallPath"),
			"C:\\Program Files (x86)\\Steam",
			"C:\\Steam"
		};
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
			{
				return Path.GetFullPath(text);
			}
		}
		return null;
	}
}
