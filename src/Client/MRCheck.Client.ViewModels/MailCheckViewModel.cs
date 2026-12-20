using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using MRCheck.Client.Services;
using MRCheck.Core.Collectors.MailAccounts;

namespace MRCheck.Client.ViewModels;

public sealed class MailCheckViewModel : ViewModelBase
{
	public const int DefaultDoneDelaySeconds = 60;

	private readonly INavigationService _navigation;

	private readonly IReadOnlyList<string> _allEmails;

	private readonly DispatcherTimer? _timer;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsCountingDown")]
	[NotifyCanExecuteChangedFor("DoneCommand")]
	private int _secondsLeft;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsAuthorizedTab")]
	private bool _isAllTab;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? showAuthorizedCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? showAllCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? copyAllCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? doneCommand;

	public bool IsCountingDown => SecondsLeft > 0;

	public ObservableCollection<MailRowViewModel> Accounts { get; } = new ObservableCollection<MailRowViewModel>();


	public ObservableCollection<MailAddressRowViewModel> AllAddresses { get; } = new ObservableCollection<MailAddressRowViewModel>();


	public bool IsEmpty { get; }

	public bool IsAllEmpty { get; }

	public bool IsAuthorizedTab => !IsAllTab;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public int SecondsLeft
	{
		get
		{
			return _secondsLeft;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_secondsLeft, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SecondsLeft);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCountingDown);
				_secondsLeft = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SecondsLeft);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCountingDown);
				DoneCommand.NotifyCanExecuteChanged();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAllTab
	{
		get
		{
			return _isAllTab;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAllTab, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAllTab);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAuthorizedTab);
				_isAllTab = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAllTab);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAuthorizedTab);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowAuthorizedCommand => showAuthorizedCommand ?? (showAuthorizedCommand = new RelayCommand(ShowAuthorized));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ShowAllCommand => showAllCommand ?? (showAllCommand = new RelayCommand(ShowAll));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CopyAllCommand => copyAllCommand ?? (copyAllCommand = new RelayCommand(CopyAll));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand DoneCommand => doneCommand ?? (doneCommand = new RelayCommand(Done, CanDone));

	public MailCheckViewModel(INavigationService navigation, MailScanHolder holder)
	{
		_navigation = navigation;
		MailScanResult result = holder.Result;
		IReadOnlyList<string> keywords = result?.Keywords ?? Array.Empty<string>();
		string template = result?.LookupUrl;
		string lookupHost = "";
		bool perAddress = false;
		if (template != null && template.Contains("{email}", StringComparison.Ordinal) && Uri.TryCreate(MailSearchLinks.Lookup(template, null), UriKind.Absolute, out Uri result2))
		{
			lookupHost = result2.Host;
			perAddress = true;
		}
		foreach (MailAccount item in result?.Accounts ?? Array.Empty<MailAccount>())
		{
			string url = MailSearchLinks.ForAccount(item, keywords);
			if (url != null)
			{
				MailLocation where = item.Locations.FirstOrDefault();
				Accounts.Add(new MailRowViewModel
				{
					Email = item.Email,
					Browser = (((object)where == null) ? "" : LocationLabel(where)),
					OpenCommand = new RelayCommand(delegate
					{
						BrowserLauncher.Open(url, where?.Browser, where?.ProfileDir);
					}),
					HasLookup = perAddress,
					LookupHost = lookupHost,
					LookupCommand = LookupFor(item.Email)
				});
			}
		}
		IReadOnlyList<MailAddressSeen> readOnlyList = result?.AllAddresses ?? Array.Empty<MailAddressSeen>();
		_allEmails = readOnlyList.Select((MailAddressSeen a) => a.Email).ToList();
		foreach (MailAddressSeen a2 in readOnlyList)
		{
			AllAddresses.Add(new MailAddressRowViewModel
			{
				Email = a2.Email,
				Browser = string.Join(", ", a2.Browsers),
				CopyCommand = new RelayCommand(delegate
				{
					Copy(a2.Email);
				}),
				HasLookup = perAddress,
				LookupHost = lookupHost,
				LookupCommand = LookupFor(a2.Email)
			});
		}
		IsEmpty = Accounts.Count == 0;
		IsAllEmpty = AllAddresses.Count == 0;
		SecondsLeft = ((!IsEmpty || !IsAllEmpty) ? Math.Max(0, (result?.DoneDelaySeconds).GetValueOrDefault(60)) : 0);
		if (SecondsLeft > 0)
		{
			_timer = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(1.0)
			};
			_timer.Tick += delegate
			{
				Tick();
			};
			_timer.Start();
		}
		IRelayCommand LookupFor(string email)
		{
			string email2 = email;
			return new RelayCommand(delegate
			{
				if (perAddress)
				{
					BrowserLauncher.Open(MailSearchLinks.Lookup(template, email2), null, null);
				}
			});
		}
	}

	internal void Tick()
	{
		if (SecondsLeft > 0)
		{
			SecondsLeft--;
		}
		if (SecondsLeft == 0)
		{
			_timer?.Stop();
		}
	}

	[RelayCommand]
	private void ShowAuthorized()
	{
		IsAllTab = false;
	}

	[RelayCommand]
	private void ShowAll()
	{
		IsAllTab = true;
	}

	[RelayCommand]
	private void CopyAll()
	{
		Copy(string.Join(Environment.NewLine, _allEmails));
	}

	[RelayCommand(CanExecute = "CanDone")]
	private void Done()
	{
		_navigation.NavigateTo<CompletionViewModel>();
	}

	private bool CanDone()
	{
		return SecondsLeft == 0;
	}

	private static void Copy(string text)
	{
		if (text.Length == 0)
		{
			return;
		}
		try
		{
			Clipboard.SetText(text);
		}
		catch
		{
		}
	}

	private static string LocationLabel(MailLocation l)
	{
		if (l.ProfileDir.Length != 0 && !(l.ProfileDir == "Default"))
		{
			return l.Browser + " / " + l.Profile;
		}
		return l.Browser;
	}
}
