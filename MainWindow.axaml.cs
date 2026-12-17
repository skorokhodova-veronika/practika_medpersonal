using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.Globalization;

namespace practika_medpersonal
{
public partial class MainWindow : Window
{
private const double DoctorsNorm = 40;
private const double AllStaffNorm = 100;

public MainWindow()
{
InitializeComponent();
}

private void ButtonCalculate_Click(object? sender, RoutedEventArgs e)
{
string region = RegionNameBox.Text?.Trim() ?? "";

if (string.IsNullOrWhiteSpace(region))
{
ShowError("Введите название области.");
return;
}

if (!TryParseNumber(PopulationBox.Text, out double population) || population <= 0)
   {
   ShowError("Введите корректное население.");
   return;
   }

if (!int.TryParse(DoctorsBox.Text, out int doctors) || doctors < 0)
  {
  ShowError("Введите корректное количество врачей.");
  return;
  }

if (!int.TryParse(MedicalStaffBox.Text, out int nurses) || nurses < 0)
  {
  ShowError("Введите корректное количество среднего медперсонала.");
  return;
  }

  double d = doctors / population * 10;
  double n = nurses / population * 10;
  double total = d + n;
  bool shortage;
  string result;

  if (DoctorsRadio.IsChecked == true)
  {
shortage = d < DoctorsNorm;
  result = $"Область: {region}\nВрачей на 10 тыс.: {d:F2}\n" +
  $"Оценка: {(shortage ? "Нехватка врачей" : "Норма")}";
  }
  else if (AllStaffRadio.IsChecked == true)
  {
shortage = total < AllStaffNorm;
  result = $"Область: {region}\nВсего медработников на 10 тыс.: {total:F2}\n" +
  $"Оценка: {(shortage ? "Нехватка медработников" : "Норма")}";
  }
  else
  {
bool ds = d < DoctorsNorm;
bool ns = total < AllStaffNorm;
  shortage = ds || ns;
  result = $"Область: {region}\nВрачей на 10 тыс.: {d:F2}\n" +
  $"Среднего медперсонала на 10 тыс.: {n:F2}\n" +
  $"Всего на 10 тыс.: {total:F2}\n" +
  $"Оценка: {(shortage ? "Нехватка кадров" : "Норма")}";
  if (ds) result += "\nНе хватает врачей.";
  if (ns) result += "\nНе хватает среднего медперсонала.";
  }

  ResultText.Text = result;
  ResultText.Foreground = shortage && HighlightShortageCheckBox.IsChecked == true
  ? Brushes.Red : Brushes.DarkSlateGray;
  ResultText.FontWeight = shortage && HighlightShortageCheckBox.IsChecked == true
  ? FontWeight.Bold : FontWeight.Normal;
  }

  private bool TryParseNumber(string? value, out double number)
  {
  return double.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out number)
  || double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out number);
  }

  private void ShowError(string message)
  {
  ResultText.Text = message;
  ResultText.Foreground = Brushes.DarkRed;
  ResultText.FontWeight = FontWeight.Bold;
  }
  }
  }