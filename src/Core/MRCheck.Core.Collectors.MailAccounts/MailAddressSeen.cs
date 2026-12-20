using System.Collections.Generic;

namespace MRCheck.Core.Collectors.MailAccounts;

public sealed record MailAddressSeen(string Email, IReadOnlyList<string> Browsers);
