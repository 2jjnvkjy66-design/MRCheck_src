using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors;

public sealed record CollectionOutcome
{
	public IReadOnlyDictionary<string, object> Collected { get; set; } = new Dictionary<string, object>();


	public IReadOnlyList<CollectionTaskError> TaskErrors { get; set; } = Array.Empty<CollectionTaskError>();

}
