using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ConsoleApp1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ShowSecretButton_OnClick(object? sender, RoutedEventArgs e)
    {
        SecretTextBlock.IsVisible = true;
    }

    private void ExitButton_OnClick(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }
}
