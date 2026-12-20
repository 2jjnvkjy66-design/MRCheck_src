using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.Text;
using System.Threading;
using MRCheck.Core.Collectors.Srum;
using Microsoft.Isam.Esent.Interop;
using Microsoft.Isam.Esent.Interop.Vista;

namespace MRCheck.Core.Native;

[SupportedOSPlatform("windows")]
public static class SrumEseReader
{
	public static readonly string DefaultDbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "sru", "SRUDB.dat");

	private const int MainDbCopyAttempts = 8;

	private const int MainDbCopyDelayMs = 250;

	public static SrumReadResult Read(string? dbPath = null)
	{
		string text = dbPath ?? DefaultDbPath;
		string directoryName = Path.GetDirectoryName(text);
		if (string.IsNullOrEmpty(directoryName) || !Directory.Exists(directoryName) || !File.Exists(text))
		{
			return Fail("Файл SRUDB.dat недоступен");
		}
		string text2 = Path.Combine(Path.GetTempPath(), "mrcheck-srum-" + Guid.NewGuid().ToString("N"));
		try
		{
			Directory.CreateDirectory(text2);
			string fileName = Path.GetFileName(text);
			if (!CopyDir(directoryName, text2, fileName, out string error))
			{
				return Fail("Не удалось скопировать базу SRUM", error);
			}
			string db = Path.Combine(text2, Path.GetFileName(text));
			IReadOnlyDictionary<string, string> deviceMap = DosDeviceMap.Build();
			try
			{
				List<SrumRawRow> rows = ReadDatabase(db, recovery: false, text2, null);
				return new SrumReadResult(Available: true, null, null, rows, deviceMap);
			}
			catch (Exception)
			{
			}
			try
			{
				List<SrumRawRow> rows2 = ReadDatabase(db, recovery: true, text2, text);
				return new SrumReadResult(Available: true, null, null, rows2, deviceMap);
			}
			catch (Exception ex2)
			{
				return Fail("База SRUM не поднялась после soft-recovery", ex2.Message);
			}
		}
		catch (Exception ex3)
		{
			return Fail("Не удалось прочитать SRUM", ex3.Message);
		}
		finally
		{
			try
			{
				if (Directory.Exists(text2))
				{
					Directory.Delete(text2, recursive: true);
				}
			}
			catch
			{
			}
		}
	}

	private static SrumReadResult Fail(string reason, string? error = null)
	{
		return new SrumReadResult(Available: false, reason, error, Array.Empty<SrumRawRow>(), new Dictionary<string, string>());
	}

	private static bool CopyDir(string srcDir, string dstDir, string mainDbName, out string? error)
	{
		error = null;
		bool flag = false;
		string text = null;
		foreach (string item in Directory.EnumerateFiles(srcDir))
		{
			string fileName = Path.GetFileName(item);
			bool flag2 = string.Equals(fileName, mainDbName, StringComparison.OrdinalIgnoreCase);
			string path = Path.Combine(dstDir, fileName);
			int num = ((!flag2) ? 1 : 8);
			for (int i = 0; i < num; i++)
			{
				try
				{
					using FileStream fileStream = new FileStream(item, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					using FileStream destination = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
					fileStream.CopyTo(destination);
					if (flag2)
					{
						flag = true;
					}
				}
				catch (IOException ex) when (flag2 && i < num - 1)
				{
					text = ex.Message;
					Thread.Sleep(250);
					continue;
				}
				catch (Exception ex2)
				{
					if (flag2)
					{
						text = ex2.Message;
					}
				}
				break;
			}
		}
		if (!flag)
		{
			error = text ?? "SRUDB.dat не найден в каталоге";
			return false;
		}
		return true;
	}

	private static List<SrumRawRow> ReadDatabase(string db, bool recovery, string tempDir, string? origDb)
	{
		JET_INSTANCE instance = JET_INSTANCE.Nil;
		bool flag = false;
		try
		{
			Api.JetCreateInstance(out instance, "mrcheck-srum-" + Guid.NewGuid().ToString("N"));
			if (!recovery)
			{
				Api.JetSetSystemParameter(instance, JET_SESID.Nil, JET_param.Recovery, 0, "Off");
				Api.JetInit(ref instance);
			}
			else
			{
				Api.JetSetSystemParameter(instance, JET_SESID.Nil, JET_param.BaseName, 0, "sru");
				Api.JetSetSystemParameter(instance, JET_SESID.Nil, JET_param.SystemPath, 0, tempDir);
				Api.JetSetSystemParameter(instance, JET_SESID.Nil, JET_param.LogFilePath, 0, tempDir);
				Api.JetSetSystemParameter(instance, JET_SESID.Nil, JET_param.TempPath, 0, tempDir);
				Api.JetSetSystemParameter(instance, JET_SESID.Nil, JET_param.Recovery, 0, "On");
				Api.JetSetSystemParameter(instance, JET_SESID.Nil, JET_param.CircularLog, 1, null);
				JET_RSTINFO jET_RSTINFO = new JET_RSTINFO();
				jET_RSTINFO.rgrstmap = new JET_RSTMAP[1]
				{
					new JET_RSTMAP
					{
						szDatabaseName = (origDb ?? db),
						szNewDatabaseName = db
					}
				};
				jET_RSTINFO.crstmap = 1;
				JET_RSTINFO recoveryOptions = jET_RSTINFO;
				VistaApi.JetInit3(ref instance, recoveryOptions, InitGrbit.None);
			}
			flag = true;
			Api.JetBeginSession(instance, out var sesid, null, null);
			Api.JetAttachDatabase(sesid, db, AttachDatabaseGrbit.ReadOnly);
			Api.JetOpenDatabase(sesid, db, null, out var dbid, OpenDatabaseGrbit.ReadOnly);
			return ExtractRows(sesid, dbid);
		}
		finally
		{
			if (flag)
			{
				try
				{
					Api.JetTerm(instance);
				}
				catch
				{
				}
			}
		}
	}

	private static List<SrumRawRow> ExtractRows(JET_SESID sesid, JET_DBID dbid)
	{
		List<string> list = Api.GetTableNames(sesid, dbid).ToList();
		Dictionary<int, string> idMap = (list.Contains("SruDbIdMapTable") ? BuildIdMap(sesid, dbid) : new Dictionary<int, string>());
		string text = null;
		string text2 = null;
		foreach (string item in list)
		{
			Api.JetOpenTable(sesid, dbid, item, null, 0, OpenTableGrbit.ReadOnly, out var tableid);
			HashSet<string> hashSet = (from c in Api.GetTableColumns(sesid, tableid)
				select c.Name).ToHashSet<string>(StringComparer.OrdinalIgnoreCase);
			Api.JetCloseTable(sesid, tableid);
			if (hashSet.Contains("BytesSent") && hashSet.Contains("BytesRecvd") && text == null)
			{
				text = item;
			}
			if ((hashSet.Contains("ForegroundCycleTime") || hashSet.Contains("FaceTime")) && text2 == null)
			{
				text2 = item;
			}
		}
		List<SrumRawRow> list2 = new List<SrumRawRow>();
		if (text2 != null)
		{
			ReadUsageTable(sesid, dbid, text2, idMap, isNetwork: false, list2);
		}
		if (text != null)
		{
			ReadUsageTable(sesid, dbid, text, idMap, isNetwork: true, list2);
		}
		return list2;
	}

	private static Dictionary<int, string> BuildIdMap(JET_SESID sesid, JET_DBID dbid)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Api.JetOpenTable(sesid, dbid, "SruDbIdMapTable", null, 0, OpenTableGrbit.ReadOnly, out var tableid);
		try
		{
			Dictionary<string, JET_COLUMNID> dictionary2 = Api.GetTableColumns(sesid, tableid).ToDictionary<ColumnInfo, string, JET_COLUMNID>((ColumnInfo c) => c.Name, (ColumnInfo c) => c.Columnid, StringComparer.OrdinalIgnoreCase);
			if (!dictionary2.TryGetValue("IdIndex", out var value) || !dictionary2.TryGetValue("IdBlob", out var value2))
			{
				return dictionary;
			}
			dictionary2.TryGetValue("IdType", out var value3);
			if (!Api.TryMoveFirst(sesid, tableid))
			{
				return dictionary;
			}
			do
			{
				int? num = Api.RetrieveColumnAsInt32(sesid, tableid, value);
				if (!num.HasValue)
				{
					continue;
				}
				int type = 0;
				if (value3 != JET_COLUMNID.Nil)
				{
					try
					{
						type = Api.RetrieveColumnAsByte(sesid, tableid, value3).GetValueOrDefault();
					}
					catch
					{
						type = Api.RetrieveColumnAsInt16(sesid, tableid, value3).GetValueOrDefault();
					}
				}
				byte[] blob = Api.RetrieveColumn(sesid, tableid, value2);
				dictionary[num.Value] = Decode(blob, type);
			}
			while (Api.TryMoveNext(sesid, tableid));
			return dictionary;
		}
		finally
		{
			Api.JetCloseTable(sesid, tableid);
		}
	}

	private static string Decode(byte[]? blob, int type)
	{
		if (blob == null || blob.Length == 0)
		{
			return "";
		}
		if (type == 3)
		{
			try
			{
				return new SecurityIdentifier(blob, 0).Value;
			}
			catch
			{
				return "sid?";
			}
		}
		return Encoding.Unicode.GetString(blob).TrimEnd('\0');
	}

	private static void ReadUsageTable(JET_SESID sesid, JET_DBID dbid, string table, IReadOnlyDictionary<int, string> idMap, bool isNetwork, List<SrumRawRow> rows)
	{
		Api.JetOpenTable(sesid, dbid, table, null, 0, OpenTableGrbit.ReadOnly, out var tableid);
		try
		{
			Dictionary<string, JET_COLUMNID> dictionary = Api.GetTableColumns(sesid, tableid).ToDictionary<ColumnInfo, string, JET_COLUMNID>((ColumnInfo c) => c.Name, (ColumnInfo c) => c.Columnid, StringComparer.OrdinalIgnoreCase);
			if (!dictionary.TryGetValue("AppId", out var value) || !dictionary.TryGetValue("UserId", out var value2) || !dictionary.TryGetValue("TimeStamp", out var value3))
			{
				return;
			}
			dictionary.TryGetValue("BytesSent", out var value4);
			dictionary.TryGetValue("BytesRecvd", out var value5);
			if (!Api.TryMoveFirst(sesid, tableid))
			{
				return;
			}
			do
			{
				DateTime? dateTime = Api.RetrieveColumnAsDateTime(sesid, tableid, value3);
				if (!dateTime.HasValue)
				{
					continue;
				}
				int valueOrDefault = Api.RetrieveColumnAsInt32(sesid, tableid, value).GetValueOrDefault(-1);
				int valueOrDefault2 = Api.RetrieveColumnAsInt32(sesid, tableid, value2).GetValueOrDefault(-1);
				string value6;
				string appPath = ((idMap.TryGetValue(valueOrDefault, out value6) && value6.Length > 0) ? value6 : ("app#" + valueOrDefault));
				string value7;
				string userSid = ((idMap.TryGetValue(valueOrDefault2, out value7) && value7.Length > 0) ? value7 : ("uid#" + valueOrDefault2));
				long bytesSent = 0L;
				long bytesRecvd = 0L;
				if (isNetwork)
				{
					if (value4 != JET_COLUMNID.Nil)
					{
						bytesSent = Api.RetrieveColumnAsInt64(sesid, tableid, value4).GetValueOrDefault();
					}
					if (value5 != JET_COLUMNID.Nil)
					{
						bytesRecvd = Api.RetrieveColumnAsInt64(sesid, tableid, value5).GetValueOrDefault();
					}
				}
				rows.Add(new SrumRawRow(appPath, userSid, DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc), isNetwork, bytesSent, bytesRecvd));
			}
			while (Api.TryMoveNext(sesid, tableid));
		}
		finally
		{
			Api.JetCloseTable(sesid, tableid);
		}
	}
}
