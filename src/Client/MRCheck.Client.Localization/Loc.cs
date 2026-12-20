using System;
using System.ComponentModel;

namespace MRCheck.Client.Localization;

public sealed class Loc : INotifyPropertyChanged
{
	private AppLanguage _language;

	public static Loc Current { get; } = new Loc();


	public AppLanguage Language
	{
		get
		{
			return _language;
		}
		set
		{
			if (_language != value)
			{
				_language = value;
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Language"));
				this.LanguageChanged?.Invoke();
			}
		}
	}

	public string this[string key] => LocStrings.Get(_language, key);

	public event PropertyChangedEventHandler? PropertyChanged;

	public event Action? LanguageChanged;

	private Loc()
	{
	}
}
