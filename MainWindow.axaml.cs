using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

namespace practika_medpersonal;

public partial class MainWindow : Window, INotifyPropertyChanged
{
private const double DoctorsNorm = 40;
private const double AllStaffNorm = 100;
private const string SettingsFile = "settings.txt";

private string _regionName = "";
private string _populationText = "";
private string _doctorsText = "";
private string _staffText = "";
private string _resultDisplay = "";
private bool _isAssessmentChecked;
private int _currentMode = 1;

public event PropertyChangedEventHandler? PropertyChanged;

public string RegionName
{
get => _regionName;
    set
    {
    value ??= "";
    if (_regionName == value) return;
    _regionName = value;
    OnPropertyChanged();
    AutoCalculate();
    }
    }

    public string PopulationText
    {
get => _populationText;
        set
        {
        value ??= "";
        if (_populationText == value) return;
        _populationText = value;
        OnPropertyChanged();
        AutoCalculate();
        }
        }

        public string DoctorsText
        {
get => _doctorsText;
            set
            {
            value ??= "";
            if (_doctorsText == value) return;
            _doctorsText = value;
            OnPropertyChanged();
            AutoCalculate();
            }
            }

            public string StaffText
            {
get => _staffText;
                set
                {
                value ??= "";
                if (_staffText == value) return;
                _staffText = value;
                OnPropertyChanged();
                AutoCalculate();
                }
                }

                public bool IsAssessmentChecked
                {
get => _isAssessmentChecked;
                    set
                    {
                    if (_isAssessmentChecked == value) return;
                    _isAssessmentChecked = value;

                    if (!_isAssessmentChecked && _currentMode == 3)
                    _currentMode = 1;

                    OnPropertyChanged();
                    AutoCalculate();
                    }
                    }

                    public string ResultDisplay
                    {
get => _resultDisplay;
                        set
                        {
                        value ??= "";
                        if (_resultDisplay == value) return;
                        _resultDisplay = value;
                        OnPropertyChanged();
                        }
                        }

                        public MainWindow()
                        {
                        InitializeComponent();
                        DataContext = this;
                        LoadSettings();
                        }

                        private void OnPropertyChanged([CallerMemberName] string? name = null)
                        {
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
                        }

                        private void AutoCalculate()
                        {
                        if (!TryGetValues(out double population, out int doctors, out int staff, out _))
                        {
                        ResultDisplay = "";
                        return;
                        }

                        ResultDisplay = BuildResult(_currentMode, population, doctors, staff);
                        }

                        private void CalculateDoctors_Click(object? sender, RoutedEventArgs e)
                        {
                        _currentMode = 1;
                        UpdateResultWithErrors();
                        }

                        private void CalculateAllStaff_Click(object? sender, RoutedEventArgs e)
                        {
                        _currentMode = 2;
                        UpdateResultWithErrors();
                        }

                        private void CalculateAssessment_Click(object? sender, RoutedEventArgs e)
                        {
                        _currentMode = 3;
                        IsAssessmentChecked = true;
                        UpdateResultWithErrors();
                        }

                        private void UpdateResultWithErrors()
                        {
                        if (!TryGetValues(out double population, out int doctors, out int staff, out string error))
                        {
                        ResultDisplay = error;
                        return;
                        }

                        ResultDisplay = BuildResult(_currentMode, population, doctors, staff);
                        }
                        private bool TryGetValues(out double population, out int doctors, out int staff, out string error)
                        {
                        population = 0;
                        doctors = 0;
                        staff = 0;
                        error = "";

                        string region = RegionName?.Trim() ?? "";
                        if (region.Length == 0)
                        {
                        error = "Введите название области.";
                        return false;
                        }

                        if (!TryParseNumber(PopulationText, out population) || population <= 0)
                           {
                           error = "Население должно быть больше нуля.";
                           return false;
                           }

                        if (!int.TryParse(DoctorsText, out doctors) || doctors < 0)
                          {
                          error = "Количество врачей должно быть целым числом от 0.";
                          return false;
                          }

                        if (!int.TryParse(StaffText, out staff) || staff < 0)
                          {
                          error = "Количество медперсонала должно быть целым числом от 0.";
                          return false;
                          }

                          return true;
                          }

                          private string BuildResult(int mode, double population, int doctors, int staff)
                          {
                          string region = RegionName?.Trim() ?? "";

                          double dr = doctors * 10.0 / population;
                          double tr = (doctors + staff) * 10.0 / population;
                        bool bad = dr < DoctorsNorm || tr < AllStaffNorm;

                          string assessment = bad
                          ? "Оценка: обеспеченность кадрами ниже нормы."
                          : "Оценка: область обеспечена медицинскими кадрами.";

                          if (mode == 3)
                          {
                          return $"Область: {region}\n{assessment}";
                          }

                          if (mode == 2)
                          {
                          string result = $"Область: {region}\n"
                          + $"Медработники на 10 тыс. населения: {tr:F2}.";
                          if (IsAssessmentChecked)
                          result += "\n" + assessment;
                          return result;
                          }

                          string doctorsResult = $"Область: {region}\n"
                          + $"Врачи на 10 тыс. населения: {dr:F2}.";
                          if (IsAssessmentChecked)
                          doctorsResult += "\n" + assessment;
                          return doctorsResult;
                          }

                          private bool TryParseNumber(string? text, out double value) =>
                            double.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                            || double.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);

                            private void Clear_Click(object? sender, RoutedEventArgs e)
                            {
                            _currentMode = 1;
                            IsAssessmentChecked = false;
                            RegionName = "";
                            PopulationText = "";
                            DoctorsText = "";
                            StaffText = "";
                            ResultDisplay = "";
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