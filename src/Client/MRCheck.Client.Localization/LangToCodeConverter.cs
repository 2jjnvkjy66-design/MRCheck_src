using System;
using System.Globalization;
using System.Windows.Data;

namespace MRCheck.Client.Localization;

public sealed class LangToCodeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is AppLanguage) || (AppLanguage)value != AppLanguage.En)
		{
			return "RU";
		}
		return "EN";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
