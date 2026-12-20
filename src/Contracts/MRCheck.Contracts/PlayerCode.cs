using System;

namespace MRCheck.Contracts;

public sealed record PlayerCode
{
	public string Code { get; set; } = "";


	public DateTimeOffset ExpiresAt { get; set; }

	public string DownloadPath { get; set; } = "";


	public string DownloadToken { get; set; } = "";


	public DateTimeOffset DownloadExpiresAt { get; set; }

	public bool DownloadsExhausted { get; set; }

	public bool DownloadLinkRenewable { get; set; }
}
