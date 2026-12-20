namespace MRCheck.Contracts;

public sealed record SetActiveRequest
{
	public bool IsActive { get; set; }
}
