namespace MRCheck.Contracts;

public sealed record AssignmentResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public AssignmentItem Assignment { get; set; } = new AssignmentItem();

}
