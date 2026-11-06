using SalonFrumusete.Views;
using System.ComponentModel;
using System.Windows;
using System.IO;
using System.Text.Json;

namespace SalonFrumusete
{
    public partial class MainWindow : Window
    {
        private string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SalonFrumusete_Settings.json");

        public MainWindow()
        {
            InitializeComponent();

            string dataCurenta = DateTime.Now.ToString("dd.MM.yyyy");
            this.Title = $"Salon de Frumusețe - Management Programări | Astăzi: {dataCurenta}";
            stbStatus.Content = $"Aplicație - Sistem Salon de Frumusețe | Dată: {dataCurenta}";
        }

        private void MeniuDespre_Click(object sender, RoutedEventArgs e)
        {
            // Deschide fereastra secundară modală (Nivel mediu S1)
            var fereastraDespre = new DespreWindow();
            fereastraDespre.Owner = this;
            fereastraDespre.ShowDialog();
        }

        private void MeniuIesire_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var settings = JsonSerializer.Deserialize<WindowSettings>(json);
                    if (settings != null)
                    {
                        this.Width = settings.Width;
                        this.Height = settings.Height;
                        this.Left = settings.Left;
                        this.Top = settings.Top;
                    }
                }
            }
            catch
            {
               
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Sigur doriți să părăsiți aplicația?",
                "Confirmare Ieșire",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                try
                {
                    var settings = new WindowSettings
                    {
                        Width = this.Width,
                        Height = this.Height,
                        Left = this.Left,
                        Top = this.Top
                    };
                    string json = JsonSerializer.Serialize(settings);
                    File.WriteAllText(filePath, json);
                }
                catch
                {
              
                }
            }
        }
    }
}