using System.Collections.Generic;

namespace MRCheck.Core.Collectors.BrowserHistory;

public sealed record DiscoveryResult(IReadOnlyList<DiscoveredDb> Databases, int DirsVisited, bool BudgetExhausted);
