using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MRCheck.Client.Controls;

public class Kicker : UserControl, IComponentConnector
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(Kicker), new PropertyMetadata(""));

	public static readonly DependencyProperty WarnProperty = DependencyProperty.Register("Warn", typeof(bool), typeof(Kicker), new PropertyMetadata(false, delegate(DependencyObject d, DependencyPropertyChangedEventArgs _)
	{
		((Kicker)d).ApplyTone();
	}));

	internal Ellipse Ring;

	internal ScaleTransform RingScale;

	internal Ellipse Dot;

	private bool _contentLoaded;

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public bool Warn
	{
		get
		{
			return (bool)GetValue(WarnProperty);
		}
		set
		{
			SetValue(WarnProperty, value);
		}
	}

	public Kicker()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			ApplyTone();
		};
	}

	private void ApplyTone()
	{
		if (Dot != null)
		{
			Brush fill = (Brush)FindResource(Warn ? "Brush.WarnLabel" : "Brush.Green");
			Dot.Fill = fill;
			Ring.Fill = fill;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/controls/kicker.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			Ring = (Ellipse)target;
			break;
		case 2:
			RingScale = (ScaleTransform)target;
			break;
		case 3:
			Dot = (Ellipse)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
