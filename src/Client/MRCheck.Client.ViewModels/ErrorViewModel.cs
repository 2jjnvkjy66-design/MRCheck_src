using System;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using MRCheck.Client.Localization;

namespace MRCheck.Client.ViewModels;

public sealed class ErrorViewModel : ViewModelBase
{
	private readonly string _heroKey;

	private readonly string _titleKey;

	private readonly string? _paragraphKey;

	private readonly string _cardKey;

	private readonly string _primaryKey;

	private readonly string _secondaryKey;

	public ErrorKind Kind { get; }

	public string HeroLabel => Loc.Current[_heroKey];

	public string Title => Loc.Current[_titleKey];

	public string? Paragraph
	{
		get
		{
			if (_paragraphKey != null)
			{
				return Loc.Current[_paragraphKey];
			}
			return null;
		}
	}

	public string CardText => Loc.Current[_cardKey];

	public string PrimaryLabel => Loc.Current[_primaryKey];

	public string SecondaryLabel => Loc.Current[_secondaryKey];

	public string Diagnostics { get; }

	public IRelayCommand PrimaryCommand { get; }

	public IRelayCommand SecondaryCommand { get; }

	public ErrorViewModel(ErrorKind kind, string heroKey, string titleKey, string? paragraphKey, string cardKey, string primaryKey, Action primaryAction, string secondaryKey = "common.close", Action? secondaryAction = null, string? diagnostics = null)
	{
		Diagnostics = diagnostics ?? "";
		Kind = kind;
		_heroKey = heroKey;
		_titleKey = titleKey;
		_paragraphKey = paragraphKey;
		_cardKey = cardKey;
		_primaryKey = primaryKey;
		_secondaryKey = secondaryKey;
		PrimaryCommand = new RelayCommand(primaryAction);
		SecondaryCommand = new RelayCommand(secondaryAction ?? ((Action)delegate
		{
			Application.Current.Shutdown();
		}));
		Loc.Current.LanguageChanged += OnLanguageChanged;
	}

	private void OnLanguageChanged()
	{
		OnPropertyChanged("HeroLabel");
		OnPropertyChanged("Title");
		OnPropertyChanged("Paragraph");
		OnPropertyChanged("CardText");
		OnPropertyChanged("PrimaryLabel");
		OnPropertyChanged("SecondaryLabel");
	}
}
