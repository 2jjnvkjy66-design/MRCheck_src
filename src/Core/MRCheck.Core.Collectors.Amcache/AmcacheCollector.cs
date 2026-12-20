using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Principal;
using MRCheck.Core.Native;
using MRCheck.Core.Signing;

namespace MRCheck.Core.Collectors.Amcache;

[SupportedOSPlatform("windows")]
public sealed class AmcacheCollector : IArtifactCollector
{
	private const int DefaultMaxSignatureFiles = 400;

	private const long DefaultMaxSignatureBytes = 134217728L;

	private const int DefaultSignatureTimeoutMs = 10000;

	private const int DefaultSignatureBudgetMs = 12000;

	public string TaskId => "amcache";

	public object Collect(CollectionContext context)
	{
		try
		{
			if (!IsElevated())
			{
				return new AmcacheResult
				{
					Available = false,
					Reason = "Нет прав администратора (требуется UAC)"
				};
			}
			AmcacheReadResult amcacheReadResult = AmcacheHiveReader.Read();
			if (!amcacheReadResult.Available)
			{
				return new AmcacheResult
				{
					Available = false,
					Reason = amcacheReadResult.Reason,
					Error = amcacheReadResult.Error
				};
			}
			IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(context.TaskParams, "noise_filters");
			int groupMinFiles = (int)TaskParamsReader.GetLong(context.TaskParams, "group_min_files").GetValueOrDefault(3L);
			AmcacheResult result = Amcache.Build(amcacheReadResult.Files, amcacheReadResult.Drivers, stringList, TryGetSelfFileName(), SystemDrive(), BuildPresenceResolver(), groupMinFiles);
			IReadOnlyList<string> stringList2 = TaskParamsReader.GetStringList(context.TaskParams, "signature_user_path_markers");
			int maxFiles = (int)TaskParamsReader.GetLong(context.TaskParams, "max_signature_files").GetValueOrDefault(400L);
			long valueOrDefault = TaskParamsReader.GetLong(context.TaskParams, "max_signature_bytes").GetValueOrDefault(134217728L);
			int perFileTimeoutMs = (int)TaskParamsReader.GetLong(context.TaskParams, "signature_timeout_ms").GetValueOrDefault(10000L);
			int budgetMs = (int)TaskParamsReader.GetLong(context.TaskParams, "signature_budget_ms").GetValueOrDefault(12000L);
			return Amcache.AttachSignatures(result, stringList2, maxFiles, SignatureVerifier.BudgetedVerifier(valueOrDefault, perFileTimeoutMs, budgetMs));
		}
		catch (Exception ex)
		{
			return new AmcacheResult
			{
				Available = false,
				Reason = "Не удалось прочитать AmCache",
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

	private static string? SystemDrive()
	{
		try
		{
			return Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows));
		}
		catch
		{
			return "C:\\";
		}
	}
}
