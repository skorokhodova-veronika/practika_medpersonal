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

public MainWindow()
{
InitializeComponent();
LoadSettings();
}

private void CalculateDoctors_Click(object? sender, RoutedEventArgs e)
{
Calculate(1);
}

private void CalculateAllStaff_Click(object? sender, RoutedEventArgs e)
{
Calculate(2);
}

private void CalculateAssessment_Click(object? sender, RoutedEventArgs e)
{
Calculate(3);
}

private void Calculate(int mode)
{
ResultText.Text = "";
ResultText.Foreground = Brushes.Black;

string region = RegionNameBox.Text?.Trim() ?? "";

if (region.Length == 0)
{
ShowError("Введите название области.");
return;
}

if (!TryParseNumber(PopulationBox.Text, out double population)
|| population <= 0)
   {
   ShowError("Население должно быть больше нуля.");
   return;
   }

   if (!int.TryParse(DoctorsBox.Text, out int doctors)
|| doctors < 0)
  {
  ShowError("Количество врачей должно быть целым числом от 0.");
  return;
  }

  if (!int.TryParse(MedicalStaffBox.Text, out int staff)
|| staff < 0)
  {
  ShowError("Количество медперсонала должно быть целым числом от 0.");
  return;
  }

  double doctorsRate = doctors * 10.0 / population;
  double totalRate = (doctors + staff) * 10.0 / population;

  bool shortage;
  string result;

  if (mode == 1)
  {
shortage = doctorsRate < DoctorsNorm;
  result = $"Врачи на 10 тыс. населения: {doctorsRate:F2}.";
  result += shortage
  ? "\nНехватка врачей."
  : "\nНорма обеспеченности врачами.";
  }
  else if (mode == 2)
  {
shortage = totalRate < AllStaffNorm;
  result = $"Медработники на 10 тыс. населения: {totalRate:F2}.";
  result += shortage
  ? "\nНехватка медперсонала."
  : "\nНорма обеспеченности медперсоналом.";
  }
  else
  {
shortage = doctorsRate < DoctorsNorm
|| totalRate < AllStaffNorm;

  result = shortage
  ? "Обеспеченность кадрами ниже нормы."
  : "Область обеспечена медицинскими кадрами.";
  }

  ResultText.Text = $"Область: {region}\n{result}";
  }

  private bool TryParseNumber(string? text, out double value)
  {
  return double.TryParse(text, NumberStyles.Number,
  CultureInfo.CurrentCulture, out value)
  || double.TryParse(text, NumberStyles.Number,
  CultureInfo.InvariantCulture, out value);
  }

  private void ShowError(string message)
  {
  ResultText.Text = message;
  ResultText.Foreground = Brushes.Red;
  }

  private void Clear_Click(object? sender, RoutedEventArgs e)
  {
  RegionNameBox.Clear();
  PopulationBox.Clear();
  DoctorsBox.Clear();
  MedicalStaffBox.Clear();
  ResultText.Text = "";
  ResultText.Foreground = Brushes.Black;
  }

  private void ToggleToolBar_Click(object? sender, RoutedEventArgs e)
  {
  ToolBarPanel.IsVisible = !ToolBarPanel.IsVisible;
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

    private void SaveSettings()
    {
        using var w = new StreamWriter("settings.txt", false);
        w.WriteLine((int)Width);
        w.WriteLine(GetColorHex());
    }

    private string GetColorHex()
    {
        var c = (Background as ISolidColorBrush)?.Color ?? Color.Parse("#FFF0F5");

        if (c == Color.Parse("#FFFFFF")) return "#FFFFFF";
        if (c == Color.Parse("#F0F8FF")) return "#F0F8FF";
        return "#FFF0F5";
    }

    private void LoadSettings()
    {
        if (!File.Exists("settings.txt")) return;

        string[] lines = File.ReadAllLines("settings.txt");
        if (lines.Length < 2) return;

        if (int.TryParse(lines[0], out int w)) Width = w;
        if (Color.TryParse(lines[1], out Color c))
            Background = new SolidColorBrush(c);
    }
}