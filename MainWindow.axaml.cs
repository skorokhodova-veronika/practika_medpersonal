using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace practika_medpersonal
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonCalculate_Click(object? sender, RoutedEventArgs e)
        {
            ResultText.Text = "Выбранный показатель будет рассчитан на следующем этапе.";
        }
    }
}