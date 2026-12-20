namespace MRCheck.Contracts;

public sealed record ErrorBody
{
	public string Code { get; set; } = "";


	public string Message { get; set; } = "";

}
