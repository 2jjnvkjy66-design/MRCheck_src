using System;

namespace MRCheck.Core.Collectors.Vss;

public sealed record VssUserdataNoStructure
{
	public string Accountid { get; set; } = "";


	public string Steamid64 { get; set; } = "";


	public DateTimeOffset? ShadowEarliest { get; set; }
}
