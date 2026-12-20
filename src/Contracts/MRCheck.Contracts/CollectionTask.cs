namespace MRCheck.Contracts;

public sealed record CollectionTask
{
	public string Id { get; set; } = "";


	public string Title { get; set; } = "";


	public object? Params { get; set; }
}
