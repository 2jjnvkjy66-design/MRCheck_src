using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.Input;
using MRCheck.Client.Localization;
using MRCheck.Client.Services;

namespace MRCheck.Client.ViewModels;

public sealed class AccountConfirmViewModel : ViewModelBase
{
	private readonly INavigationService _navigation;

	private readonly CheckSessionState _session;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? startCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? notMineCommand;

	public string AccountLine => FormatAccount(_session.PersonaName, _session.Steamid);

	public bool ConsentOnSite => _session.ConsentOnSite;

	public string ConsentNote => Loc.Current[ConsentOnSite ? "account.consentOnSite" : "account.consentInApp"];

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand StartCommand => startCommand ?? (startCommand = new RelayCommand(Start));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NotMineCommand => notMineCommand ?? (notMineCommand = new RelayCommand(NotMine));

	public AccountConfirmViewModel(INavigationService navigation, CheckSessionState session)
	{
		_navigation = navigation;
		_session = session;
		Loc.Current.LanguageChanged += delegate
		{
			OnPropertyChanged("ConsentNote");
		};
	}

	public static string FormatAccount(string? personaName, string? steamid)
	{
		string text = steamid ?? "";
		if (!string.IsNullOrWhiteSpace(personaName))
		{
			return personaName.Trim() + " (" + text + ")";
		}
		return text;
	}

	[RelayCommand]
	private void Start()
	{
		if (_session.ConsentOnSite)
		{
			DateTimeOffset? siteConsentAt = _session.SiteConsentAt;
			if (siteConsentAt.HasValue)
			{
				DateTimeOffset valueOrDefault = siteConsentAt.GetValueOrDefault();
				string siteConsentVersion = _session.SiteConsentVersion;
				if (siteConsentVersion != null)
				{
					_session.RecordSiteConsent(valueOrDefault, siteConsentVersion);
					_navigation.NavigateTo<CollectingViewModel>();
					return;
				}
			}
		}
		_navigation.NavigateTo<ConsentViewModel>();
	}

	[RelayCommand]
	private void NotMine()
	{
		_session.ResetSession();
		_session.NotMineNotice = true;
		_navigation.NavigateTo<CodeEntryViewModel>();
	}
}
