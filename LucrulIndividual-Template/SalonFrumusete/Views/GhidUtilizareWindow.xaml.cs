using System;
using System.IO;
using System.Windows;
using System.Windows.Annotations;
using System.Windows.Annotations.Storage;
using System.Windows.Media;

namespace SalonFrumusete.Views
{
    public partial class GhidUtilizareWindow : Window
    {
        private AnnotationService? _annotationService;
        private XmlStreamStore? _annotationStore;
        private FileStream? _annotationStream;

        public GhidUtilizareWindow()
        {
            InitializeComponent();

            // Activăm adnotările după încărcarea ferestrei și a documentului.
            Loaded += GhidUtilizareWindow_Loaded;
            Closing += GhidUtilizareWindow_Closing;
        }

        private void GhidUtilizareWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PornesteAdnotarile();
        }

        private void PornesteAdnotarile()
        {
            try
            {
                // Fișierul de adnotări se păstrează în profilul utilizatorului,
                // nu în folderul proiectului sau în repository-ul Git.
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SalonFrumusete");

                Directory.CreateDirectory(folder);

                string caleFisier = Path.Combine(folder, "GhidAdnotari.xml");

                _annotationService = new AnnotationService(GhidReader);

                _annotationStream = new FileStream(
                    caleFisier,
                    FileMode.OpenOrCreate,
                    FileAccess.ReadWrite,
                    FileShare.Read);

                _annotationStream.Position = 0;

                // XmlStreamStore încarcă adnotările existente și păstrează
                // notele/evidențierile noi în același fișier XML.
                _annotationStore = new XmlStreamStore(_annotationStream);
                _annotationService.Enable(_annotationStore);
            }
            catch (Exception ex)
            {
                _annotationStream?.Dispose();
                _annotationStream = null;
                _annotationStore = null;
                _annotationService = null;

                MessageBox.Show(
                    "Adnotările nu au putut fi activate.\n\n" + ex.Message,
                    "Eroare adnotări",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void AdaugaNota_Click(object sender, RoutedEventArgs e)
        {
            if (_annotationService == null || !_annotationService.IsEnabled)
            {
                MessageBox.Show(
                    "Serviciul de adnotări nu este activ.",
                    "Adnotări",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            try
            {
                // Nota este ancorată la textul selectat în FlowDocumentReader.
                AnnotationHelper.CreateTextStickyNoteForSelection(
                    _annotationService,
                    Environment.UserName);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(
                    "Selectează mai întâi un fragment de text din ghid.",
                    "Nu există text selectat",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nota nu a putut fi adăugată.\n\n" + ex.Message,
                    "Eroare",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void EvidentiazaText_Click(object sender, RoutedEventArgs e)
        {
            if (_annotationService == null || !_annotationService.IsEnabled)
            {
                MessageBox.Show(
                    "Serviciul de adnotări nu este activ.",
                    "Adnotări",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            try
            {
                // Evidențierea galbenă se aplică fragmentului selectat.
                AnnotationHelper.CreateHighlightForSelection(
                    _annotationService,
                    Environment.UserName,
                    Brushes.Yellow);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show(
                    "Selectează mai întâi textul pe care dorești să îl evidențiezi.",
                    "Nu există text selectat",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Textul nu a putut fi evidențiat.\n\n" + ex.Message,
                    "Eroare",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void SalveazaAdnotari_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_annotationStore == null || _annotationStream == null)
                {
                    MessageBox.Show(
                        "Nu există un fișier de adnotări activ.",
                        "Salvare adnotări",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                _annotationStore.Flush();
                _annotationStream.Flush();

                MessageBox.Show(
                    "Notele și evidențierile au fost salvate.",
                    "Salvare reușită",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Adnotările nu au putut fi salvate.\n\n" + ex.Message,
                    "Eroare la salvare",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void GhidUtilizareWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                // Scriem ultimele modificări înainte de închiderea ferestrei.
                _annotationStore?.Flush();
                _annotationStream?.Flush();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "A apărut o problemă la salvarea adnotărilor.\n\n" + ex.Message,
                    "Atenție",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            finally
            {
                if (_annotationService != null && _annotationService.IsEnabled)
                {
                    _annotationService.Disable();
                }

                _annotationStream?.Dispose();
                _annotationStream = null;
                _annotationStore = null;
                _annotationService = null;
            }
        }
    }
}
