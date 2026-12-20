using System;
using System.Collections.Generic;

namespace MRCheck.Core.Collectors.MailAccounts;

public sealed record MailScanResult(IReadOnlyList<MailAccount> Accounts, IReadOnlyList<string> Keywords, MailAccountsAggregate Aggregate)
{
	public IReadOnlyList<MailAddressSeen> AllAddresses { get; set; } = Array.Empty<MailAddressSeen>();


	public string? LookupUrl { get; set; }

	public int? DoneDelaySeconds { get; set; }
}
