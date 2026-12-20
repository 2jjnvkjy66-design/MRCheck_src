using System;

namespace MRCheck.Contracts;

public sealed record ReportAcceptedResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public string Id { get; set; } = "";


	public string Steamid { get; set; } = "";


	public DateTimeOffset ReceivedAt { get; set; }
}
