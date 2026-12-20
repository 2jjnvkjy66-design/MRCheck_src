using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using Microsoft.Win32;

namespace MRCheck.Client.Services;

[SupportedOSPlatform("windows")]
public static class BrowserLauncher
{
	public static void Open(string url, string? browser, string? profileDir)
	{
		string text = ((browser == null) ? null : FindExe(browser));
		List<string> list = new List<string>();
		if (text != null && !string.IsNullOrEmpty(profileDir))
		{
			list.Add("--profile-directory=" + profileDir);
		}
		list.Add(url);
		string arguments = string.Join(" ", list.Select(Quote));
		if ((text != null && UnelevatedShell.ShellExecute(text, arguments)) || (text == null && UnelevatedShell.ShellExecute(url, "")))
		{
			return;
		}
		try
		{
			if (text != null)
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(text)
				{
					UseShellExecute = false
				};
				foreach (string item in list)
				{
					processStartInfo.ArgumentList.Add(item);
				}
				Process.Start(processStartInfo);
				return;
			}
		}
		catch
		{
		}
		try
		{
			Process.Start(new ProcessStartInfo(url)
			{
				UseShellExecute = true
			});
		}
		catch
		{
		}
	}

	private static string Quote(string a)
	{
		return "\"" + a.Replace("\"", "") + "\"";
	}

	internal static string? FindExe(string browser)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		var (text, source) = browser switch
		{
			"Chrome" => ("chrome.exe", new string[3]
			{
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Google\\Chrome\\Application\\chrome.exe"),
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Google\\Chrome\\Application\\chrome.exe"),
				Path.Combine(folderPath, "Google\\Chrome\\Application\\chrome.exe")
			}), 
			"Edge" => ("msedge.exe", new string[2]
			{
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft\\Edge\\Application\\msedge.exe"),
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Microsoft\\Edge\\Application\\msedge.exe")
			}), 
			"Brave" => ("brave.exe", new string[2]
			{
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "BraveSoftware\\Brave-Browser\\Application\\brave.exe"),
				Path.Combine(folderPath, "BraveSoftware\\Brave-Browser\\Application\\brave.exe")
			}), 
			"Yandex" => ("browser.exe", new string[1] { Path.Combine(folderPath, "Yandex\\YandexBrowser\\Application\\browser.exe") }), 
			"Opera" => ("opera.exe", new string[2]
			{
				Path.Combine(folderPath, "Programs\\Opera\\opera.exe"),
				Path.Combine(folderPath, "Programs\\Opera\\launcher.exe")
			}), 
			"Opera GX" => (null, new string[2]
			{
				Path.Combine(folderPath, "Programs\\Opera GX\\opera.exe"),
				Path.Combine(folderPath, "Programs\\Opera GX\\launcher.exe")
			}), 
			_ => (null, Array.Empty<string>()), 
		};
		if (text != null)
		{
			RegistryKey[] array = new RegistryKey[2]
			{
				Registry.CurrentUser,
				Registry.LocalMachine
			};
			foreach (RegistryKey registryKey in array)
			{
				try
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths\\" + text);
					string text2 = registryKey2?.GetValue(null) as string;
					bool flag = text2 != null && File.Exists(text2.Trim('"'));
					if (flag)
					{
						bool flag2 = ((browser == "Yandex" || browser == "Opera") ? true : false);
						flag = !flag2 || text2.Contains(browser, StringComparison.OrdinalIgnoreCase);
					}
					if (flag)
					{
						return text2.Trim('"');
					}
				}
				catch
				{
				}
			}
		}
		return source.FirstOrDefault(File.Exists);
	}
}
