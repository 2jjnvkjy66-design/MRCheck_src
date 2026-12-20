using System;
using System.Collections.Generic;

namespace MRCheck.Contracts;

public sealed record Coverage
{
	public bool IsAdmin { get; set; }

	public bool Complete { get; set; }

	public bool UsnAvailable { get; set; }

	public double? UsnCoversHours { get; set; }

	public DateTimeOffset? UsnEarliest { get; set; }

	public DateTimeOffset? UsnLatest { get; set; }

	public bool UsnTruncated { get; set; }

	public bool PrefetchAccessible { get; set; }

	public bool RecycleAccessible { get; set; }

	public int CollectorsReported { get; set; }

	public IReadOnlyList<string> CollectorsFailed { get; set; } = Array.Empty<string>();


	public bool HwidReported { get; set; }

	public bool InventoryReported { get; set; }

	public bool UsbHistoryAvailable { get; set; }

	public bool VssAvailable { get; set; }

	public int VssSnapshotCount { get; set; }

	public DateTimeOffset? VssEarliest { get; set; }

	public DateTimeOffset? VssLatest { get; set; }

	public string? VssReason { get; set; }

	public bool NvidiaAvailable { get; set; }

	public int NvidiaTotal { get; set; }

	public int NvidiaHidden { get; set; }

	public string? NvidiaReason { get; set; }

	public bool SrumAvailable { get; set; }

	public int SrumTotalApps { get; set; }

	public int SrumHiddenApps { get; set; }

	public DateTimeOffset? SrumEarliest { get; set; }

	public DateTimeOffset? SrumLatest { get; set; }

	public string? SrumReason { get; set; }

	public bool DownloadsAvailable { get; set; }

	public int DownloadsTotal { get; set; }

	public int DownloadsHidden { get; set; }

	public int DownloadsWithMotw { get; set; }

	public DateTimeOffset? DownloadsFolderModified { get; set; }

	public string? DownloadsReason { get; set; }

	public bool AmcacheAvailable { get; set; }

	public int AmcacheTotal { get; set; }

	public int AmcacheHidden { get; set; }

	public int AmcacheAbsent { get; set; }

	public DateTimeOffset? AmcacheEarliest { get; set; }

	public DateTimeOffset? AmcacheLatest { get; set; }

	public int AmcacheDriversTotal { get; set; }

	public int AmcacheDriversUnsigned { get; set; }

	public string? AmcacheReason { get; set; }

	public bool BamAvailable { get; set; }

	public int BamTotal { get; set; }

	public int BamHidden { get; set; }

	public DateTimeOffset? BamEarliest { get; set; }

	public DateTimeOffset? BamLatest { get; set; }

	public bool BamDamPresent { get; set; }

	public string? BamReason { get; set; }

	public bool UserassistAvailable { get; set; }

	public int UserassistTotal { get; set; }

	public int UserassistHidden { get; set; }

	public DateTimeOffset? UserassistEarliest { get; set; }

	public DateTimeOffset? UserassistLatest { get; set; }

	public string? UserassistReason { get; set; }

	public bool PcaAvailable { get; set; }

	public int PcaTotal { get; set; }

	public int PcaHidden { get; set; }

	public int PcaAbsent { get; set; }

	public string? PcaReason { get; set; }

	public bool BrowserHistoryAvailable { get; set; }

	public int BrowserHistoryScanned { get; set; }

	public int BrowserHistoryMatched { get; set; }

	public int BrowserHistoryShown { get; set; }

	public bool BrowserHistoryCapped { get; set; }

	public int BrowserHistoryDirsVisited { get; set; }

	public bool BrowserHistoryBudgetExhausted { get; set; }

	public bool BrowserHistoryFirefoxUnverified { get; set; }

	public string? BrowserHistoryReason { get; set; }
}
