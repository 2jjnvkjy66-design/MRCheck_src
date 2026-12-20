using System;
using System.Windows.Data;
using System.Windows.Markup;

namespace MRCheck.Client.Localization;

[MarkupExtensionReturnType(typeof(object))]
public sealed class TrExtension : MarkupExtension
{
	[ConstructorArgument("key")]
	public string Key { get; set; } = "";


	public TrExtension()
	{
	}

	public TrExtension(string key)
	{
		Key = key;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return new Binding("[" + Key + "]")
		{
			Source = Loc.Current,
			Mode = BindingMode.OneWay
		}.ProvideValue(serviceProvider);
	}
}
