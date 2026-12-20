using System.Collections.Generic;

namespace MRCheck.Core.Native;

public sealed record UsnChunk(long NextUsn, IReadOnlyList<UsnRecord> Records);
