using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using SalonFrumusete.Models;
using SalonFrumusete.Views;

namespace SalonFrumusete
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<ProgramareSalon> Programari { get; set; } = new ObservableCollection<ProgramareSalon>();
        public ObservableCollection<Specialist> Specialisti { get; set; } = new ObservableCollection<Specialist>();
        private ProgramareSalon? programareDeEditat = null;
        private readonly ICollectionView? collectionView;

        private static readonly string CaleFisierTema =
            Path.Combine(AppContext.BaseDirectory, "tema-s5.txt");

        private static readonly string CaleFisierLimba =
            Path.Combine(AppContext.BaseDirectory, "limba-s5.txt");

        public MainWindow()
        {
            InitializeComponent();
            InitializeazaDateDeTest();

            cmbSpecialist.ItemsSource = Specialisti;
            if (Specialisti.Count > 0)
            {
                cmbSpecialist.SelectedIndex = 0;
            }

            stbDataCurenta.Text = $"Data: {DateTime.Today:dd.MM.yyyy}";

            collectionView = CollectionViewSource.GetDefaultView(Programari);
            lstProgramari.ItemsSource = collectionView;
            collectionView.Filter = FiltreazaProgramari;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var setari = App.IncarcaSetariFereastra();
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

        private void InitializeazaDateDeTest()
        {
            var s1 = new Specialist { Id = 1, Nume = "Elena Popescu", Specializare = "Hair Stylist" };
            var s2 = new Specialist { Id = 2, Nume = "Maria Ionescu", Specializare = "Manichiuristă" };
            var s3 = new Specialist { Id = 3, Nume = "Andreea Dobre", Specializare = "Cosmeticiană / Make-up" };

            Specialisti.Add(s1);
            Specialisti.Add(s2);
            Specialisti.Add(s3);

            Programari.Add(new ProgramareSalon { Id = 1, NumeClient = "Victoria Lungu", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(1), DurataMinute = 45, Pret = 350, SpecialistAlocat = s1, Observatii = "Client fidel" });
            Programari.Add(new ProgramareSalon { Id = 2, NumeClient = "Dumitru Rusu", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(2), DurataMinute = 60, Pret = 250, SpecialistAlocat = s2, Observatii = "Simplu" });
            Programari.Add(new ProgramareSalon { Id = 3, NumeClient = "Cristina Ciobanu", Serviciu = "Tratament Facial", DataOra = DateTime.Now.AddDays(3), DurataMinute = 90, Pret = 600, SpecialistAlocat = s3, Observatii = "Ten sensibil" });
            Programari.Add(new ProgramareSalon { Id = 4, NumeClient = "Ion Creangă", Serviciu = "Machiaj Profesional", DataOra = DateTime.Now.AddDays(4), DurataMinute = 120, Pret = 800, SpecialistAlocat = s3, Observatii = "Eveniment" });
            Programari.Add(new ProgramareSalon { Id = 5, NumeClient = "Alina Răileanu", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(5), DurataMinute = 60, Pret = 400, SpecialistAlocat = s1, Observatii = "Fără vopsit" });
            Programari.Add(new ProgramareSalon { Id = 6, NumeClient = "Sergiu Munteanu", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(6), DurataMinute = 50, Pret = 220, SpecialistAlocat = s2, Observatii = "Clasic" });
            Programari.Add(new ProgramareSalon { Id = 7, NumeClient = "Natalia Codreanu", Serviciu = "Tratament Facial", DataOra = DateTime.Now.AddDays(7), DurataMinute = 75, Pret = 550, SpecialistAlocat = s3, Observatii = "Hidratare" });
            Programari.Add(new ProgramareSalon { Id = 8, NumeClient = "Radu Călugăru", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(8), DurataMinute = 30, Pret = 200, SpecialistAlocat = s1, Observatii = "Tuns scurt" });
            Programari.Add(new ProgramareSalon { Id = 9, NumeClient = "Olga Bivol", Serviciu = "Machiaj Profesional", DataOra = DateTime.Now.AddDays(9), DurataMinute = 90, Pret = 750, SpecialistAlocat = s3, Observatii = "De seară" });
            Programari.Add(new ProgramareSalon { Id = 10, NumeClient = "Valeriu Gurschi", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(10), DurataMinute = 60, Pret = 280, SpecialistAlocat = s2, Observatii = "Medicală" });
        }

        private bool FiltreazaProgramari(object item)
        {
            if (cmbFiltruServiciu == null || txtCautare == null) return true;

            if (item is ProgramareSalon p)
            {
                string text = txtCautare.Text?.Trim().ToLower() ?? string.Empty;
                bool matchText = string.IsNullOrEmpty(text) ||
                                 p.NumeClient.ToLower().Contains(text) ||
                                 p.Serviciu.ToLower().Contains(text);

                string filtru = (cmbFiltruServiciu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Toate serviciile";
                bool matchFiltru = filtru == "Toate serviciile" ||
                                   string.Equals(p.Serviciu.Trim(), filtru.Trim(), StringComparison.OrdinalIgnoreCase);

                return matchText && matchFiltru;
            }
            return false;
        }

        private void txtCautare_TextChanged(object sender, TextChangedEventArgs e)
        {
            collectionView?.Refresh();
        }

        private void cmbFiltruServiciu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            collectionView?.Refresh();
        }

        private decimal CalculeazaPret(int durata)
        {
            if (decimal.TryParse(txtPretPersonalizat.Text?.Trim(), out decimal pretIntrodus) && pretIntrodus > 0)
            {
                return pretIntrodus;
            }

            return durata * 4m;
        }

        private Specialist ObtineSpecialistSelectat()
        {
            if (cmbSpecialist.SelectedItem is Specialist selectat)
            {
                return selectat;
            }

            return Specialisti.FirstOrDefault() ?? new Specialist { Id = 1, Nume = "Elena Popescu", Specializare = "Hair Stylist" };
        }

        private void BtnSalveaza_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumeClient.Text))
            {
                MessageBox.Show("Introduceți numele clientului!", "Atenție", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string serviciu = (cmbServiciu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Tuns / Coafat";
            DateTime data = dpDataProgramarii.SelectedDate ?? DateTime.Now;
            int durata = (int)sldDurata.Value;
            decimal pret = CalculeazaPret(durata);
            bool confirmata = chkConfirmata.IsChecked ?? false;
            string observatii = txtObservatii.Text;
            Specialist specialist = ObtineSpecialistSelectat();

            if (programareDeEditat == null)
            {
                int nextId = Programari.Count > 0 ? Programari.Max(x => x.Id) + 1 : 1;
                var nouaPr = new ProgramareSalon
                {
                    Id = nextId,
                    NumeClient = txtNumeClient.Text.Trim(),
                    Serviciu = serviciu,
                    DataOra = data,
                    DurataMinute = durata,
                    Pret = pret,
                    EsteConfirmata = confirmata,
                    SpecialistAlocat = specialist,
                    Observatii = observatii
                };

                Programari.Add(nouaPr);
                MessageBox.Show("Programare adăugată cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                programareDeEditat.NumeClient = txtNumeClient.Text.Trim();
                programareDeEditat.Serviciu = serviciu;
                programareDeEditat.DataOra = data;
                programareDeEditat.DurataMinute = durata;
                programareDeEditat.Pret = pret;
                programareDeEditat.EsteConfirmata = confirmata;
                programareDeEditat.SpecialistAlocat = specialist;
                programareDeEditat.Observatii = observatii;

                collectionView?.Refresh();
                MessageBox.Show("Programare modificată cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                programareDeEditat = null;
            }

            CurataFormularul();
        }

        private void CurataFormularul()
        {
            txtNumeClient.Clear();
            cmbServiciu.SelectedIndex = -1;
            if (Specialisti.Count > 0)
            {
                cmbSpecialist.SelectedIndex = 0;
            }
            dpDataProgramarii.SelectedDate = null;
            sldDurata.Value = 30;
            txtPretPersonalizat.Clear();
            chkConfirmata.IsChecked = false;
            txtObservatii.Clear();
            programareDeEditat = null;
            stbStatus.Content = "Formular resetat (Esc).";
        }

        private void BtnEditeaza_Click(object sender, RoutedEventArgs e)
        {
            if (lstProgramari.SelectedItem is ProgramareSalon p)
            {
                programareDeEditat = p;
                txtNumeClient.Text = p.NumeClient;
                dpDataProgramarii.SelectedDate = p.DataOra;
                sldDurata.Value = p.DurataMinute;
                txtPretPersonalizat.Text = p.Pret.ToString("0.##");
                chkConfirmata.IsChecked = p.EsteConfirmata;
                txtObservatii.Text = p.Observatii;

                if (p.SpecialistAlocat != null)
                {
                    var potrivire = Specialisti.FirstOrDefault(s => s.Id == p.SpecialistAlocat.Id || s.Nume == p.SpecialistAlocat.Nume);
                    if (potrivire != null)
                    {
                        cmbSpecialist.SelectedItem = potrivire;
                    }
                }

                foreach (ComboBoxItem item in cmbServiciu.Items)
                {
                    if (item.Content?.ToString() == p.Serviciu)
                    {
                        cmbServiciu.SelectedItem = item;
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Selectați o programare din listă pentru editare!", "Atenție", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnSterge_Click(object sender, RoutedEventArgs e) => StergeSelectat();
        private void MenuSterge_Click(object sender, RoutedEventArgs e) => StergeSelectat();

        private void StergeSelectat()
        {
            if (lstProgramari.SelectedItem is ProgramareSalon p)
            {
                var rezultat = MessageBox.Show(
                    $"Sigur doriți să ștergeți programarea pentru clientul {p.NumeClient}?",
                    "Confirmare ștergere",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (rezultat == MessageBoxResult.Yes)
                {
                    if (ReferenceEquals(programareDeEditat, p))
                        programareDeEditat = null;

                    Programari.Remove(p);
                    stbStatus.Content = $"Ștearsă programarea pentru {p.NumeClient}";
                }
            }
            else
            {
                MessageBox.Show("Selectați o înregistrare din listă!", "Atenție", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private GridViewColumnHeader? lastHeaderClicked = null;
        private ListSortDirection lastDirection = ListSortDirection.Ascending;

        private void GridViewColumnHeader_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is GridViewColumnHeader headerClicked)
            {
                if (headerClicked.Role == GridViewColumnHeaderRole.Padding) return;

                string? propertyName = null;

                if (headerClicked.Column.Header is string headerText)
                {
                    propertyName = headerText switch
                    {
                        "Client" => "NumeClient",
                        "Serviciu" => "Serviciu",
                        "Data și Ora" => "DataOra",
                        "Durată (min)" => "DurataMinute",
                        "Preț (MDL)" => "Pret",
                        "Specialist" => "SpecialistAlocat.Nume",
                        _ => null
                    };
                }

                if (string.IsNullOrEmpty(propertyName)) return;

                ListSortDirection direction = headerClicked == lastHeaderClicked
                    ? (lastDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending)
                    : ListSortDirection.Ascending;

                Sort(propertyName, direction);

                lastHeaderClicked = headerClicked;
                lastDirection = direction;
            }
        }

        private void Sort(string sortBy, ListSortDirection direction)
        {
            collectionView?.SortDescriptions.Clear();
            collectionView?.SortDescriptions.Add(new SortDescription(sortBy, direction));
            collectionView?.Refresh();
        }

        private void AdaugaRapida_Executed(object sender, ExecutedRoutedEventArgs e) => txtNumeClient.Focus();
        private void New_Executed(object sender, ExecutedRoutedEventArgs e) => CurataFormularul();
        private void Save_Executed(object sender, ExecutedRoutedEventArgs e) => BtnSalveaza_Click(sender, e);

        private void Delete_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = lstProgramari != null && lstProgramari.SelectedItem != null;
        }

        private void Delete_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            StergeSelectat();
        }

        private void MeniuIesire_Click(object sender, RoutedEventArgs e) => Close();
        private void MeniuReprospateaza_Click(object sender, RoutedEventArgs e) => collectionView?.Refresh();
        private void MeniuDespre_Click(object sender, RoutedEventArgs e) => new DespreWindow { Owner = this }.ShowDialog();

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[TUNNELING] Tasta apăsată: {e.Key}");

            if (e.Key == Key.Enter)
            {
                if (!(Keyboard.FocusedElement is TextBox tb && tb.AcceptsReturn))
                {
                    BtnSalveaza_Click(sender, new RoutedEventArgs());
                    e.Handled = true;
                }
            }
            else if (e.Key == Key.Escape)
            {
                CurataFormularul();
                e.Handled = true;
            }
            else if (e.Key == Key.Delete)
            {
                if (!(Keyboard.FocusedElement is TextBox))
                {
                    StergeSelectat();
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
                }
            }
        }

        private void MeniuRomana_Click(object sender, RoutedEventArgs e) => AplicaLimba("Resources_Limbi/Ro.xaml");
        private void MeniuEngleza_Click(object sender, RoutedEventArgs e) => AplicaLimba("Resources_Limbi/En.xaml");

        private void lstProgramari_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstProgramari.SelectedItem != null)
            {
                BtnEditeaza_Click(sender, new RoutedEventArgs());
            }
        }

        private static void SalveazaPreferintaTema(string numeTema)
        {
            try
            {
                File.WriteAllText(CaleFisierTema, numeTema);
            }
            catch
            {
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