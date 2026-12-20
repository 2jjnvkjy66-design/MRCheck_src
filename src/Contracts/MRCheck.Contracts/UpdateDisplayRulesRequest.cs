using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UpdateDisplayRulesRequest
{
	public IReadOnlyList<string> VerifiedPublishers { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> NoisePresentMarkers { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> NoiseAnyMarkers { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> VendorPublishers { get; set; } = Array.Empty<string>();

}
