using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using SalonFrumusete.Models;

namespace SalonFrumusete.Services
{
    public static class RaportService
    {
        // Construieste raportul folosind datele primite din baza SQLite.
        public static FlowDocument GenereazaRaportProgramariNeconfirmate(
            IEnumerable<ProgramareSalon> toateProgramarile)
        {
            var programari = toateProgramarile
                .Where(p => !p.EsteConfirmata)
                .OrderBy(p => p.DataOra)
                .ToList();

            var document = new FlowDocument
            {
                PagePadding = new Thickness(35),
                ColumnWidth = double.PositiveInfinity,
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 10
            };

            var titlu = new Paragraph(new Run("RAPORT - PROGRAMARI NECONFIRMATE"))
            {
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };
            document.Blocks.Add(titlu);

            var antet = new Paragraph(new Run("SALON DE FRUMUSETE"))
            {
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 12)
            };
            document.Blocks.Add(antet);

            var dataGenerarii = new Paragraph(
                new Run($"Data generarii: {DateTime.Now:dd.MM.yyyy HH:mm}"))
            {
                Margin = new Thickness(0, 0, 0, 6)
            };
            document.Blocks.Add(dataGenerarii);

            var total = new Paragraph(
                new Run($"Numar programari neconfirmate: {programari.Count}"))
            {
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 12)
            };
            document.Blocks.Add(total);

            var tabel = new Table
            {
                CellSpacing = 0,
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1)
            };

            // Latimile sunt proportionale si se adapteaza paginii de tiparire.
            tabel.Columns.Add(new TableColumn { Width = new GridLength(0.45, GridUnitType.Star) });
            tabel.Columns.Add(new TableColumn { Width = new GridLength(1.35, GridUnitType.Star) });
            tabel.Columns.Add(new TableColumn { Width = new GridLength(1.0, GridUnitType.Star) });
            tabel.Columns.Add(new TableColumn { Width = new GridLength(1.2, GridUnitType.Star) });
            tabel.Columns.Add(new TableColumn { Width = new GridLength(1.25, GridUnitType.Star) });
            tabel.Columns.Add(new TableColumn { Width = new GridLength(1.2, GridUnitType.Star) });
            tabel.Columns.Add(new TableColumn { Width = new GridLength(0.7, GridUnitType.Star) });

            var grupAntet = new TableRowGroup();
            var randAntet = new TableRow
            {
                Background = Brushes.LightGray,
                FontWeight = FontWeights.Bold
            };

            string[] coloane =
            {
                "Nr.",
                "Client",
                "Telefon",
                "Serviciu",
                "Data si ora",
                "Specialist",
                "Pret"
            };

            foreach (string coloana in coloane)
                randAntet.Cells.Add(CreeazaCelula(coloana, true));

            grupAntet.Rows.Add(randAntet);
            tabel.RowGroups.Add(grupAntet);

            var grupDate = new TableRowGroup();

            if (programari.Count == 0)
            {
                var randGol = new TableRow();
                randGol.Cells.Add(CreeazaCelula("Nu exista programari neconfirmate.", false));
                for (int i = 1; i < coloane.Length; i++)
                    randGol.Cells.Add(CreeazaCelula(string.Empty, false));

                grupDate.Rows.Add(randGol);
            }
            else
            {
                for (int i = 0; i < programari.Count; i++)
                {
                    var p = programari[i];
                    var rand = new TableRow();

                    rand.Cells.Add(CreeazaCelula((i + 1).ToString(), false));
                    rand.Cells.Add(CreeazaCelula(p.NumeClient, false));
                    rand.Cells.Add(CreeazaCelula(p.Telefon, false));
                    rand.Cells.Add(CreeazaCelula(p.Serviciu, false));
                    rand.Cells.Add(CreeazaCelula(p.DataOra.ToString("dd.MM.yyyy HH:mm"), false));
                    rand.Cells.Add(CreeazaCelula(p.SpecialistAlocat?.Nume ?? "Nespecificat", false));
                    rand.Cells.Add(CreeazaCelula($"{p.Pret:0.00} MDL", false));

                    grupDate.Rows.Add(rand);
                }
            }

            tabel.RowGroups.Add(grupDate);
            document.Blocks.Add(tabel);

            return document;
        }

        // Deschide dialogul si transmite documentul catre imprimanta selectata.
        public static bool TiparesteRaport(FlowDocument raport, string numeDocument)
        {
            var dialog = new PrintDialog();

            if (dialog.ShowDialog() != true)
                return false;

            raport.PageWidth = dialog.PrintableAreaWidth;
            raport.PageHeight = dialog.PrintableAreaHeight;
            raport.ColumnWidth = dialog.PrintableAreaWidth;

            IDocumentPaginatorSource sursa = raport;
            dialog.PrintDocument(sursa.DocumentPaginator, numeDocument);

            return true;
        }

        private static TableCell CreeazaCelula(string continut, bool esteAntet)
        {
            var paragraf = new Paragraph(new Run(continut))
            {
                Margin = new Thickness(2),
                FontSize = esteAntet ? 9 : 8,
                TextAlignment = TextAlignment.Left
            };

            return new TableCell(paragraf)
            {
                Padding = new Thickness(4),
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(0.5)
            };
        }
    }
}
