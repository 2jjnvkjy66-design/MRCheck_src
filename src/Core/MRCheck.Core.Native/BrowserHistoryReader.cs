using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Threading;
using MRCheck.Core.Collectors.BrowserHistory;
using Microsoft.Data.Sqlite;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class BrowserHistoryReader
{
	private const int CopyAttempts = 4;

	private const int CopyDelayMs = 200;

	public static BrowserDbReadResult Read(string dbPath, BrowserEngine engine, int maxRows, long maxFileBytes)
	{
		try
		{
			if (!File.Exists(dbPath))
			{
				return Fail("файл базы не найден");
			}
			if (new FileInfo(dbPath).Length > maxFileBytes)
			{
				return Fail("база истории слишком большая — пропущена");
			}
		}
		catch (Exception ex)
		{
			return Fail(ex.Message);
		}
		string text = Path.Combine(Path.GetTempPath(), "mrcheck-bh-" + Guid.NewGuid().ToString("N"));
		try
		{
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, Path.GetFileName(dbPath));
			if (!CopyWithRetries(dbPath, text2))
			{
				return Fail("не удалось скопировать базу истории");
			}
			string[] array = new string[2] { "-wal", "-shm" };
			foreach (string text3 in array)
			{
				TryCopyOnce(dbPath + text3, text2 + text3);
			}
			var (rows, freelistPercent, truncated) = ReadCopy(text2, engine, maxRows);
			return new BrowserDbReadResult(Ok: true, null, rows, freelistPercent, truncated);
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

	private static (IReadOnlyList<BrowserRawRow> Rows, double? Freelist, bool Truncated) ReadCopy(string copyDb, BrowserEngine engine, int maxRows)
	{
		try
		{
			return Query(new SqliteConnectionStringBuilder
			{
				DataSource = copyDb,
				Mode = SqliteOpenMode.ReadOnly,
				Pooling = false
			}.ToString(), engine, maxRows);
		}
		catch (SqliteException)
		{
			return Query(new SqliteConnectionStringBuilder
			{
				DataSource = copyDb,
				Mode = SqliteOpenMode.ReadWrite,
				Pooling = false
			}.ToString(), engine, maxRows);
		}
	}

	private static (IReadOnlyList<BrowserRawRow>, double?, bool) Query(string connString, BrowserEngine engine, int maxRows)
	{
		using SqliteConnection sqliteConnection = new SqliteConnection(connString);
		sqliteConnection.Open();
		string commandText = ((engine == BrowserEngine.Firefox) ? "SELECT url, title, visit_count, last_visit_date FROM moz_places" : "SELECT url, title, visit_count, last_visit_time FROM urls");
		List<BrowserRawRow> list = new List<BrowserRawRow>();
		bool item = false;
		using (SqliteCommand sqliteCommand = sqliteConnection.CreateCommand())
		{
			sqliteCommand.CommandText = commandText;
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				if (list.Count >= maxRows)
				{
					item = true;
					break;
				}
				string text = (sqliteDataReader.IsDBNull(0) ? null : sqliteDataReader.GetString(0));
				if (!string.IsNullOrEmpty(text))
				{
					string title = (sqliteDataReader.IsDBNull(1) ? null : sqliteDataReader.GetString(1));
					int visitCount = (int)((!sqliteDataReader.IsDBNull(2)) ? sqliteDataReader.GetInt64(2) : 0);
					long lastVisitRaw = (sqliteDataReader.IsDBNull(3) ? 0 : sqliteDataReader.GetInt64(3));
					list.Add(new BrowserRawRow(text, title, visitCount, lastVisitRaw));
				}
			}
		}
		return (list, ReadFreelist(sqliteConnection), item);
	}

	private static double? ReadFreelist(SqliteConnection conn)
	{
		try
		{
			long num = Scalar(conn, "PRAGMA freelist_count");
			long num2 = Scalar(conn, "PRAGMA page_count");
			return (num2 > 0) ? new double?(Math.Round(100.0 * (double)num / (double)num2, 1)) : null;
		}
		catch
		{
			return null;
		}
	}

	private static long Scalar(SqliteConnection conn, string sql)
	{
		using SqliteCommand sqliteCommand = conn.CreateCommand();
		sqliteCommand.CommandText = sql;
		object obj = sqliteCommand.ExecuteScalar();
		return (obj is long num) ? num : Convert.ToInt64(obj);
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

	private static BrowserDbReadResult Fail(string error)
	{
		return new BrowserDbReadResult(Ok: false, error, Array.Empty<BrowserRawRow>(), null, Truncated: false);
	}
}
