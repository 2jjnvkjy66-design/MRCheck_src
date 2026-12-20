using System;

namespace MRCheck.Contracts;

public sealed record ManualAccessResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string Code { get; set; } = "";


	public DateTimeOffset CodeExpiresAt { get; set; }

	public string DownloadPath { get; set; } = "";


	public DateTimeOffset DownloadExpiresAt { get; set; }
}
