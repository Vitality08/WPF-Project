using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SalonFrumusete.Models;
using SalonFrumusete.ViewModels;
using System.Windows.Documents;
using SalonFrumusete.Views;
using SalonFrumusete.Services;

namespace SalonFrumusete
{
    public partial class MainWindow : Window
    {
        private MainViewModel Vm => (MainViewModel)DataContext;

        private static readonly string CaleFisierTema =
            Path.Combine(AppContext.BaseDirectory, "tema-s5.txt");

        private static readonly string CaleFisierLimba =
            Path.Combine(AppContext.BaseDirectory, "limba-s5.txt");

        public MainWindow()
        {
            InitializeComponent();
            stbDataCurenta.Text = $"Data: {DateTime.Today:dd.MM.yyyy}";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var setari = App.SetariFereastra;
            if (setari != null)
            {
                if (setari.Width >= MinWidth && setari.Width <= SystemParameters.VirtualScreenWidth)
                    Width = setari.Width;

                if (setari.Height >= MinHeight && setari.Height <= SystemParameters.VirtualScreenHeight)
                    Height = setari.Height;

                if (setari.Left >= SystemParameters.VirtualScreenLeft &&
                    setari.Left < SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 100)
                    Left = setari.Left;

                if (setari.Top >= SystemParameters.VirtualScreenTop &&
                    setari.Top < SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 100)
                    Top = setari.Top;
            }

            if (IncarcaPreferintaTema() == "Intunecata")
            {
                AplicaTema("Resources/TemaIntunecata.xaml");
            }
            else
            {
                AplicaTema("Resources/Culori.xaml");
            }

            if (File.Exists(CaleFisierLimba))
            {
                var limbaSalvata = File.ReadAllText(CaleFisierLimba).Trim();
                if (!string.IsNullOrWhiteSpace(limbaSalvata))
                {
                    AplicaLimba(limbaSalvata, salveaza: false);
                }
            }
        }

        private async void MeniuRaportProgramari_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Citim datele actualizate direct prin serviciul care acceseaza SQLite.
                var programari = await Vm.CitesteProgramariPentruRaportAsync();

                // RaportService construieste tabelul dinamic si deschide PrintDialog.
                var raport = RaportService.GenereazaRaportProgramariNeconfirmate(programari);
                RaportService.TiparesteRaport(raport, "Raport programari neconfirmate");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Raportul nu a putut fi generat.\n\nDetalii: {ex.Message}",
                    "Eroare raport",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Handlerele comenzilor doar transmit acțiunea către ViewModel
        private void AdaugaRapida_Executed(object sender, ExecutedRoutedEventArgs e) => txtNumeClient.Focus();
        private void New_Executed(object sender, ExecutedRoutedEventArgs e) => Vm.ReseteazaCommand.Execute(null);

        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (Vm.SalveazaCommand.CanExecute(null))
                Vm.SalveazaCommand.Execute(null);
        }

