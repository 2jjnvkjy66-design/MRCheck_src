namespace MRCheck.Core.Collectors.BrowserHistory;

public readonly record struct BrowserMatch(string Rule, string Term)
{
	public const string RuleDomain = "domain";

	public const string RuleKeyword = "keyword";
}
