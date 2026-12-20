namespace MRCheck.Core.Collectors;

public sealed record CollectionTaskError
{
	public string Task { get; set; } = "";


	public string Error { get; set; } = "";

}
