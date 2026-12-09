using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using SalonFrumusete.Models;

namespace SalonFrumusete
{
    public partial class App : Application
    {
        public static WindowSettings? IncarcaSetariFereastra()
        {
            try
            {
                string cale = ObtineCaleSetari();
                if (!File.Exists(cale))
                    return null;

                string json = File.ReadAllText(cale);
                return JsonSerializer.Deserialize<WindowSettings>(json);
            }
            catch
            {
                return null;
            }
        }

        public static void SalveazaSetariFereastra(WindowSettings setari)
        {
            try
            {
                string cale = ObtineCaleSetari();
                string? folder = Path.GetDirectoryName(cale);
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string json = JsonSerializer.Serialize(setari, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(cale, json);
            }
            catch
            {

            }
        }

        private static string ObtineCaleSetari()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SalonFrumusete");
            return Path.Combine(folder, "window_settings.json");
        }

        public static WindowSettings? SetariFereastra { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            SetariFereastra = IncarcaSetariFereastra();   
        }
    }
}