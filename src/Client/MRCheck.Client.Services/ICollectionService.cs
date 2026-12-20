using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MRCheck.Contracts;
using MRCheck.Core.Collectors;

namespace MRCheck.Client.Services;

public interface ICollectionService
{
	Task<CollectionOutcome> CollectAsync(IReadOnlyList<CollectionTask> tasks, IProgress<CollectorProgress>? progress, CancellationToken ct = default(CancellationToken));
}
