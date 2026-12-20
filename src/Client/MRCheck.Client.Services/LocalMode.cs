using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using MRCheck.Contracts;

namespace MRCheck.Client.Services;

// ЛОКАЛЬНЫЙ РЕЖИМ: сервер не используется. Сессия создаётся на месте,
// запускаются все коллекторы, отчёт сохраняется в JSON рядом с exe.
public static class LocalMode
{
	public const string RouteId = "local";

	public const string SessionToken = "local";

	// Полный набор задач — идентичен CollectorRunner.CreateDefault()
	public static IReadOnlyList<CollectionTask> AllTasks { get; } = new CollectionTask[23]
	{
		new CollectionTask { Id = "steam_files" },
		new CollectionTask { Id = "steam_registry" },
		new CollectionTask { Id = "windows" },
		new CollectionTask { Id = "rust" },
		new CollectionTask { Id = "prefetch" },
		new CollectionTask { Id = "recycle_bin" },
		new CollectionTask { Id = "eac" },
		new CollectionTask { Id = "usn_journal" },
		new CollectionTask { Id = "hwid" },
		new CollectionTask { Id = "inventory" },
		new CollectionTask { Id = "usb_history" },
		new CollectionTask { Id = "vss" },
		new CollectionTask { Id = "nvidia_app_timestamps" },
		new CollectionTask { Id = "srum" },
		new CollectionTask { Id = "downloads" },
		new CollectionTask { Id = "amcache" },
		new CollectionTask { Id = "bam" },
		new CollectionTask { Id = "userassist" },
		new CollectionTask { Id = "pca" },
		new CollectionTask { Id = "browser_history" },
		new CollectionTask { Id = "browser_downloads" },
		new CollectionTask { Id = "mail_accounts" },
		new CollectionTask { Id = "discord" }
	};

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		WriteIndented = true
	};

	public static string LogsDir
	{
		get
		{
			string exeDir = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;
			return Path.Combine(exeDir, "MRCheck_Logs");
		}
	}

	// Сохраняет отчёт в JSON (тот же формат, что уходит на сервер). Бросает исключение при ошибке записи.
	public static string SaveReport(ReportRequest report)
	{
		Directory.CreateDirectory(LogsDir);
		string fileName = "check_" + DateTimeOffset.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".json";
		string path = Path.Combine(LogsDir, fileName);
		File.WriteAllText(path, JsonSerializer.Serialize(report, Json));
		return path;
	}

	// Открывает проводник с выделенным файлом лога
	public static void RevealInExplorer(string path)
	{
		try
		{
			if (!string.IsNullOrEmpty(path) && File.Exists(path))
			{
				Process.Start("explorer.exe", "/select,\"" + path + "\"");
			}
		}
		catch
		{
		}
	}
}
