using System;

namespace MRCheck.Contracts;

public sealed record ReportMeta
{
	public string? ToolVersion { get; set; }

	public DateTimeOffset? GeneratedAt { get; set; }

	public string? Hostname { get; set; }

	public string? Username { get; set; }

	public bool? IsAdmin { get; set; }

	public string? Platform { get; set; }

	public string? ConnectionRoute { get; set; }

	public Consent? Consent { get; set; }
}
