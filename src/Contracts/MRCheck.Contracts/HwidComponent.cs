namespace MRCheck.Contracts;

public sealed record HwidComponent
{
	public string Kind { get; set; } = "";


	public string? Value { get; set; }

	public string Label { get; set; } = "";

}