        private void Delete_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = Vm.StergeCommand.CanExecute(null);
        }

        private void Delete_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            Vm.StergeCommand.Execute(null);
        }

        private void MeniuIesire_Click(object sender, RoutedEventArgs e) => Close();
        private void MeniuReprospateaza_Click(object sender, RoutedEventArgs e) => Vm.ProgramariView.Refresh();
        private void MeniuDespre_Click(object sender, RoutedEventArgs e) => new DespreWindow { Owner = this }.ShowDialog();
        private void MeniuGhidUtilizare_Click(object sender, RoutedEventArgs e)
        {
            var fereastraGhid = new GhidUtilizareWindow
            {
                Owner = this
            };

            fereastraGhid.ShowDialog();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[TUNNELING] Tasta apăsată: {e.Key}");

            if (e.Key == Key.Enter)
            {
                if (!(Keyboard.FocusedElement is TextBox tb && tb.AcceptsReturn))
                {
                    if (Vm.SalveazaCommand.CanExecute(null))
                        Vm.SalveazaCommand.Execute(null);
                    e.Handled = true;
                }
            }
            else if (e.Key == Key.Escape)
            {
                Vm.ReseteazaCommand.Execute(null);
                e.Handled = true;
            }
            else if (e.Key == Key.Delete)
            {
                if (!(Keyboard.FocusedElement is TextBox))
                {
                    if (Vm.StergeCommand.CanExecute(null))
                        Vm.StergeCommand.Execute(null);
                    e.Handled = true;
                }
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[BUBBLING] Tasta procesată: {e.Key}");
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            MessageBoxResult raspuns = MessageBox.Show(
                "Sigur doriți să închideți aplicația?",
                "Confirmare",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (raspuns == MessageBoxResult.No)
            {
                e.Cancel = true;
                return;
            }

            var bounds = WindowState == WindowState.Normal ? new Rect(Left, Top, Width, Height) : RestoreBounds;
            App.SalveazaSetariFereastra(new WindowSettings
            {
                Left = bounds.Left,
                Top = bounds.Top,
                Width = bounds.Width,
                Height = bounds.Height
            });
        }

        private void PrevizualizareNumar_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (var ch in e.Text)
            {
                if (!char.IsDigit(ch))
                {
                    e.Handled = true;
                    break;
                }
            }
        }

        private void AplicaLimba(string caleFisier, bool salveaza = true)
        {
            var merged = Application.Current.Resources.MergedDictionaries;
            var dictionarLimbaVechi = merged.FirstOrDefault(d =>
                d.Source != null &&
                (d.Source.OriginalString.EndsWith("Ro.xaml", StringComparison.OrdinalIgnoreCase) ||
                 d.Source.OriginalString.EndsWith("En.xaml", StringComparison.OrdinalIgnoreCase)));

            if (dictionarLimbaVechi != null)
            {
                merged.Remove(dictionarLimbaVechi);
            }

            merged.Add(new ResourceDictionary
            {
                Source = new Uri(caleFisier, UriKind.Relative)
            });

            if (salveaza)
            {
                try
                {
                    File.WriteAllText(CaleFisierLimba, caleFisier);
                }
                catch
                {
                    // Preferința nu este critică: la eroare se folosesc valorile implicite.
                }
            }
        }

        private void MeniuRomana_Click(object sender, RoutedEventArgs e) => AplicaLimba("Resources_Limbi/Ro.xaml");
        private void MeniuEngleza_Click(object sender, RoutedEventArgs e) => AplicaLimba("Resources_Limbi/En.xaml");

        private void lstProgramari_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Vm.EditeazaCommand.CanExecute(null))
                Vm.EditeazaCommand.Execute(null);
        }

        private static void SalveazaPreferintaTema(string numeTema)
        {
            try
            {
                File.WriteAllText(CaleFisierTema, numeTema);
            }
            catch
            {
                // Preferința nu este critică: la eroare se folosesc valorile implicite.
            }
        }

        private static string IncarcaPreferintaTema()
        {
            try
            {
                if (File.Exists(CaleFisierTema))
                {
                    var val = File.ReadAllText(CaleFisierTema).Trim();
                    if (val.Equals("Intunecata", StringComparison.OrdinalIgnoreCase))
                        return "Intunecata";
                }
            }
            catch
            {
                // Preferința nu este critică: la eroare se folosesc valorile implicite.
            }

            return "Luminoasa";
        }

        private void AplicaTema(string caleTema, string? numeTemaDeSalvat = null)
        {
            var dictionare = Application.Current.Resources.MergedDictionaries;

            var temeExistente = dictionare
                .Where(d => d.Source != null &&
                            (d.Source.OriginalString.EndsWith("Culori.xaml", StringComparison.OrdinalIgnoreCase) ||
                             d.Source.OriginalString.EndsWith("TemaIntunecata.xaml", StringComparison.OrdinalIgnoreCase)))
                .ToList();

            foreach (var tema in temeExistente)
            {
                dictionare.Remove(tema);
            }

            dictionare.Insert(0, new ResourceDictionary
            {
                Source = new Uri(caleTema, UriKind.Relative)
            });

            if (!string.IsNullOrWhiteSpace(numeTemaDeSalvat))
            {
                SalveazaPreferintaTema(numeTemaDeSalvat);
            }
        }

        private void MeniuTemaLuminoasa_Click(object sender, RoutedEventArgs e)
            => AplicaTema("Resources/Culori.xaml", "Luminoasa");

        private void MeniuTemaIntunecata_Click(object sender, RoutedEventArgs e)
            => AplicaTema("Resources/TemaIntunecata.xaml", "Intunecata");
    }
}
