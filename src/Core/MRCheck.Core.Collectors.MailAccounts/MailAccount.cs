using System.Collections.Generic;

namespace MRCheck.Core.Collectors.MailAccounts;

public sealed record MailAccount(string Email, string Provider, IReadOnlyList<string> Sources, IReadOnlyList<MailLocation> Locations);
