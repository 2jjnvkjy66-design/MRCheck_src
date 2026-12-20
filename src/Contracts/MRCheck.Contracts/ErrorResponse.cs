namespace MRCheck.Contracts;

public sealed record ErrorResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public ErrorBody Error { get; set; } = new ErrorBody();

}
