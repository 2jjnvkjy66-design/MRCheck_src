using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace MRCheck.Client.Controls;

public class HeroPanel : UserControl, IComponentConnector
{
	private static readonly Color Violet = Color.FromRgb(101, 66, byte.MaxValue);

	private static readonly Color Cyan = Color.FromRgb(8, 192, byte.MaxValue);

	private static readonly Color Green = Color.FromRgb(97, 240, 99);

	private static readonly Color Idle = Color.FromRgb(37, 42, 64);

	public static readonly DependencyProperty VisualProperty = DependencyProperty.Register("Visual", typeof(object), typeof(HeroPanel), new PropertyMetadata(null));

	public static readonly DependencyProperty StepLabelProperty = DependencyProperty.Register("StepLabel", typeof(string), typeof(HeroPanel), new PropertyMetadata(""));

	public static readonly DependencyProperty StepIndexProperty = DependencyProperty.Register("StepIndex", typeof(int), typeof(HeroPanel), new PropertyMetadata(1, delegate(DependencyObject d, DependencyPropertyChangedEventArgs _)
	{
		((HeroPanel)d).UpdateBars();
	}));

	public static readonly DependencyProperty WarnProperty = DependencyProperty.Register("Warn", typeof(bool), typeof(HeroPanel), new PropertyMetadata(false, delegate(DependencyObject d, DependencyPropertyChangedEventArgs _)
	{
		((HeroPanel)d).UpdateBars();
	}));

	internal TextBlock StepText;

	internal Grid Bars;

	internal Border Bar1;

	internal Border Bar2;

	internal Border Bar3;

	private bool _contentLoaded;

	public object? Visual
	{
		get
		{
			return GetValue(VisualProperty);
		}
		set
		{
			SetValue(VisualProperty, value);
		}
	}

	public string StepLabel
	{
		get
		{
			return (string)GetValue(StepLabelProperty);
		}
		set
		{
			SetValue(StepLabelProperty, value);
		}
	}

	public int StepIndex
	{
		get
		{
			return (int)GetValue(StepIndexProperty);
		}
		set
		{
			SetValue(StepIndexProperty, value);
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

	public HeroPanel()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			UpdateBars();
		};
	}

	private void UpdateBars()
	{
		if (Bar1 == null)
		{
			return;
		}
		StepText.Foreground = (Warn ? ((Brush)FindResource("Brush.WarnLabel")) : ((Brush)FindResource("Brush.Text")));
		Bars.Visibility = ((StepIndex <= 0) ? Visibility.Collapsed : Visibility.Visible);
		Color[] array = new Color[3] { Violet, Cyan, Green };
		Border[] array2 = new Border[3] { Bar1, Bar2, Bar3 };
		for (int i = 0; i < 3; i++)
		{
			int num = i + 1;
			Border border = array2[i];
			if (StepIndex >= 4 || num < StepIndex)
			{
				border.Background = new SolidColorBrush(array[i]);
				border.Effect = null;
			}
			else if (num == StepIndex)
			{
				Color color = array[Math.Min(i + 1, 2)];
				border.Background = new LinearGradientBrush(array[i], color, 0.0);
				border.Effect = new DropShadowEffect
				{
					Color = color,
					BlurRadius = 10.0,
					ShadowDepth = 0.0,
					Opacity = 0.7
				};
			}
			else
			{
				border.Background = new SolidColorBrush(Idle);
				border.Effect = null;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/controls/heropanel.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.29.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			StepText = (TextBlock)target;
			break;
		case 2:
			Bars = (Grid)target;
			break;
		case 3:
			Bar1 = (Border)target;
			break;
		case 4:
			Bar2 = (Border)target;
			break;
		case 5:
			Bar3 = (Border)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
