using System;
using System.Collections.Generic;
using System.IO;
using MRCheck.Core.Collectors.MailAccounts;

namespace MRCheck.Core.Collectors;

public sealed record CollectionContext
{
	public string? SteamPath { get; set; }

	public string HomeDir { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);


	public string PrefetchDir { get; set; } = "C:\\Windows\\Prefetch";


	public string RecycleRoot { get; set; } = "C:\\$Recycle.Bin";


	public string? CurrentUserSid { get; set; }

	public string DownloadsDir { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");


	public string DesktopDir { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);


	public string DocumentsDir { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.Personal);


	public string LocalAppDataDir { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);


	public string RoamingAppDataDir { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);


	public string UsnVolumeLetter { get; set; } = "C";


	public IReadOnlyList<string>? UsnNameFilters { get; set; }

	public IReadOnlyDictionary<string, object?>? TaskParams { get; set; }

	public IMailAccountsSink? MailSink { get; set; }
}
