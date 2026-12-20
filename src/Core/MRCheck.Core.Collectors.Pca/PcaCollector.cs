using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using MRCheck.Core.Native;

namespace MRCheck.Core.Collectors.Pca;

[SupportedOSPlatform("windows")]
public sealed class PcaCollector : IArtifactCollector
{
	public string TaskId => "pca";

	public object Collect(CollectionContext context)
	{
		try
		{
			PcaRegistryReader.ReadResult readResult = PcaRegistryReader.Read();
			if (!readResult.Available)
			{
				return new PcaResult
				{
					Available = false,
					Reason = readResult.Reason,
					Error = readResult.Error
				};
			}
			IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(context.TaskParams, "noise_filters");
			return Pca.Build(readResult.Rows, stringList, TryGetSelfFileName(), BuildPresenceResolver(), SystemDriveLetter());
		}
		catch (Exception ex)
		{
			return new PcaResult
			{
				Available = false,
				Reason = "Не удалось прочитать PCA",
				Error = ex.Message
			};
		}
	}

	private static Func<string, string> BuildPresenceResolver()
	{
		HashSet<char> ready = new HashSet<char>();
		try
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			foreach (DriveInfo driveInfo in drives)
			{
				bool flag;
				try
				{
					flag = driveInfo.IsReady;
				}
				catch
				{
					flag = false;
				}
				if (flag && driveInfo.Name.Length > 0)
				{
					ready.Add(char.ToLowerInvariant(driveInfo.Name[0]));
				}
			}
		}
		catch
		{
		}
		return delegate(string path)
		{
			if (path.Length < 2 || path[1] != ':')
			{
				return "volume_unavailable";
			}
			if (!ready.Contains(char.ToLowerInvariant(path[0])))
			{
				return "volume_unavailable";
			}
			try
			{
				return File.Exists(path) ? "present" : "absent";
			}
			catch
			{
				return "volume_unavailable";
			}
		};
	}

	private static string? TryGetSelfFileName()
	{
		try
		{
			string processPath = Environment.ProcessPath;
			return (processPath != null) ? Path.GetFileName(processPath) : null;
		}
		catch
		{
			return null;
		}
	}

	private static char SystemDriveLetter()
	{
		try
		{
			string pathRoot = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows));
			return (!string.IsNullOrEmpty(pathRoot)) ? char.ToLowerInvariant(pathRoot[0]) : 'c';
		}
		catch
		{
			return 'c';
		}
	}
}
