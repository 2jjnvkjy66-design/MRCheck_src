using System;
using System.Collections.Generic;
using System.Runtime.Versioning;
using MRCheck.Contracts;
using Microsoft.Win32;

namespace MRCheck.Core.Collectors.Hwid;

[SupportedOSPlatform("windows")]
public static class MsAccountReader
{
	private const string IdentityCrlBase = "Software\\Microsoft\\IdentityCRL";

	private const string UserExtendedProperties = "Software\\Microsoft\\IdentityCRL\\UserExtendedProperties";

	private const string StoredIdentities = "Software\\Microsoft\\IdentityCRL\\StoredIdentities";

	private static readonly string[] MirrorSids = new string[2] { "S-1-5-18", ".DEFAULT" };

	public static IReadOnlyList<MsAccountCandidate> Read(string? currentUserSid)
	{
		try
		{
			HashSet<string> hashSet = ReadMirroredEmails();
			List<MsAccountCandidate> list = new List<MsAccountCandidate>();
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var item3 in ReadUserExtendedProperties(currentUserSid))
			{
				string item = item3.Email;
				bool item2 = item3.HasCid;
				string text = item.Trim();
				if (text.Length != 0 && hashSet2.Add(text))
				{
					list.Add(new MsAccountCandidate
					{
						Email = item,
						HasCid = item2,
						Mirrored = hashSet.Contains(text)
					});
				}
			}
			return list;
		}
		catch
		{
			return Array.Empty<MsAccountCandidate>();
		}
	}

	private static IEnumerable<(string Email, bool HasCid)> ReadUserExtendedProperties(string? currentUserSid)
	{
		using RegistryKey hive = OpenUserHive(currentUserSid);
		using RegistryKey props = hive?.OpenSubKey("Software\\Microsoft\\IdentityCRL\\UserExtendedProperties");
		if (props == null)
		{
			yield break;
		}
		string[] subKeyNames = props.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			bool item = false;
			try
			{
				using RegistryKey registryKey = props.OpenSubKey(text);
				item = registryKey?.GetValue("cid") != null;
			}
			catch
			{
			}
			yield return (Email: text, HasCid: item);
		}
	}

	private static HashSet<string> ReadMirroredEmails()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] mirrorSids = MirrorSids;
		foreach (string text in mirrorSids)
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.Users, RegistryView.Default);
				using RegistryKey registryKey2 = registryKey.OpenSubKey(text + "\\Software\\Microsoft\\IdentityCRL\\StoredIdentities");
				if (registryKey2 == null)
				{
					continue;
				}
				string[] subKeyNames = registryKey2.GetSubKeyNames();
				foreach (string text2 in subKeyNames)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						hashSet.Add(text2.Trim());
					}
				}
			}
			catch
			{
			}
		}
		return hashSet;
	}

	private static RegistryKey? OpenUserHive(string? currentUserSid)
	{
		if (!string.IsNullOrWhiteSpace(currentUserSid))
		{
			try
			{
				using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.Users, RegistryView.Default);
				RegistryKey registryKey2 = registryKey.OpenSubKey(currentUserSid.Trim());
				if (registryKey2 != null)
				{
					return registryKey2;
				}
			}
			catch
			{
			}
		}
		try
		{
			return RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Default);
		}
		catch
		{
			return null;
		}
	}
}
