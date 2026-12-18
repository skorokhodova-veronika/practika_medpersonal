using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Globalization;
using System.IO;

namespace practika_medpersonal;

public partial class MainWindow : Window
{
private const double DoctorsNorm = 40;
private const double AllStaffNorm = 100;
private const string SettingsFile = "settings.txt";

public MainWindow()
{
InitializeComponent();
LoadSettings();
}

private void Input_TextChanged(object? sender, TextChangedEventArgs e)
{
AutoCalculate();
}

private void AutoCalculate()
{
ResultText.Foreground = Brushes.Black;

string region = RegionNameBox.Text?.Trim() ?? "";

if (region.Length == 0 ||
!TryParseNumber(PopulationBox.Text, out double population) || population <= 0 ||
!int.TryParse(DoctorsBox.Text, out int doctors) || doctors < 0 ||
!int.TryParse(MedicalStaffBox.Text, out int staff) || staff < 0)
  {
  ResultText.Text = "";
  return;
  }

  double dr = doctors * 10.0 / population;
  double tr = (doctors + staff) * 10.0 / population;
bool bad = dr < DoctorsNorm || tr < AllStaffNorm;

  string text = $"Область: {region}\n";
  text += $"Врачи на 10 тыс.: {dr:F2} — "
+ (dr < DoctorsNorm ? "нехватка врачей." : "норма.") + "\n";
  text += $"Медработники на 10 тыс.: {tr:F2} — "
+ (tr < AllStaffNorm ? "нехватка медперсонала." : "норма.") + "\n";
  text += bad
  ? "Оценка: обеспеченность кадрами ниже нормы."
  : "Оценка: область обеспечена медицинскими кадрами.";

  ResultText.Text = text;
  }

  private bool TryParseNumber(string? text, out double value) =>
    double.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
    || double.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
    RegionNameBox.Clear();
    PopulationBox.Clear();
    DoctorsBox.Clear();
    MedicalStaffBox.Clear();
    ResultText.Text = "";
    ResultText.Foreground = Brushes.Black;
    }

    private void Help_Click(object? sender, RoutedEventArgs e)
    {
    ResultText.Foreground = Brushes.Black;
    ResultText.Text =
    "Программа рассчитывает обеспеченность области "
    + "врачами и медицинским персоналом.";
    }

    private async void SettingsParams_Click(object? sender, RoutedEventArgs e)
    {
    var win = new SettingsWindow((int)Width, GetColorHex());
    await win.ShowDialog(this);

    if (win.Ok)
    {
    Width = win.NewWidth;
    Background = new SolidColorBrush(Color.Parse(win.NewColor));
    SaveSettings();
    }
    }

    private string GetColorHex()
    {
    var c = (Background as ISolidColorBrush)?.Color ?? Color.Parse("#FFF0F5");
    if (c == Color.Parse("#FFFFFF")) return "#FFFFFF";
    if (c == Color.Parse("#F0F8FF")) return "#F0F8FF";
    return "#FFF0F5";
    }

    private void SaveSettings()
    {
    using var w = new StreamWriter(SettingsFile, false);
    w.WriteLine((int)Width);
    w.WriteLine(GetColorHex());
    }

    private void LoadSettings()
    {
    if (!File.Exists(SettingsFile)) return;

    var lines = File.ReadAllLines(SettingsFile);
    if (lines.Length < 2) return;

      if (int.TryParse(lines[0], out int width)) Width = width;
      if (Color.TryParse(lines[1], out Color color))
      Background = new SolidColorBrush(color);
      }
      }