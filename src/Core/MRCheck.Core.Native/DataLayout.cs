using System.Collections.Generic;

namespace MRCheck.Core.Native;

internal sealed record DataLayout(IReadOnlyList<DataRun> Runs, long RealSize, long InitializedSize);
