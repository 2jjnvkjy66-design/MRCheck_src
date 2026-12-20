using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record UpdateCollectionParamsRequest
{
	public IReadOnlyList<string> NvidiaNoiseFilters { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> SrumNoiseFilters { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> AmcacheNoiseFilters { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> BamNoiseFilters { get; set; } = Array.Empty<string>();


	public IReadOnlyList<string> UserAssistNoiseFilters { get; set; } = Array.Empty<string>();


	public long MaxSignatureBytes { get; set; }

	public int SignatureBudgetMs { get; set; }

	public int SignatureTimeoutMs { get; set; }

	public int MaxSignatureFiles { get; set; }
}
