using Avalonia.Controls;
using Avalonia.Input;

using OOP4.ViewModels;

namespace OOP4.Views;

public partial class MainWindow : Window
{
	MainViewModel ViewModel => (MainViewModel)DataContext!;

	public MainWindow()
	{
		InitializeComponent();

		Opened += (_, _) =>
		{
			Canvas.Focus();
			ViewModel.SetCanvasSize(Canvas.Bounds.Size);
		};
		SizeChanged += (_, _) =>
		{
			ViewModel.SetCanvasSize(Canvas.Bounds.Size);
		};
	}

	void Window_KeyDown(object? sender, KeyEventArgs e)
	{
		if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.A)
		{
			ViewModel.SelectAllCommand.Execute(null);
			e.Handled = true;
			return;
		}

		ViewModel.HandleKey(e.Key, e.KeyModifiers.HasFlag(KeyModifiers.Shift));
		e.Handled = true;
	}
}