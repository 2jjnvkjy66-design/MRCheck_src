namespace MRCheck.Client.Progress;

public sealed record ProgressView
{
	public double Fraction { get; set; }

	public int CompletedCollectors { get; set; }

	public int TotalCollectors { get; set; }

	public ProgressPhase Phase { get; set; }

	public string StatusLabel { get; set; } = "";


	public bool Pulse { get; set; }
}
