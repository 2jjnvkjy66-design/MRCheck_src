using System;
using System.Collections.Generic;
using MRCheck.Contracts;

namespace MRCheck.Client.Services;

public sealed class CheckSessionState
{
	public Consent? Consent { get; private set; }

	public string? Code { get; set; }

	public string? SessionToken { get; set; }

	public IReadOnlyList<CollectionTask>? Tasks { get; set; }

	public string? Steamid { get; set; }

	public string? PersonaName { get; set; }

	public bool ConsentOnSite { get; set; }

	public DateTimeOffset? SiteConsentAt { get; set; }

	public string? SiteConsentVersion { get; set; }

	public bool NotMineNotice { get; set; }

	public void RecordConsent(string textVersion)
	{
		Consent = new Consent
		{
			AcceptedAt = DateTimeOffset.UtcNow,
			TextVersion = textVersion
		};
	}

	public void RecordSiteConsent(DateTimeOffset acceptedAt, string textVersion)
	{
		Consent = new Consent
		{
			AcceptedAt = acceptedAt,
			TextVersion = textVersion
		};
	}

	public void ResetSession()
	{
		Code = null;
		SessionToken = null;
		Tasks = null;
		Steamid = null;
		PersonaName = null;
		ConsentOnSite = false;
		SiteConsentAt = null;
		SiteConsentVersion = null;
		Consent = null;
	}
}
