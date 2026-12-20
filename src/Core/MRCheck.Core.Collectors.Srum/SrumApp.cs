using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.Srum;

public sealed record SrumApp
{
	public string Path { get; set; } = "";


	public bool PathMapped { get; set; }

	public string FileName { get; set; } = "";


	public string UserSid { get; set; } = "";


	public DateTimeOffset FirstActive { get; set; }

	public DateTimeOffset LastActive { get; set; }

	public int ActiveDays { get; set; }

	public long TotalBytesSent { get; set; }

	public long TotalBytesRecvd { get; set; }

	public bool HasNetwork { get; set; }

	public bool Hidden { get; set; }

	public string? HiddenReason { get; set; }

	public bool IsSelf { get; set; }

	public IReadOnlyList<SrumDay> Days { get; set; } = Array.Empty<SrumDay>();

}
