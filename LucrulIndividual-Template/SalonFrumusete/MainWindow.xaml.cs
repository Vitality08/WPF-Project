using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
        private ProgramareSalon? programareDeEditat = null; // Reține elementul aflat în mod de editare
        private ICollectionView collectionView;

        public MainWindow()
        {
            InitializeComponent();
            InitializeazaDateDeTest();

            collectionView = CollectionViewSource.GetDefaultView(Programari);
            lstProgramari.ItemsSource = collectionView;
            collectionView.Filter = FiltreazaProgramari;
        }

        private void InitializeazaDateDeTest()
        {
            var s1 = new Specialist { Id = 1, Nume = "Elena Popescu", Specializare = "Hair Stylist" };
            var s2 = new Specialist { Id = 2, Nume = "Maria Ionescu", Specializare = "Manichiuristă" };

            Programari.Add(new ProgramareSalon { Id = 1, NumeClient = "Victoria Lungu", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(1), DurataMinute = 45, Pret = 350, SpecialistAlocat = s1, Observatii = "Client fidel" });
            Programari.Add(new ProgramareSalon { Id = 2, NumeClient = "Dumitru Rusu", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(2), DurataMinute = 60, Pret = 250, SpecialistAlocat = s2, Observatii = "Simplu" });
            Programari.Add(new ProgramareSalon { Id = 3, NumeClient = "Cristina Ciobanu", Serviciu = "Tratament Facial", DataOra = DateTime.Now.AddDays(3), DurataMinute = 90, Pret = 600, SpecialistAlocat = s1, Observatii = "Ten sensibil" });
            Programari.Add(new ProgramareSalon { Id = 4, NumeClient = "Ion Creangă", Serviciu = "Machiaj Profesional", DataOra = DateTime.Now.AddDays(4), DurataMinute = 120, Pret = 800, SpecialistAlocat = s2, Observatii = "Eveniment" });
            Programari.Add(new ProgramareSalon { Id = 5, NumeClient = "Alina Răileanu", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(5), DurataMinute = 60, Pret = 400, SpecialistAlocat = s1, Observatii = "Fără vopsit" });
            Programari.Add(new ProgramareSalon { Id = 6, NumeClient = "Sergiu Munteanu", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(6), DurataMinute = 50, Pret = 220, SpecialistAlocat = s2, Observatii = "Clasic" });
            Programari.Add(new ProgramareSalon { Id = 7, NumeClient = "Natalia Codreanu", Serviciu = "Tratament Facial", DataOra = DateTime.Now.AddDays(7), DurataMinute = 75, Pret = 550, SpecialistAlocat = s1, Observatii = "Hidratare" });
            Programari.Add(new ProgramareSalon { Id = 8, NumeClient = "Radu Călugăru", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(8), DurataMinute = 30, Pret = 200, SpecialistAlocat = s1, Observatii = "Tuns scurt" });
            Programari.Add(new ProgramareSalon { Id = 9, NumeClient = "Olga Bivol", Serviciu = "Machiaj Profesional", DataOra = DateTime.Now.AddDays(9), DurataMinute = 90, Pret = 750, SpecialistAlocat = s2, Observatii = "De seară" });
            Programari.Add(new ProgramareSalon { Id = 10, NumeClient = "Valeriu Gurschi", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(10), DurataMinute = 60, Pret = 280, SpecialistAlocat = s2, Observatii = "Medicală" });
        }

        private bool FiltreazaProgramari(object item)
        {
            if (cmbFiltruServiciu == null || txtCautare == null) return true;

            if (item is ProgramareSalon p)
            {
                string text = txtCautare.Text?.ToLower() ?? string.Empty;
                bool matchText = string.IsNullOrEmpty(text) || p.NumeClient.ToLower().Contains(text) || p.Serviciu.ToLower().Contains(text);

                string filtru = (cmbFiltruServiciu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Toate serviciile";
                bool matchFiltru = filtru == "Toate serviciile" || p.Serviciu == filtru;

                return matchText && matchFiltru;
            }
            return false;
        }

        private void txtCautare_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (collectionView != null)
                collectionView.Refresh();
        }

        private void cmbFiltruServiciu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (collectionView != null)
                collectionView.Refresh();
        }

        // Salvare (Adăugare sau Editare)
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
            bool confirmata = chkConfirmata.IsChecked ?? false;
            string observatii = txtObservatii.Text;

            if (programareDeEditat == null)
            {
                // Adăugare element nou
                var nouaPr = new ProgramareSalon
                {
                    Id = Programari.Count + 1,
                    NumeClient = txtNumeClient.Text,
                    Serviciu = serviciu,
                    DataOra = data,
                    DurataMinute = durata,
                    Pret = durata * 4,
                    EsteConfirmata = confirmata,
                    SpecialistAlocat = new Specialist { Id = 1, Nume = "Elena Popescu", Specializare = "Hair Stylist" },
                    Observatii = observatii
                };

                Programari.Add(nouaPr);
                MessageBox.Show("Programare adăugată cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Modificare element existent (Cerință Nivel Mediu)
                programareDeEditat.NumeClient = txtNumeClient.Text;
                programareDeEditat.Serviciu = serviciu;
                programareDeEditat.DataOra = data;
                programareDeEditat.DurataMinute = durata;
                programareDeEditat.Pret = durata * 4;
                programareDeEditat.EsteConfirmata = confirmata;
                programareDeEditat.Observatii = observatii;

                collectionView.Refresh();
                MessageBox.Show("Programare modificată cu succes!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                programareDeEditat = null;
            }

            CurataFormularul();
        }

        private void CurataFormularul()
        {
            txtNumeClient.Clear();
            cmbServiciu.SelectedIndex = -1;
            dpDataProgramarii.SelectedDate = null;
            sldDurata.Value = 30;
            chkConfirmata.IsChecked = false;
            txtObservatii.Clear();
            stbStatus.Content = "Formular resetat (Esc).";
        }

        // Încărcarea datelor în formular pentru editare
        private void BtnEditeaza_Click(object sender, RoutedEventArgs e)
        {
            if (lstProgramari.SelectedItem is ProgramareSalon p)
            {
                programareDeEditat = p;
                txtNumeClient.Text = p.NumeClient;
                dpDataProgramarii.SelectedDate = p.DataOra;
                sldDurata.Value = p.DurataMinute;
                chkConfirmata.IsChecked = p.EsteConfirmata;
                txtObservatii.Text = p.Observatii;

                foreach (ComboBoxItem item in cmbServiciu.Items)
                {
                    if (item.Content.ToString() == p.Serviciu)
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

        // Ștergere cu confirmare (Cerință Nivel Mediu)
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

                string? propertyName = string.Empty;

                // Identificăm după textul sau binding-ul antetului ce proprietate sortăm
                if (headerClicked.Column.Header is string headerText)
                {
                    propertyName = headerText switch
                    {
                        "Client" => "NumeClient",
                        "Serviciu" => "Serviciu",
                        "Data și Ora" => "DataOra",
                        "Durată (min)" => "DurataMinute",
                        "Preț (MDL)" => "Preț",
                        "Specialist" => "SpecialistAlocat.Nume",
                        _ => null
                    };
                }

                if (string.IsNullOrEmpty(propertyName)) return;

                ListSortDirection direction;
                if (headerClicked == lastHeaderClicked)
                {
                    direction = lastDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
                }
                else
                {
                    direction = ListSortDirection.Ascending;
                }

                Sort(propertyName, direction);

                lastHeaderClicked = headerClicked;
                lastDirection = direction;
            }
        }

        private void Sort(string sortBy, ListSortDirection direction)
        {
            collectionView.SortDescriptions.Clear();
            collectionView.SortDescriptions.Add(new SortDescription(sortBy, direction));
            collectionView.Refresh();
        }
        private void AdaugaRapida_Executed(object sender, ExecutedRoutedEventArgs e) => txtNumeClient.Focus();
        private void New_Executed(object sender, ExecutedRoutedEventArgs e) => CurataFormularul();
        private void Save_Executed(object sender, ExecutedRoutedEventArgs e) => BtnSalveaza_Click(sender, e);
        private void Delete_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = lstProgramari != null && lstProgramari.SelectedItem != null;
        }

        private void Delete_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            StergeElementulSelectat();
        }
        private void MeniuIesire_Click(object sender, RoutedEventArgs e) => Close();
        private void MeniuReprospateaza_Click(object sender, RoutedEventArgs e) => collectionView.Refresh();
        private void MeniuDespre_Click(object sender, RoutedEventArgs e) => new DespreWindow { Owner = this }.ShowDialog();
        private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[TUNNELING] Tasta apăsată: {e.Key}");

            if (e.Key == System.Windows.Input.Key.Enter)
            {
                BtnSalveaza_Click(sender, new RoutedEventArgs());
                e.Handled = true;
            }
            else if (e.Key == System.Windows.Input.Key.Escape)
            {
                CurataFormularul();
                e.Handled = true;
            }
            else if (e.Key == System.Windows.Input.Key.Delete)
            {
                if (!(System.Windows.Input.Keyboard.FocusedElement is TextBox))
                {
                    StergeElementulSelectat();
                    e.Handled = true;
                }
            }
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"[BUBBLING] Tasta procesată: {e.Key}");
        }

        private void StergeElementulSelectat()
        {
            if (lstProgramari.SelectedItem != null)
            {
                // Logica de ștergere din listă
                MessageBox.Show("Ștergere efectuată prin tasta Delete.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void Window_Closing(object sender, CancelEventArgs e) { }
        private void PrevizualizareNumar_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            foreach (var ch in e.Text)
            {
                if (!char.IsDigit(ch))
                {
                    e.Handled = true; // Blochează caracterele care nu sunt cifre
                    break;
                }
            }
        }

        private void SchimbaLimba(string caleFisier)
        {
                    var dictionary = new ResourceDictionary();  
                dictionary.Source = new Uri(caleFisier, UriKind.Relative);

                // Găsim dicționarul curent și îl înlocuim
                Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(dictionary);
        }

        private void MeniuRomana_Click(object sender, RoutedEventArgs e)
        {
            SchimbaLimba("Resources_Limbi/Ro.xaml");
        }

        private void MeniuEngleza_Click(object sender, RoutedEventArgs e)
        {
            SchimbaLimba("Resources_Limbi/En.xaml");
        }
        private void lstProgramari_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (lstProgramari.SelectedItem != null)
            {
                BtnEditeaza_Click(sender, new RoutedEventArgs());
            }
        }

    }
}