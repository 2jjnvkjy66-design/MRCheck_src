using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace MRCheck.Client.Controls;

public class CodeCells : UserControl, IComponentConnector
{
	public const int Length = 8;

	private const double CellWidth = 44.0;

	private const double Gap = 8.0;

	private readonly Border[] _cells = new Border[8];

	private readonly TextBlock[] _chars = new TextBlock[8];

	private readonly Rectangle[] _carets = new Rectangle[8];

	private bool _syncing;

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(CodeCells), new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTextPropertyChanged)
	{
		DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
	});

	internal StackPanel Cells;

	internal TextBox Input;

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

	public CodeCells()
	{
		InitializeComponent();
		BuildCells();
		base.MouseDown += delegate(object _, MouseButtonEventArgs e)
		{
			Input.Focus();
			Input.CaretIndex = Input.Text.Length;
			e.Handled = true;
		};
	}

	public void FocusInput()
	{
		Input.Focus();
		Input.CaretIndex = Input.Text.Length;
	}

	private static void OnTextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CodeCells codeCells = (CodeCells)d;
		if (!codeCells._syncing)
		{
			string text = ((string)e.NewValue) ?? "";
			if (codeCells.Input.Text != text)
			{
				codeCells._syncing = true;
				codeCells.Input.Text = ((text.Length > 8) ? text.Substring(0, 8) : text);
				codeCells.Input.CaretIndex = codeCells.Input.Text.Length;
				codeCells._syncing = false;
			}
			codeCells.Render();
		}
	}

	private void OnTextChanged(object sender, TextChangedEventArgs e)
	{
		if (!_syncing)
		{
			_syncing = true;
			Text = Input.Text;
			_syncing = false;
		}
		Input.CaretIndex = Input.Text.Length;
		Render();
	}

	private void OnFocusChanged(object sender, KeyboardFocusChangedEventArgs e)
	{
		Render();
	}

	private void BuildCells()
	{
		Brush background = (Brush)FindResource("Brush.Surface");
		FontFamily fontFamily = (FontFamily)FindResource("Font.UI");
		Brush fill = (Brush)FindResource("Brush.Cyan");
		for (int i = 0; i < 8; i++)
		{
			if (i == 4)
			{
				Cells.Children.Add(new Border
				{
					Width = 10.0,
					Height = 2.0,
					CornerRadius = new CornerRadius(1.0),
					Background = new SolidColorBrush(Color.FromRgb(58, 64, 96)),
					Margin = new Thickness(0.0, 0.0, 8.0, 0.0),
					VerticalAlignment = VerticalAlignment.Center
				});
			}
			TextBlock textBlock = new TextBlock
			{
				FontFamily = fontFamily,
				FontWeight = FontWeights.Bold,
				FontSize = 24.0,
				Foreground = Brushes.White,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			Rectangle rectangle = new Rectangle
			{
				Width = 2.0,
				Height = 24.0,
				Fill = fill,
				Visibility = Visibility.Collapsed,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames
			{
				RepeatBehavior = RepeatBehavior.Forever,
				Duration = TimeSpan.FromSeconds(1.0)
			};
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new DiscreteDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
			doubleAnimationUsingKeyFrames.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.5))));
			rectangle.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames);
			Grid grid = new Grid();
			grid.Children.Add(textBlock);
			grid.Children.Add(rectangle);
			Border border = new Border
			{
				Width = 44.0,
				Height = 56.0,
				CornerRadius = new CornerRadius(10.0),
				Background = background,
				BorderThickness = new Thickness(1.0),
				Margin = new Thickness(0.0, 0.0, (i == 7) ? 0.0 : 8.0, 0.0),
				Child = grid
			};
			_cells[i] = border;
			_chars[i] = textBlock;
			_carets[i] = rectangle;
			Cells.Children.Add(border);
		}
		Render();
	}

	private void Render()
	{
		if (_cells[0] != null)
		{
			string text = Input.Text ?? "";
			bool isKeyboardFocused = Input.IsKeyboardFocused;
			Brush brush = (Brush)FindResource("Brush.LineStrong");
			SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(179, 101, 66, byte.MaxValue));
			Brush brush2 = (Brush)FindResource("Brush.Cyan");
			for (int i = 0; i < 8; i++)
			{
				bool flag = i < text.Length;
				bool flag2 = isKeyboardFocused && i == text.Length;
				_chars[i].Text = (flag ? text[i].ToString() : "");
				_cells[i].BorderBrush = (flag2 ? brush2 : (flag ? solidColorBrush : brush));
				_cells[i].Effect = (flag2 ? new DropShadowEffect
				{
					Color = Color.FromRgb(8, 192, byte.MaxValue),
					BlurRadius = 12.0,
					ShadowDepth = 0.0,
					Opacity = 0.55
				} : null);
				_carets[i].Visibility = ((!flag2 || flag) ? Visibility.Collapsed : Visibility.Visible);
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
			Uri resourceLocator = new Uri("/MRCheck.Client;V2026.12.10;component/controls/codecells.xaml", UriKind.Relative);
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
			Cells = (StackPanel)target;
			break;
		case 2:
			Input = (TextBox)target;
			Input.TextChanged += OnTextChanged;
			Input.GotKeyboardFocus += OnFocusChanged;
			Input.LostKeyboardFocus += OnFocusChanged;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
