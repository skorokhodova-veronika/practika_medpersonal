using Avalonia.Controls;
using Avalonia.Interactivity;

namespace practika_medpersonal;

public partial class SettingsWindow : Window
{
    public int NewWidth { get; set; } = 950;
    public string NewColor { get; set; } = "#FFF0F5";
    public bool Ok { get; set; } = false;

    public SettingsWindow() : this(950, "#FFF0F5")
    {
    }

    public SettingsWindow(int width, string color)
    {
        InitializeComponent();

        NewWidth = width;
        NewColor = color;

        if (color == "#FFFFFF")
            WhiteRadio.IsChecked = true;
        else if (color == "#F0F8FF")
            BlueRadio.IsChecked = true;
        else
            PinkRadio.IsChecked = true;

        if (width == 1100)
            Width1100Radio.IsChecked = true;
        else if (width == 1250)
            Width1250Radio.IsChecked = true;
        else
            Width950Radio.IsChecked = true;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (PinkRadio.IsChecked == true)
            NewColor = "#FFF0F5";
        else if (WhiteRadio.IsChecked == true)
            NewColor = "#FFFFFF";
        else if (BlueRadio.IsChecked == true)
            NewColor = "#F0F8FF";

        if (Width950Radio.IsChecked == true)
            NewWidth = 950;
        else if (Width1100Radio.IsChecked == true)
            NewWidth = 1100;
        else if (Width1250Radio.IsChecked == true)
            NewWidth = 1250;

        Ok = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Ok = false;
        Close();
    }
}