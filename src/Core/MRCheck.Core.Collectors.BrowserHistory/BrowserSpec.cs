namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record BrowserSpec(string Vendor, BrowserEngine Engine, BrowserBase Base, string RelativeDir, ProfileLayout Layout, string PathMarker, string Kind = "browser");
