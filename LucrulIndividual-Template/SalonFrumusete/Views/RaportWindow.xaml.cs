using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using SalonFrumusete.Models;
using SalonFrumusete.Services;

namespace SalonFrumusete.Views
{
    public partial class RaportWindow : Window
    {
        private readonly List<ProgramareSalon> _programari;
        private readonly string _descriereFiltru;
        private bool _initializat;

        public RaportWindow(IEnumerable<ProgramareSalon> programari, string descriereFiltru)
        {
            InitializeComponent();

            _programari = programari.ToList();
            _descriereFiltru = descriereFiltru;

            txtFiltru.Text = $"Filtru aplicat: {descriereFiltru}";

            _initializat = true;
            ReincarcaRaport();
        }

        // Documentul se construiește de fiecare dată din nou: cel afișat pe ecran
        // și cel trimis la imprimantă sunt obiecte diferite, ca dimensiunile paginii
        // de tipărire să nu modifice afișarea.
        private FlowDocument CreeazaDocument()
        {
            return RaportService.GenereazaRaport(
                _programari,
                _descriereFiltru,
                chkDoarNeconfirmate.IsChecked == true);
        }

        private void ReincarcaRaport()
        {
            cititorRaport.Document = CreeazaDocument();
        }

        private void ChkDoarNeconfirmate_Changed(object sender, RoutedEventArgs e)
        {
            if (_initializat)
                ReincarcaRaport();
        }

        // Deschide PrintDialog: aici poți alege orice imprimantă, inclusiv una PDF.
        private void Tipareste_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                RaportService.TiparesteRaport(CreeazaDocument(), "Raport programari");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Raportul nu a putut fi tipărit.\n\nDetalii: {ex.Message}",
                    "Eroare tipărire",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Trimite raportul direct la imprimanta "Microsoft Print to PDF"; Windows cere doar numele fișierului.
        private void SalveazaPdf_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool reusit = RaportService.SalveazaCaPdf(CreeazaDocument(), "Raport programari");

                if (!reusit)
                {
                    MessageBox.Show(
                        "Imprimanta \"Microsoft Print to PDF\" nu a fost găsită pe acest calculator.\n" +
                        "Folosește butonul Tipărește și alege o imprimantă PDF.",
                        "Salvează PDF",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Fișierul PDF nu a putut fi creat.\n\nDetalii: {ex.Message}",
                    "Eroare PDF",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
