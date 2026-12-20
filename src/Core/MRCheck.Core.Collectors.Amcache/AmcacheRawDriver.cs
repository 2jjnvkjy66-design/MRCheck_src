using System;

namespace MRCheck.Core.Collectors.Amcache;

public sealed record AmcacheRawDriver(string Name, bool? Signed, bool KernelMode, string? Company, string? Version, DateTime? SeenUtc);
