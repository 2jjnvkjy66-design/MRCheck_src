using System;

namespace MRCheck.Contracts;

public sealed record UserdataFolderFact
{
	public string Accountid { get; set; } = "";


	public string? Steamid64 { get; set; }

	public DateTimeOffset? Modified { get; set; }

	public bool InShadowCopies { get; set; }

	public DateTimeOffset? ShadowEarliest { get; set; }

	public string Reason { get; set; } = "";

}
