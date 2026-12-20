using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record MailIdentityLink
{
	public string Mask { get; set; } = "";


	public IReadOnlyList<MsAccountMatch> Matches { get; set; } = Array.Empty<MsAccountMatch>();

}
