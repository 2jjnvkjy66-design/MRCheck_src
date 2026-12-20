using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;

namespace MRCheck.Core.Collectors.Discord;

[SupportedOSPlatform("windows")]
public sealed class DiscordCollector : IArtifactCollector
{
	[SupportedOSPlatform("windows")]
	private sealed class NamedPipeConnector : IDiscordPipeConnector
	{
		private const int ErrorFileNotFound = 2;

		public bool Exists(int n)
		{
			if (WaitNamedPipe($"\\\\.\\pipe\\discord-ipc-{n}", 1u))
			{
				return true;
			}
			return Marshal.GetLastWin32Error() != 2;
		}

		public Stream? Connect(int n, int timeoutMs)
		{
			NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", $"discord-ipc-{n}", PipeDirection.InOut, PipeOptions.Asynchronous);
			try
			{
				namedPipeClientStream.Connect(timeoutMs);
				return namedPipeClientStream;
			}
			catch (TimeoutException)
			{
				namedPipeClientStream.Dispose();
				return null;
			}
		}

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool WaitNamedPipe(string name, uint timeout);
	}

	public const string Id = "discord";

	public const int PipeCount = 10;

	private const int ConnectTimeoutMs = 300;

	private const int ReadTimeoutMs = 2000;

	private readonly IDiscordPipeConnector _connector;

	public string TaskId => "discord";

	public DiscordCollector()
		: this(new NamedPipeConnector())
	{
	}

	public DiscordCollector(IDiscordPipeConnector connector)
	{
		_connector = connector;
	}

	public object Collect(CollectionContext context)
	{
		string text = TaskParamsReader.GetStringList(context.TaskParams, "client_id")?.FirstOrDefault()?.Trim();
		if (!DiscordIpc.IsSnowflake(text))
		{
			return new DiscordResult
			{
				Status = "error",
				Reason = "нет ID приложения Discord"
			};
		}
		List<DiscordAccount> list = new List<DiscordAccount>();
		List<string> list2 = new List<string>();
		int num = 0;
		for (int i = 0; i < 10; i++)
		{
			bool flag;
			try
			{
				flag = _connector.Exists(i);
			}
			catch
			{
				flag = true;
			}
			if (!flag)
			{
				continue;
			}
			Stream stream = null;
			try
			{
				stream = _connector.Connect(i, 300);
				if (stream != null)
				{
					num++;
					var (account, text2) = Exchange(stream, text, i);
					if ((object)account != null && list.All((DiscordAccount a) => a.Id != account.Id))
					{
						list.Add(account);
					}
					else if (text2 != null)
					{
						list2.Add($"канал {i}: {text2}");
					}
				}
			}
			catch (Exception ex)
			{
				list2.Add($"канал {i}: {ex.GetType().Name}");
			}
			finally
			{
				try
				{
					stream?.Dispose();
				}
				catch
				{
				}
			}
		}
		if (list.Count > 0)
		{
			return new DiscordResult
			{
				Status = "found",
				PipesFound = num,
				Accounts = list
			};
		}
		if (num == 0)
		{
			return new DiscordResult
			{
				Status = "not_running",
				Reason = "Discord не запущен"
			};
		}
		return new DiscordResult
		{
			Status = "error",
			PipesFound = num,
			Reason = ((list2.Count > 0) ? string.Join("; ", list2) : "аккаунт не получен")
		};
	}

	internal static (DiscordAccount? Account, string? Error) Exchange(Stream stream, string clientId, int pipe)
	{
		byte[] array = DiscordIpc.Handshake(clientId);
		stream.Write(array, 0, array.Length);
		stream.Flush();
		using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(2000);
		try
		{
			byte[] array2 = ReadExact(stream, 8, cancellationTokenSource.Token);
			if (array2 == null)
			{
				return (Account: null, Error: "канал закрыт без ответа");
			}
			int opcode = BitConverter.ToInt32(array2, 0);
			int num = BitConverter.ToInt32(array2, 4);
			if (num < 0 || num > 65536)
			{
				return (Account: null, Error: "некорректная длина ответа");
			}
			byte[] array3 = ReadExact(stream, num, cancellationTokenSource.Token);
			if (array3 == null)
			{
				return (Account: null, Error: "ответ оборван");
			}
			return DiscordIpc.ParseResponse(opcode, array3, pipe);
		}
		catch (OperationCanceledException)
		{
			return (Account: null, Error: "нет ответа за 2 с");
		}
	}

	private static byte[]? ReadExact(Stream s, int n, CancellationToken ct)
	{
		byte[] array = new byte[n];
		int result;
		for (int i = 0; i < n; i += result)
		{
			result = s.ReadAsync(array.AsMemory(i, n - i), ct).AsTask().GetAwaiter()
				.GetResult();
			if (result == 0)
			{
				return null;
			}
		}
		return array;
	}
}
