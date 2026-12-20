namespace MRCheck.Core.Collectors.Pca;

public sealed record PcaEntry
{
	public string Path { get; set; } = "";


	public string FileName { get; set; } = "";


	public string Presence { get; set; } = "present";


	public bool OnSystemDrive { get; set; }

	public bool Hidden { get; set; }

	public string? HiddenReason { get; set; }

	public bool IsSelf { get; set; }
}
