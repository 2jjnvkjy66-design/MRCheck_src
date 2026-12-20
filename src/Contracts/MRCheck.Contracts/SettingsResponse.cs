namespace MRCheck.Contracts;

public sealed record SettingsResponse
{
	public string SchemaVersion { get; set; } = "1.0";


	public DisplayRules DisplayRules { get; set; } = new DisplayRules();


	public DisplayRules DisplayRulesDefaults { get; set; } = new DisplayRules();


	public CollectionParams CollectionParams { get; set; } = new CollectionParams();


	public CollectionParams CollectionParamsDefaults { get; set; } = new CollectionParams();


	public AiSummaryRules AiSummaryRules { get; set; } = new AiSummaryRules();


	public AiSummaryRules AiSummaryRulesDefaults { get; set; } = new AiSummaryRules();


	public string AiProvider { get; set; } = "";


	public string AiModel { get; set; } = "";


	public BrowserHistoryRules? BrowserHistoryRules { get; set; }

	public BrowserHistoryRules? BrowserHistoryRulesDefaults { get; set; }

	public MailSearchRules? MailSearch { get; set; }

	public MailSearchRules? MailSearchDefaults { get; set; }

	public BanThresholds BanThresholds { get; set; } = new BanThresholds();


	public BanThresholds BanThresholdsDefaults { get; set; } = new BanThresholds();


	public HwidParams HwidParams { get; set; } = new HwidParams();


	public HwidParams HwidParamsDefaults { get; set; } = new HwidParams();


	public UsbSignalsRules? UsbSignals { get; set; }

	public UsbSignalsRules? UsbSignalsDefaults { get; set; }

	public string UsbIdsVersion { get; set; } = "";


	public ClientRules ClientRules { get; set; } = new ClientRules();


	public ClientRules ClientRulesDefaults { get; set; } = new ClientRules();


	public AiProxyRules? AiProxy { get; set; }

	public IdentityRules? Identity { get; set; }

	public IdentityRules? IdentityDefaults { get; set; }

	public AccessRules AccessRules { get; set; } = new AccessRules();


	public AccessRules AccessRulesDefaults { get; set; } = new AccessRules();

}
