using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using MRCheck.Client.Services;

namespace MRCheck.Client.ViewModels;

public sealed class ConsentViewModel : ViewModelBase
{
	private readonly INavigationService _navigation;

	private readonly CheckSessionState _session;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor("ContinueCommand")]
	private bool _agreed;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? continueCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? cancelCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	private RelayCommand? backCommand;

	public string GeneralDescription => ConsentContent.GeneralDescription;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Agreed
	{
		get
		{
			return _agreed;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_agreed, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Agreed);
				_agreed = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Agreed);
				ContinueCommand.NotifyCanExecuteChanged();
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ContinueCommand => continueCommand ?? (continueCommand = new RelayCommand(Continue, () => Agreed));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CancelCommand => cancelCommand ?? (cancelCommand = new RelayCommand(Cancel));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.3.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand BackCommand => backCommand ?? (backCommand = new RelayCommand(Back));

	public ConsentViewModel(INavigationService navigation, CheckSessionState session)
	{
		_navigation = navigation;
		_session = session;
	}

	[RelayCommand(CanExecute = "Agreed")]
	private void Continue()
	{
		_session.RecordConsent("consent-2026-12b");
		_navigation.NavigateTo<CollectingViewModel>();
	}

	[RelayCommand]
	private void Cancel()
	{
		Application.Current.Shutdown();
	}

	[RelayCommand]
	private void Back()
	{
		_navigation.NavigateTo<AccountConfirmViewModel>();
	}
}
