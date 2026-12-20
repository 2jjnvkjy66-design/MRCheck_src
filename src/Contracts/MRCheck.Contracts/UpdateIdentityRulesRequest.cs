namespace MRCheck.Contracts;

public sealed record UpdateIdentityRulesRequest
{
	public bool CollectMsAccount { get; set; }
}
