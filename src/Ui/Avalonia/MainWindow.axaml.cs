using Avalonia.Controls;
using Fritz.RandomNumberGenerator.Logic;

namespace RandomNumberGenerator;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void GenerateNumber_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!int.TryParse(MinimumInput.Text, out var minimum)
            || !int.TryParse(MaximumInput.Text, out var maximum))
        {
            Output.Text = "Bitte zwei gültige ganze Zahlen eingeben.";
            return;
        }

        if (minimum > maximum)
        {
            Output.Text = "Das Minimum darf nicht größer als das Maximum sein.";
            return;
        }

        Output.Text = Randomizer.GetRandomNumber(minimum, maximum).ToString();
    }
}