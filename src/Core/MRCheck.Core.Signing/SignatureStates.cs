namespace MRCheck.Core.Signing;

public static class SignatureStates
{
	public const string Unsigned = "unsigned";

	public const string Verified = "verified";

	public const string Unverified = "unverified";

	public const string NotChecked = "not_checked";

	public const string Error = "error";

	public const string ReasonBadDigest = "bad_digest";

	public const string ReasonUntrustedRoot = "untrusted_root";

	public const string ReasonChain = "chain";

	public const string ReasonExpired = "expired";

	public const string ReasonOther = "other";

	public const string ReasonSize = "size";

	public const string ReasonTimeout = "timeout";

	public const string ReasonBudget = "budget";
}
