using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using MRCheck.Contracts;
using MRCheck.Core.Collectors;
using MRCheck.Core.Steam;

namespace MRCheck.Client.Services;

[SupportedOSPlatform("windows")]
public sealed class CollectionService : ICollectionService
{
	private readonly MailScanHolder _mail;

	private static readonly Guid FolderIdDownloads = new Guid("374DE290-123F-4565-9164-39C4925E467B");

	public CollectionService(MailScanHolder mail)
	{
		_mail = mail;
	}

	public Task<CollectionOutcome> CollectAsync(IReadOnlyList<CollectionTask> tasks, IProgress<CollectorProgress>? progress, CancellationToken ct = default(CancellationToken))
	{
		IProgress<CollectorProgress> progress2 = progress;
		IReadOnlyList<CollectionTaskRequest> coreTasks = ReportMapper.ToCoreTasks(tasks);
		CollectionContext context = new CollectionContext
		{
			SteamPath = SteamPathLocator.Find(),
			CurrentUserSid = TryGetCurrentUserSid(),
			MailSink = _mail
		};
		string text = TryGetDownloadsPath();
		if (!string.IsNullOrEmpty(text))
		{
			context = context with
			{
				DownloadsDir = text
			};
		}
		CollectorRunner runner = CollectorRunner.CreateDefault();
		return Task.Run(() => runner.Run(coreTasks, context, progress2), ct);
	}

	private static string? TryGetCurrentUserSid()
	{
		try
		{
			return WindowsIdentity.GetCurrent().User?.Value;
		}
		catch
		{
			return null;
		}
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid rfid, uint dwFlags, nint hToken, out nint ppszPath);

	private static string? TryGetDownloadsPath()
	{
		nint ppszPath = IntPtr.Zero;
		try
		{
			if (SHGetKnownFolderPath(FolderIdDownloads, 0u, IntPtr.Zero, out ppszPath) != 0)
			{
				return null;
			}
			return Marshal.PtrToStringUni(ppszPath);
		}
		catch
		{
			return null;
		}
		finally
		{
			if (ppszPath != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(ppszPath);
			}
		}
	}
}
