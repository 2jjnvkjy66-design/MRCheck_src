namespace MRCheck.Contracts;

public sealed record RelatedComponent
{
	public string Kind { get; set; } = "";


	public string Label { get; set; } = "";


	public int Count { get; set; } = 1;

}
