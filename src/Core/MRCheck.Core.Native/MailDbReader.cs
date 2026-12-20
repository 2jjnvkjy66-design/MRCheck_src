using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Versioning;
using System.Threading;
using Microsoft.Data.Sqlite;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class MailDbReader
{
	private const long MaxFileBytes = 268435456L;

	public static IReadOnlyList<string?[]>? Query(string dbPath, string sql, int columns, int maxRows)
	{
		try
		{
			if (!File.Exists(dbPath) || new FileInfo(dbPath).Length > 268435456)
			{
				return null;
			}
		}
		catch
		{
			return null;
		}
		string text = Path.Combine(Path.GetTempPath(), "mrcheck-mail-" + Guid.NewGuid().ToString("N"));
		try
		{
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, "db");
			if (!CopyWithRetries(dbPath, text2))
			{
				return null;
			}
			string[] array = new string[3] { "-wal", "-shm", "-journal" };
			foreach (string text3 in array)
			{
				TryCopy(dbPath + text3, text2 + text3);
			}
			try
			{
				return Run(text2, SqliteOpenMode.ReadOnly, sql, columns, maxRows);
			}
			catch (SqliteException)
			{
				return Run(text2, SqliteOpenMode.ReadWrite, sql, columns, maxRows);
			}
		}
		catch
		{
			return null;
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

	private static List<string?[]> Run(string copy, SqliteOpenMode mode, string sql, int columns, int maxRows)
	{
		List<string[]> list = new List<string[]>();
		using SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
		{
			DataSource = copy,
			Mode = mode,
			Pooling = false
		}.ToString());
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = sql;
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read() && list.Count < maxRows)
		{
			string[] array = new string[columns];
			for (int i = 0; i < columns; i++)
			{
				array[i] = (sqliteDataReader.IsDBNull(i) ? null : sqliteDataReader.GetValue(i)?.ToString());
			}
			list.Add(array);
		}
		return list;
	}

	private static bool CopyWithRetries(string src, string dst)
	{
		for (int i = 0; i < 4; i++)
		{
			if (TryCopy(src, dst))
			{
				return true;
			}
			Thread.Sleep(150);
		}
		return false;
	}

	private static bool TryCopy(string src, string dst)
	{
		try
		{
			if (!File.Exists(src))
			{
				return false;
			}
			using FileStream fileStream = new FileStream(src, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			using FileStream destination = File.Create(dst);
			fileStream.CopyTo(destination);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
