namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record DiscoveredDb(string Vendor, string Profile, string Kind, BrowserEngine Engine, string DbPath);
