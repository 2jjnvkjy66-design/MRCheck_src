using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record RelatedCheck
{
	public string CheckId { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset CreatedAt { get; set; }

	public int Strength { get; set; }

	public string StrengthBand { get; set; } = "";


	public IReadOnlyList<RelatedComponent> MatchedComponents { get; set; } = Array.Empty<RelatedComponent>();


	public bool ReinstallSuspected { get; set; }

	public bool MachineguidChangedNoReinstall { get; set; }

	public string? Note { get; set; }
}
