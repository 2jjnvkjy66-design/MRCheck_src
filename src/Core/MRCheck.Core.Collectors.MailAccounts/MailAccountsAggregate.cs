using System;
using System.Collections.Generic;
using MRCheck.Contracts;

namespace MRCheck.Core.Collectors.MailAccounts;

public sealed record MailAccountsAggregate
{
	public bool Available { get; set; }

	public string? Reason { get; set; }

	public IReadOnlyList<string> Browsers { get; set; } = Array.Empty<string>();


	public int ProfilesScanned { get; set; }

	public int AccountsShown { get; set; }

	public IReadOnlyDictionary<string, int> ByProvider { get; set; } = new Dictionary<string, int>();


	public IReadOnlyDictionary<string, int> BySource { get; set; } = new Dictionary<string, int>();


	public int AutofillOnly { get; set; }

	public int AddressesTotal { get; set; }

	public bool GoogleLoginNotInAccountInfo { get; set; }

	public int ReadErrors { get; set; }

	public IReadOnlyList<MailIdentityHash> Identities { get; set; } = Array.Empty<MailIdentityHash>();

}
