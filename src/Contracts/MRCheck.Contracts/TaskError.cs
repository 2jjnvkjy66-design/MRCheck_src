namespace MRCheck.Contracts;

public sealed record TaskError
{
	public string Task { get; set; } = "";


	public string Error { get; set; } = "";

}
