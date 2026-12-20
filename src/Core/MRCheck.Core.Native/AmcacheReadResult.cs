using System.Collections.Generic;
using MRCheck.Core.Collectors.Amcache;

namespace MRCheck.Core.Native;

public sealed record AmcacheReadResult(bool Available, string? Reason, string? Error, IReadOnlyList<AmcacheRawFile> Files, IReadOnlyList<AmcacheRawDriver> Drivers);
