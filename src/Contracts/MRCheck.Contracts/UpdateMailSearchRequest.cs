using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UpdateMailSearchRequest
{
	public bool Enabled { get; set; } = true;


	public IReadOnlyList<string> Keywords { get; set; } = Array.Empty<string>();


	public string LookupUrl { get; set; } = "";


	public int DoneDelaySeconds { get; set; } = 60;


	public bool LinkIdentities { get; set; } = true;

}
