using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using MRCheck.Core.Collectors.Amcache;
using MRCheck.Core.Collectors.Bam;
using MRCheck.Core.Collectors.BrowserDownloads;
using MRCheck.Core.Collectors.BrowserHistory;
using MRCheck.Core.Collectors.Discord;
using MRCheck.Core.Collectors.Downloads;
using MRCheck.Core.Collectors.Eac;
using MRCheck.Core.Collectors.Hwid;
using MRCheck.Core.Collectors.Inventory;
using MRCheck.Core.Collectors.MailAccounts;
using MRCheck.Core.Collectors.Nvidia;
using MRCheck.Core.Collectors.Pca;
using MRCheck.Core.Collectors.Prefetch;
using MRCheck.Core.Collectors.RecycleBin;
using MRCheck.Core.Collectors.Rust;
using MRCheck.Core.Collectors.Srum;
using MRCheck.Core.Collectors.SteamFiles;
using MRCheck.Core.Collectors.SteamRegistry;
using MRCheck.Core.Collectors.Usb;
using MRCheck.Core.Collectors.UserAssist;
using MRCheck.Core.Collectors.Usn;
using MRCheck.Core.Collectors.Vss;
using MRCheck.Core.Collectors.Windows;

namespace MRCheck.Core.Collectors;

public sealed class CollectorRunner
{
	private readonly Dictionary<string, IArtifactCollector> _byTaskId;

	public CollectorRunner(IEnumerable<IArtifactCollector> collectors)
	{
		_byTaskId = new Dictionary<string, IArtifactCollector>(StringComparer.Ordinal);
		foreach (IArtifactCollector collector in collectors)
		{
			_byTaskId[collector.TaskId] = collector;
		}
	}

	public CollectionOutcome Run(IEnumerable<CollectionTaskRequest> tasks, CollectionContext context, IProgress<CollectorProgress>? progress = null)
	{
		IReadOnlyList<CollectionTaskRequest> readOnlyList = (tasks as IReadOnlyList<CollectionTaskRequest>) ?? tasks.ToList();
		int count = readOnlyList.Count;
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		List<CollectionTaskError> list = new List<CollectionTaskError>();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			CollectionTaskRequest collectionTaskRequest = readOnlyList[i];
			int index = i + 1;
			if (!_byTaskId.TryGetValue(collectionTaskRequest.Id, out IArtifactCollector value))
			{
				progress?.Report(new CollectorProgress
				{
					TaskId = collectionTaskRequest.Id,
					Index = index,
					Total = count,
					Status = CollectorStatus.Skipped
				});
				continue;
			}
			progress?.Report(new CollectorProgress
			{
				TaskId = collectionTaskRequest.Id,
				Index = index,
				Total = count,
				Status = CollectorStatus.Started
			});
			CollectionContext context2 = context with
			{
				TaskParams = collectionTaskRequest.Params
			};
			try
			{
				dictionary[collectionTaskRequest.Id] = value.Collect(context2);
				progress?.Report(new CollectorProgress
				{
					TaskId = collectionTaskRequest.Id,
					Index = index,
					Total = count,
					Status = CollectorStatus.Completed
				});
			}
			catch (Exception ex)
			{
				list.Add(new CollectionTaskError
				{
					Task = collectionTaskRequest.Id,
					Error = ex.Message
				});
				progress?.Report(new CollectorProgress
				{
					TaskId = collectionTaskRequest.Id,
					Index = index,
					Total = count,
					Status = CollectorStatus.Failed
				});
			}
		}
		return new CollectionOutcome
		{
			Collected = dictionary,
			TaskErrors = list
		};
	}

	[SupportedOSPlatform("windows")]
	public static CollectorRunner CreateDefault()
	{
		return new CollectorRunner(new IArtifactCollector[23]
		{
			new SteamFilesCollector(),
			new SteamRegistryCollector(),
			new WindowsInfoCollector(),
			new RustCollector(),
			new PrefetchCollector(),
			new RecycleBinCollector(),
			new EacCollector(),
			new UsnJournalCollector(),
			new HwidCollector(),
			new InventoryCollector(),
			new UsbHistoryCollector(),
			new VssCollector(),
			new NvidiaAppTimestampsCollector(),
			new SrumCollector(),
			new DownloadsCollector(),
			new AmcacheCollector(),
			new BamCollector(),
			new UserAssistCollector(),
			new PcaCollector(),
			new BrowserHistoryCollector(),
			new BrowserDownloadsCollector(),
			new MailAccountsCollector(),
			new DiscordCollector()
		});
	}
}
