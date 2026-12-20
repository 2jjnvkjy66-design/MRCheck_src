using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UpdateBrowserHistoryRulesRequest
{
	public IReadOnlyList<string> Domains { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> DenyDomains { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> Keywords { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> DenyTitlePhrases { get; set; } = Array.Empty<string>();


	public string MatchMode { get; set; } = "host_and_title";

}
