using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MRCheck.Client.Localization;

public sealed class LangToFlagConverter : IValueConverter
{
	public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string resourceKey = ((value is AppLanguage && (AppLanguage)value == AppLanguage.En) ? "Flag.Us" : "Flag.Ru");
		return Application.Current.TryFindResource(resourceKey) as ImageSource;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Binding.DoNothing;
	}
}
