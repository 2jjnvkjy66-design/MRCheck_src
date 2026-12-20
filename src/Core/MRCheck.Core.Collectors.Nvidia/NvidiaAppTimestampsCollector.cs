using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;

namespace MRCheck.Core.Collectors.Nvidia;

[SupportedOSPlatform("windows")]
public sealed class NvidiaAppTimestampsCollector : IArtifactCollector
{
	private const long MaxFileBytes = 8388608L;

	public string TaskId => "nvidia_app_timestamps";

	public object Collect(CollectionContext context)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "NVIDIA Corporation");
			if (!Directory.Exists(text))
			{
				return new NvidiaAppTimestampsResult
				{
					Available = false,
					Reason = "NVIDIA не обнаружена (нет каталога NVIDIA Corporation)"
				};
			}
			string text2 = Path.Combine(text, "Drs", "nvAppTimestamps");
			if (!File.Exists(text2))
			{
				return new NvidiaAppTimestampsResult
				{
					Available = false,
					Reason = "Файл nvAppTimestamps отсутствует (истории 3D-приложений нет)"
				};
			}
			if (new FileInfo(text2).Length > 8388608)
			{
				return new NvidiaAppTimestampsResult
				{
					Available = false,
					Reason = "Файл nvAppTimestamps аномально большой — пропущен"
				};
			}
			byte[] bytes;
			using (FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
			{
				using MemoryStream memoryStream = new MemoryStream();
				fileStream.CopyTo(memoryStream);
				bytes = memoryStream.ToArray();
			}
			IReadOnlyList<NvidiaAppTimestamps.RawRecord> readOnlyList = NvidiaAppTimestamps.Parse(bytes);
			if (readOnlyList == null)
			{
				return new NvidiaAppTimestampsResult
				{
					Available = false,
					Reason = "Формат nvAppTimestamps не распознан"
				};
			}
			IReadOnlyList<string> stringList = TaskParamsReader.GetStringList(context.TaskParams, "noise_filters");
			return NvidiaAppTimestamps.Build(readOnlyList, stringList, TryGetSelfPath(), TryGetCurrentUser());
		}
		catch (Exception ex)
		{
			return new NvidiaAppTimestampsResult
			{
				Available = false,
				Reason = "Не удалось прочитать nvAppTimestamps",
				Error = ex.Message
			};
		}
	}

	private static string? TryGetSelfPath()
	{
		try
		{
			return Environment.ProcessPath;
		}
		catch
		{
			return null;
		}
	}

	private static string? TryGetCurrentUser()
	{
		try
		{
			return Environment.UserName;
		}
		catch
		{
			return null;
		}
	}
}
