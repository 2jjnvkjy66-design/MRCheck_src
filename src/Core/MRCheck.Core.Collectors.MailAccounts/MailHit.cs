namespace MRCheck.Core.Collectors.MailAccounts;

public sealed record MailHit(string Browser, string Profile, string ProfileDir, string Source, string Email, string? LoginHost = null, bool EdgeAccount = false);
