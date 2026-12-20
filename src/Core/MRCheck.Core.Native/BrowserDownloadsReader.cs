using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Threading;
using MRCheck.Core.Collectors.BrowserDownloads;
using MRCheck.Core.Collectors.BrowserHistory;
using Microsoft.Data.Sqlite;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class BrowserDownloadsReader
{
	private const int CopyAttempts = 4;

	private const int CopyDelayMs = 200;

	public static BrowserDownloadsReadResult Read(string dbPath, BrowserEngine engine, int maxRows, long maxFileBytes)
	{
		try
		{
			if (!File.Exists(dbPath))
			{
				return Fail("файл базы не найден");
			}
			if (new FileInfo(dbPath).Length > maxFileBytes)
			{
				return Fail("база слишком большая — пропущена");
			}
		}
		catch (Exception ex)
		{
			return Fail(ex.Message);
		}
		string text = Path.Combine(Path.GetTempPath(), "mrcheck-bd-" + Guid.NewGuid().ToString("N"));
		try
		{
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, Path.GetFileName(dbPath));
			if (!CopyWithRetries(dbPath, text2))
			{
				return Fail("не удалось скопировать базу");
			}
			string[] array = new string[2] { "-wal", "-shm" };
			foreach (string text3 in array)
			{
				TryCopyOnce(dbPath + text3, text2 + text3);
			}
			IReadOnlyList<BrowserDownloadRawRow> rows = ReadCopy(text2, engine, maxRows);
			return new BrowserDownloadsReadResult(Ok: true, null, rows);
		}
		catch (Exception ex2)
		{
			return Fail(ex2.Message);
		}
		finally
		{
			try
			{
				SqliteConnection.ClearAllPools();
			}
			catch
			{
			}
			try
			{
				if (Directory.Exists(text))
				{
					Directory.Delete(text, recursive: true);
				}
			}
			catch
			{
			}
		}
	}

	private static IReadOnlyList<BrowserDownloadRawRow> ReadCopy(string copyDb, BrowserEngine engine, int maxRows)
	{
		string connString = new SqliteConnectionStringBuilder
		{
			DataSource = copyDb,
			Mode = SqliteOpenMode.ReadOnly,
			Pooling = false
		}.ToString();
		string connString2 = new SqliteConnectionStringBuilder
		{
			DataSource = copyDb,
			Mode = SqliteOpenMode.ReadWrite,
			Pooling = false
		}.ToString();
		try
		{
			return QueryByEngine(connString, engine, maxRows);
		}
		catch (SqliteException)
		{
			return QueryByEngine(connString2, engine, maxRows);
		}
	}

	private static IReadOnlyList<BrowserDownloadRawRow> QueryByEngine(string connString, BrowserEngine engine, int maxRows)
	{
		if (engine != BrowserEngine.Firefox)
		{
			return QueryChromium(connString, maxRows);
		}
		return QueryFirefox(connString, maxRows);
	}

	private static IReadOnlyList<BrowserDownloadRawRow> QueryChromium(string connString, int maxRows)
	{
		using SqliteConnection sqliteConnection = new SqliteConnection(connString);
		sqliteConnection.Open();
		List<BrowserDownloadRawRow> list = new List<BrowserDownloadRawRow>();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "\r\n            SELECT d.target_path, d.tab_url, d.start_time, d.received_bytes, d.state, d.mime_type,\r\n                   (SELECT c.url FROM downloads_url_chains c WHERE c.id = d.id ORDER BY c.chain_index DESC LIMIT 1) AS final_url\r\n            FROM downloads d\r\n            ORDER BY d.start_time DESC";
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read() && list.Count < maxRows)
		{
			string text = (sqliteDataReader.IsDBNull(0) ? null : sqliteDataReader.GetString(0));
			string tabUrl = (sqliteDataReader.IsDBNull(1) ? null : sqliteDataReader.GetString(1));
			long startTime = (sqliteDataReader.IsDBNull(2) ? 0 : sqliteDataReader.GetInt64(2));
			long? receivedBytes = (sqliteDataReader.IsDBNull(3) ? null : new long?(sqliteDataReader.GetInt64(3)));
			int state = (int)(sqliteDataReader.IsDBNull(4) ? (-1) : sqliteDataReader.GetInt64(4));
			string mime = (sqliteDataReader.IsDBNull(5) ? null : sqliteDataReader.GetString(5));
			string finalUrl = (sqliteDataReader.IsDBNull(6) ? null : sqliteDataReader.GetString(6));
			list.Add(new BrowserDownloadRawRow(text, finalUrl, tabUrl, startTime, receivedBytes, state, mime, PresentOnDisk(text)));
		}
		return list;
	}

	private static IReadOnlyList<BrowserDownloadRawRow> QueryFirefox(string connString, int maxRows)
	{
		using SqliteConnection sqliteConnection = new SqliteConnection(connString);
		sqliteConnection.Open();
		Dictionary<long, (string, string, string, long)> dictionary = new Dictionary<long, (string, string, string, long)>();
		List<long> list = new List<long>();
		using (SqliteCommand sqliteCommand = sqliteConnection.CreateCommand())
		{
			sqliteCommand.CommandText = "\r\n            SELECT p.id, p.url, attr.name, a.content, a.dateAdded\r\n            FROM moz_annos a\r\n            JOIN moz_anno_attributes attr ON attr.id = a.anno_attribute_id\r\n            JOIN moz_places p ON p.id = a.place_id\r\n            WHERE attr.name IN ('downloads/destinationFileURI','downloads/metaData')\r\n            ORDER BY a.dateAdded DESC";
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				long @int = sqliteDataReader.GetInt64(0);
				string text = (sqliteDataReader.IsDBNull(1) ? null : sqliteDataReader.GetString(1));
				string @string = sqliteDataReader.GetString(2);
				string text2 = (sqliteDataReader.IsDBNull(3) ? null : sqliteDataReader.GetString(3));
				long num = (sqliteDataReader.IsDBNull(4) ? 0 : sqliteDataReader.GetInt64(4));
				if (!dictionary.TryGetValue(@int, out var value))
				{
					value = (text, null, null, num);
					list.Add(@int);
				}
				if (@string == "downloads/destinationFileURI")
				{
					value = (value.Item1 ?? text, text2, value.Item3, (num != 0L) ? num : value.Item4);
				}
				else if (@string == "downloads/metaData")
				{
					value = (value.Item1 ?? text, value.Item2, text2, (value.Item4 != 0L) ? value.Item4 : num);
				}
				dictionary[@int] = value;
			}
		}
		List<BrowserDownloadRawRow> list2 = new List<BrowserDownloadRawRow>();
		foreach (long item5 in list)
		{
			if (list2.Count >= maxRows)
			{
				break;
			}
			(string, string, string, long) tuple = dictionary[item5];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			long item4 = tuple.Item4;
			string text3 = FileUriToPath(item2);
			if (!string.IsNullOrEmpty(text3))
			{
				var (state, receivedBytes) = ParseMeta(item3);
				list2.Add(new BrowserDownloadRawRow(text3, item, null, item4, receivedBytes, state, null, PresentOnDisk(text3)));
			}
		}
		return list2;
	}

	private static (int State, long? Bytes) ParseMeta(string? meta)
	{
		if (string.IsNullOrWhiteSpace(meta))
		{
			return (State: -1, Bytes: null);
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(meta);
			JsonElement rootElement = jsonDocument.RootElement;
			JsonElement value;
			int item = ((rootElement.TryGetProperty("state", out value) && value.ValueKind == JsonValueKind.Number) ? value.GetInt32() : (-1));
			JsonElement value2;
			long? item2 = ((rootElement.TryGetProperty("fileSize", out value2) && value2.ValueKind == JsonValueKind.Number) ? new long?(value2.GetInt64()) : null);
			return (State: item, Bytes: item2);
		}
		catch
		{
			return (State: -1, Bytes: null);
		}
	}

	private static string? FileUriToPath(string? fileUri)
	{
		if (string.IsNullOrWhiteSpace(fileUri))
		{
			return null;
		}
		try
		{
			Uri result;
			return (Uri.TryCreate(fileUri, UriKind.Absolute, out result) && result.IsFile) ? result.LocalPath : null;
		}
		catch
		{
			return null;
		}
	}

	private static bool PresentOnDisk(string? target)
	{
		try
		{
			return !string.IsNullOrEmpty(target) && File.Exists(target);
		}
		catch
		{
			return false;
		}
	}

	private static bool CopyWithRetries(string src, string dst)
	{
		for (int i = 0; i < 4; i++)
		{
			try
			{
				using FileStream fileStream = new FileStream(src, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
				using FileStream destination = new FileStream(dst, FileMode.Create, FileAccess.Write, FileShare.None);
				fileStream.CopyTo(destination);
				return true;
			}
			catch (IOException) when (i < 3)
			{
				Thread.Sleep(200);
			}
			catch (Exception)
			{
				return false;
			}
		}
		return false;
	}

	private static void TryCopyOnce(string src, string dst)
	{
		try
		{
			if (!File.Exists(src))
			{
				return;
			}
			using FileStream fileStream = new FileStream(src, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			using FileStream destination = new FileStream(dst, FileMode.Create, FileAccess.Write, FileShare.None);
			fileStream.CopyTo(destination);
		}
		catch
		{
		}
	}

	private static BrowserDownloadsReadResult Fail(string error)
	{
		return new BrowserDownloadsReadResult(Ok: false, error, Array.Empty<BrowserDownloadRawRow>());
	}
}
