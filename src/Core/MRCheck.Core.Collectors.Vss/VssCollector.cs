using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.Principal;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.Vss;

[SupportedOSPlatform("windows")]
public sealed class VssCollector : IArtifactCollector
{
	private const int DefaultMaxSnapshots = 10;

	private const long MaxFileBytes = 16777216L;

	public string TaskId => "vss";

	public object Collect(CollectionContext context)
	{
		if (!IsElevated())
		{
			return new VssResult
			{
				Available = false,
				Reason = "Нет прав администратора (требуется UAC)"
			};
		}
		string steamPath = context.SteamPath;
		if (string.IsNullOrEmpty(steamPath))
		{
			return new VssResult
			{
				Available = false,
				Reason = "Steam не найден — нечего искать в снимках"
			};
		}
		int count = ParseMax(TaskParamsReader.GetString(context.TaskParams, "max_snapshots"), 10);
		IReadOnlyList<VssArtifactSpec> readOnlyList = VssArtifacts.SelectSpecs(TaskParamsReader.GetStringList(context.TaskParams, "artifacts"));
		string text = Path.GetPathRoot(Path.GetFullPath(steamPath)) ?? "";
		string driveLetter = ((text.Length > 0) ? text[0].ToString() : "C");
		string text2 = steamPath.Substring(Math.Min(text.Length, steamPath.Length)).TrimStart('\\');
		IReadOnlyList<ShadowCopyInfo> readOnlyList2;
		try
		{
			readOnlyList2 = ShadowCopyEnumerator.Enumerate(ShadowCopyEnumerator.GetVolumeDeviceId(driveLetter));
		}
		catch (Exception ex)
		{
			return new VssResult
			{
				Available = false,
				Reason = "Служба теневого копирования недоступна",
				Error = ex.Message
			};
		}
		int count2 = readOnlyList2.Count;
		List<ShadowCopyInfo> list = readOnlyList2.Take(count).ToList();
		VssFileReader vssFileReader = new VssFileReader(16777216L);
		List<VssSnapshotInput> list2 = new List<VssSnapshotInput>(list.Count);
		foreach (ShadowCopyInfo item in list)
		{
			string text3 = item.DeviceObject + "\\" + text2;
			List<VssArtifactHit> list3 = new List<VssArtifactHit>();
			List<VssUserdataNoStructure> list4 = new List<VssUserdataNoStructure>();
			bool configVdfPresent = false;
			bool loginUsersPresent = false;
			int userdataDirCount = 0;
			string text4 = null;
			foreach (VssArtifactSpec item2 in readOnlyList)
			{
				string text5 = text3 + "\\" + item2.RelativePath;
				switch (item2.Mode)
				{
				case VssArtifactMode.ConfigVdf:
				{
					string text6 = vssFileReader.ReadText(text5);
					configVdfPresent = text6 != null;
					string lastError2 = vssFileReader.LastError;
					if (lastError2 != null && text4 == null)
					{
						text4 = lastError2;
					}
					list3.AddRange(VssArtifacts.FromConfigVdf(text6));
					break;
				}
				case VssArtifactMode.LoginUsers:
				{
					string text7 = vssFileReader.ReadText(text5);
					loginUsersPresent = text7 != null;
					string lastError3 = vssFileReader.LastError;
					if (lastError3 != null && text4 == null)
					{
						text4 = lastError3;
					}
					list3.AddRange(VssArtifacts.FromLoginUsers(text7));
					break;
				}
				case VssArtifactMode.UserdataDir:
				{
					IReadOnlyList<string> readOnlyList3 = vssFileReader.ListDirectoryNames(text5);
					string lastError = vssFileReader.LastError;
					if (lastError != null && text4 == null)
					{
						text4 = lastError;
					}
					List<string> list5 = new List<string>();
					List<string> list6 = new List<string>();
					if (readOnlyList3 != null)
					{
						foreach (string item3 in readOnlyList3)
						{
							if (!string.IsNullOrEmpty(item3) && !(item3 == "0") && item3.All(char.IsDigit))
							{
								string globalRootPath = text5 + "\\" + item3 + "\\config\\localconfig.vdf";
								if (vssFileReader.Exists(globalRootPath))
								{
									list5.Add(item3);
								}
								else
								{
									list6.Add(item3);
								}
							}
						}
					}
					List<VssArtifactHit> list7 = VssArtifacts.FromUserdataDirs(list5).ToList();
					IReadOnlyList<VssUserdataNoStructure> readOnlyList4 = VssArtifacts.WeakUserdataDirs(list6);
					userdataDirCount = list7.Count + readOnlyList4.Count;
					list3.AddRange(list7);
					list4.AddRange(readOnlyList4);
					break;
				}
				}
			}
			list2.Add(new VssSnapshotInput
			{
				InstallDate = item.InstallDate,
				DeviceObject = item.DeviceObject,
				Hits = list3,
				ConfigVdfPresent = configVdfPresent,
				LoginUsersPresent = loginUsersPresent,
				UserdataDirCount = userdataDirCount,
				OpenError = text4,
				UserdataNoStructure = list4
			});
		}
		return VssShadowCopies.Build(list2, count2);
	}

	private static int ParseMax(string? raw, int fallback)
	{
		if (!int.TryParse(raw, out var result) || result <= 0)
		{
			return fallback;
		}
		return result;
	}

	private static bool IsElevated()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}
}
