using System;

namespace MRCheck.Core.Collectors.Amcache;

public sealed record AmcacheRawFile(string Path, string? Sha1, long Size, string? Publisher, string? ProductName, string? BinaryType, string? ProgramId, DateTime? SeenUtc, string? LinkDateRaw);
