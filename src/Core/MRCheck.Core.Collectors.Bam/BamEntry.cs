using System;

namespace MRCheck.Core.Collectors.Bam;

public sealed record BamEntry
{
	public string Path { get; set; } = "";


	public bool PathMapped { get; set; }

	public string FileName { get; set; } = "";


	public string UserSid { get; set; } = "";


	public DateTimeOffset LastRun { get; set; }

	public bool Hidden { get; set; }

	public string? HiddenReason { get; set; }

	public bool IsSelf { get; set; }
}
