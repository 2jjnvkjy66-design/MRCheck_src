using System.Collections.Generic;

namespace MRCheck.Core.Collectors;

public sealed record CollectionTaskRequest
{
	public string Id { get; set; } = "";


	public IReadOnlyDictionary<string, object?>? Params { get; set; }
}
