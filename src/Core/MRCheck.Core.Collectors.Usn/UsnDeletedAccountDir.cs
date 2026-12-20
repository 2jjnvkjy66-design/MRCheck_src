using System;

namespace MRCheck.Core.Collectors.Usn;

public sealed record UsnDeletedAccountDir
{
	public string Accountid { get; set; } = "";


	public string? Steamid64 { get; set; }

	public DateTimeOffset? Timestamp { get; set; }

	public double? HoursAgo { get; set; }
}
