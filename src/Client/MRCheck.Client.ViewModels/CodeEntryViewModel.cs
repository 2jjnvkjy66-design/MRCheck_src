using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using MRCheck.Client.Localization;
using MRCheck.Client.Services;
using MRCheck.Contracts;

namespace MRCheck.Client.ViewModels;

public sealed class CodeEntryViewModel : ViewModelBase
{
	private static readonly Regex Format = new Regex("^[A-Z0-9]{8}$", RegexOptions.Compiled);

	private readonly INavigationService _navigation;

	private readonly CheckSessionState _session;

	private readonly IApiClient _api;

	private bool _resolved;

	private string _continueKey = "common.continue";

	private string? _statusKey;

	private bool _updateActive;

	private string? _updateUrl;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor("ContinueCommand")]
	[NotifyPropertyChangedFor("ValidationMessage")]
	private string _code = "";

	[ObservableProperty]
	[NotifyCanExecuteChangedFor("ContinueCommand")]
	private bool _isBusy;

	[ObservableProperty]
	private string _continueLabel = "";

	[ObservableProperty]
	private string _statusMessage = "";

	[ObservableProperty]
	private bool _showStatus;

	[ObservableProperty]
	private string _diagnostics = "";

	[ObservableProperty]
	private string _updateNotice = "";

	[ObservableProperty]
	private bool _showUpdateNotice;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private AsyncRelayCommand? continueCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? closeCommand;

	private string NormalizedCode => (Code ?? "").Trim().ToUpperInvariant();

	private bool CanContinue
	{
		get
		{
			if (!IsBusy)
			{
				return NormalizedCode.Length > 0;
			}
			return false;
		}
	}

	public string? ValidationMessage
	{
		get
		{
			if (!string.IsNullOrEmpty(Code) && !Format.IsMatch(NormalizedCode))
			{
				return Loc.Current["code.validation"];
			}
			return null;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public string Code
	{
		get
		{
			return _code;
		}
		[MemberNotNull("_code")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_code, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Code);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ValidationMessage);
				_code = value;
				OnCodeChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Code);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ValidationMessage);
				ContinueCommand.NotifyCanExecuteChanged();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isBusy, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBusy);
				_isBusy = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBusy);
				ContinueCommand.NotifyCanExecuteChanged();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public string ContinueLabel
	{
		get
		{
			return _continueLabel;
		}
		[MemberNotNull("_continueLabel")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_continueLabel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ContinueLabel);
				_continueLabel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ContinueLabel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public string StatusMessage
	{
		get
		{
			return _statusMessage;
		}
		[MemberNotNull("_statusMessage")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusMessage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusMessage);
				_statusMessage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusMessage);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowStatus
	{
		get
		{
			return _showStatus;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showStatus, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowStatus);
				_showStatus = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowStatus);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public string Diagnostics
	{
		get
		{
			return _diagnostics;
		}
		[MemberNotNull("_diagnostics")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_diagnostics, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Diagnostics);
				_diagnostics = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Diagnostics);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public string UpdateNotice
	{
		get
		{
			return _updateNotice;
		}
		[MemberNotNull("_updateNotice")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_updateNotice, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UpdateNotice);
				_updateNotice = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UpdateNotice);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowUpdateNotice
	{
		get
		{
			return _showUpdateNotice;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showUpdateNotice, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowUpdateNotice);
				_showUpdateNotice = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowUpdateNotice);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ContinueCommand => continueCommand ?? (continueCommand = new AsyncRelayCommand(Continue, () => CanContinue));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CloseCommand => closeCommand ?? (closeCommand = new RelayCommand(Close));

	public CodeEntryViewModel(INavigationService navigation, CheckSessionState session, IApiClient api)
	{
		_navigation = navigation;
		_session = session;
		_api = api;
		_code = session.Code ?? "";
		if (session.NotMineNotice)
		{
			session.NotMineNotice = false;
			_statusKey = "code.notMine";
			_showStatus = true;
		}
		ReLocalize();
		Loc.Current.LanguageChanged += ReLocalize;
	}

	private void ReLocalize()
	{
		ContinueLabel = Loc.Current[_continueKey];
		StatusMessage = ((_statusKey == null) ? "" : Loc.Current[_statusKey]);
		if (_updateActive)
		{
			string text = Loc.Current["code.update"];
			UpdateNotice = (string.IsNullOrEmpty(_updateUrl) ? text : (text + "\n" + _updateUrl));
		}
		else
		{
			UpdateNotice = "";
		}
		OnPropertyChanged("ValidationMessage");
	}

	[RelayCommand(CanExecute = "CanContinue")]
	private async Task Continue()
	{
		_session.Code = NormalizedCode;
		IsBusy = true;
		ShowStatus = false;
		Diagnostics = "";
		try
		{
			// СЕТЕВОЙ РЕЖИМ (восстановлено): обмен кода на сессию через сервер
			SessionResponse session = await _api.ExchangeSessionAsync(NormalizedCode);
			_session.SessionToken = session.SessionToken;
			_session.Tasks = session.Tasks;
			_session.Steamid = (session.Steamid == "") ? null : session.Steamid;
			_session.PersonaName = session.PersonaName;
			_session.ConsentOnSite = session.ConsentOnSite;
			_session.SiteConsentAt = session.ConsentAcceptedAt;
			_session.SiteConsentVersion = session.ConsentTextVersion;
			if (session.ClientUpdate != null)
			{
				_updateActive = true;
				_updateUrl = session.ClientUpdate.DownloadUrl;
			}
			_navigation.NavigateTo<ConsentViewModel>();
		}
		catch (ApiException ex)
		{
			string statusKey;
			switch (ex.Code)
			{
			case "code_expired":
			case "code_not_found":
				statusKey = "code.err.invalid";
				break;
			case "schema_unsupported":
				statusKey = "code.err.schema";
				break;
			case "too_many_requests":
				statusKey = "code.err.tooMany";
				break;
			default:
				statusKey = "code.err.generic";
				break;
			}
			_statusKey = statusKey;
			ShowStatus = true;
			ReLocalize();
		}
		catch (Exception ex2)
		{
			Diagnostics = ((ex2 is BackendUnreachableException ex3) ? ex3.Diagnostics : _api.ConnectionDiagnostics);
			_statusKey = "net.err.inline";
			ShowStatus = true;
			ReLocalize();
		}
		finally
		{
			IsBusy = false;
		}
	}

	[RelayCommand]
	private void Close()
	{
		Application.Current.Shutdown();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	private void OnCodeChanged(string value)
	{
		if (_resolved)
		{
			_resolved = false;
			_continueKey = "common.continue";
			_updateActive = false;
			ShowUpdateNotice = false;
			ShowStatus = false;
			_statusKey = null;
			ReLocalize();
		}
	}
}
