using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using MRCheck.Client.Progress;
using MRCheck.Client.Services;
using MRCheck.Contracts;
using MRCheck.Core.Collectors;

namespace MRCheck.Client.ViewModels;

public sealed class CollectingViewModel : ViewModelBase
{
	private readonly INavigationService _navigation;

	private readonly CheckSessionState _session;

	private readonly IApiClient _api;

	private readonly ICollectionService _collection;

	private readonly IElevationService _elevation;

	private readonly MailScanHolder _mail;

	private readonly CollectionProgressModel _model = new CollectionProgressModel();

	private readonly IProgress<CollectorProgress> _progress;

	private ReportRequest? _report;

	[ObservableProperty]
	private double _progressValue;

	[ObservableProperty]
	private string _statusLabel = "";

	[ObservableProperty]
	private bool _pulse;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public double ProgressValue
	{
		get
		{
			return _progressValue;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_progressValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProgressValue);
				_progressValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProgressValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public string StatusLabel
	{
		get
		{
			return _statusLabel;
		}
		[MemberNotNull("_statusLabel")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_statusLabel, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.StatusLabel);
				_statusLabel = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.StatusLabel);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Pulse
	{
		get
		{
			return _pulse;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_pulse, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Pulse);
				_pulse = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Pulse);
			}
		}
	}

	public CollectingViewModel(INavigationService navigation, CheckSessionState session, IApiClient api, ICollectionService collection, IElevationService elevation, MailScanHolder mail)
	{
		_navigation = navigation;
		_session = session;
		_api = api;
		_collection = collection;
		_elevation = elevation;
		_mail = mail;
		_progress = new Progress<CollectorProgress>(OnCollectorProgress);
		_model.BeginPrepare();
		Refresh();
		RunAsync();
	}

	private async Task RunAsync()
	{
		_ = 1;
		try
		{
			_model.BeginPrepare();
			Refresh();
			IReadOnlyList<CollectionTask> readOnlyList = _session.Tasks ?? Array.Empty<CollectionTask>();
			_model.BeginCollect(readOnlyList.Select((CollectionTask t) => t.Id).ToList());
			Refresh();
			CollectionOutcome outcome = await _collection.CollectAsync(readOnlyList, _progress);
			_model.BeginFinish();
			Refresh();
			ReportMeta meta = MetaBuilder.Build(SystemInfo.Current(), DateTimeOffset.UtcNow, _elevation.IsAdministrator(), _session.Consent, _api.ConnectionRoute ?? LocalMode.RouteId);
			_report = ReportMapper.ToReportRequest(LocalMode.SessionToken, meta, outcome);
			await SubmitAsync();
		}
		catch (ApiException ex)
		{
			ShowCodeError(ex);
		}
		catch (Exception)
		{
			ShowConnectionError(delegate
			{
				RunAsync();
			});
		}
	}

	private async Task SubmitAsync()
	{
		try
		{
			// СЕТЕВОЙ РЕЖИМ (восстановлено): отправляем отчёт на сервер
			ReportRequest report = _report;
			ReportAcceptedResponse accepted = await _api.SubmitReportAsync(report);
			_model.Complete();
			Refresh();
			// Сохраняем копию того, что ушло на сервер
			string savedPath = await Task.Run(() => LocalMode.SaveReport(report));
			if ((object)_mail.Result != null)
			{
				_navigation.NavigateTo<MailCheckViewModel>();
			}
			else
			{
				_navigation.NavigateTo<CompletionViewModel>();
			}
			LocalMode.RevealInExplorer(savedPath);
		}
		catch (Exception)
		{
			ShowConnectionError(delegate
			{
				SubmitAsync();
			});
		}
	}

	private void OnCollectorProgress(CollectorProgress p)
	{
		CollectorStatus status = p.Status;
		if ((uint)(status - 1) <= 2u)
		{
			_model.CollectorFinished(p.TaskId);
			Refresh();
		}
	}

	private void Refresh()
	{
		ProgressView progressView = _model.Snapshot();
		ProgressValue = progressView.Fraction;
		StatusLabel = progressView.StatusLabel;
		Pulse = progressView.Pulse;
	}

	private void ShowConnectionError(Action retry)
	{
		Action retry2 = retry;
		_navigation.NavigateTo(new ErrorViewModel(ErrorKind.Network, "err.net.hero", "err.net.title", null, "err.net.card", "common.retry", delegate
		{
			_navigation.NavigateTo(this);
			retry2();
		}, "common.close", null, _api.ConnectionDiagnostics));
	}

	private void ShowCodeError(ApiException ex)
	{
		(string, string, string) tuple;
		switch (ex.Code)
		{
		case "code_expired":
		case "code_not_found":
			tuple = ("err.code.invalid.hero", "err.code.invalid.title", "err.code.invalid.card");
			break;
		case "schema_unsupported":
			tuple = ("err.code.schema.hero", "err.code.schema.title", "err.code.schema.card");
			break;
		default:
			tuple = ("err.code.generic.hero", "err.code.generic.title", "err.code.generic.card");
			break;
		}
		var (heroKey, titleKey, cardKey) = tuple;
		_navigation.NavigateTo(new ErrorViewModel(ErrorKind.Code, heroKey, titleKey, null, cardKey, "err.code.primary", delegate
		{
			_navigation.NavigateTo<CodeEntryViewModel>();
		}));
	}
}
