using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using SalonFrumusete.Commands;
using SalonFrumusete.Converters;
using SalonFrumusete.Models;
using SalonFrumusete.Services;

namespace SalonFrumusete.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private const string ToateServiciile = "Toate serviciile";
        private const string FaraSortare = "Fără sortare";
        private const string FaraGrupare = "Fără grupare";

        private readonly IDialogService _dialog;

        private ProgramareSalon? _programareSelectata;
        private ProgramareSalon? _programareInEditare;

        private string _numeClientInput = string.Empty;
        private string? _serviciuInput;
        private Specialist? _specialistInput;
        private DateTime? _dataProgramariiInput;
        private double _durataInput = 30;
        private string _pretPersonalizatInput = string.Empty;
        private bool _confirmataInput;
        private string _observatiiInput = string.Empty;

        private string _textCautare = string.Empty;
        private string _filtruServiciu = ToateServiciile;
        private string _sortareSelectata = FaraSortare;
        private string _gruparaSelectata = FaraGrupare;
        private string _mesajStatus = "Gata - Sistem Salon de Frumusețe";

        public ObservableCollection<ProgramareSalon> Programari { get; } = new();
        public ObservableCollection<Specialist> Specialisti { get; } = new();

        public ObservableCollection<string> ServiciiDisponibile { get; } = new()
        {
            "Tuns / Coafat",
            "Manichiură / Pedichiură",
            "Tratament Facial",
            "Machiaj Profesional"
        };

        public ObservableCollection<string> OptiuniFiltruServiciu { get; } = new()
        {
            ToateServiciile,
            "Tuns / Coafat",
            "Manichiură / Pedichiură",
            "Tratament Facial",
            "Machiaj Profesional"
        };

        public ObservableCollection<string> OptiuniSortare { get; } = new()
        {
            FaraSortare,
            "Client (A-Z)",
            "Dată (cele mai apropiate)",
            "Preț (crescător)",
            "Preț (descrescător)",
            "Durată"
        };

        public ObservableCollection<string> OptiuniGrupare { get; } = new()
        {
            FaraGrupare,
            "Stare",
            "Serviciu",
            "Specialist"
        };

        // Lista afișată în ListView: filtrare și sortare prin ICollectionView
        public ICollectionView ProgramariView { get; }

        public ICommand SalveazaCommand { get; }
        public ICommand EditeazaCommand { get; }
        public ICommand StergeCommand { get; }
        public ICommand ReseteazaCommand { get; }

        public MainViewModel() : this(new DialogService())
        {
        }

        public MainViewModel(IDialogService dialog)
        {
            _dialog = dialog;

            InitializeazaDateDeTest();

            ProgramariView = CollectionViewSource.GetDefaultView(Programari);
            ProgramariView.Filter = FiltreazaProgramare;

            SalveazaCommand = new RelayCommand(_ => SalveazaProgramare(),
                _ => !string.IsNullOrWhiteSpace(NumeClientInput));
            EditeazaCommand = new RelayCommand(_ => IncarcaInFormular(ProgramareSelectata!),
                _ => ProgramareSelectata != null);
            StergeCommand = new RelayCommand(_ => StergeProgramareSelectata(),
                _ => ProgramareSelectata != null);
            ReseteazaCommand = new RelayCommand(_ => ReseteazaFormularul());

            ReseteazaFormularul();
            MesajStatus = "Gata - Sistem Salon de Frumusețe";
        }

        public ProgramareSalon? ProgramareSelectata
        {
            get => _programareSelectata;
            set => SetProperty(ref _programareSelectata, value);
        }

        public string NumeClientInput
        {
            get => _numeClientInput;
            set => SetProperty(ref _numeClientInput, value);
        }

        public string? ServiciuInput
        {
            get => _serviciuInput;
            set => SetProperty(ref _serviciuInput, value);
        }

        public Specialist? SpecialistInput
        {
            get => _specialistInput;
            set => SetProperty(ref _specialistInput, value);
        }

        public DateTime? DataProgramariiInput
        {
            get => _dataProgramariiInput;
            set => SetProperty(ref _dataProgramariiInput, value);
        }

        public double DurataInput
        {
            get => _durataInput;
            set => SetProperty(ref _durataInput, value);
        }

        public string PretPersonalizatInput
        {
            get => _pretPersonalizatInput;
            set => SetProperty(ref _pretPersonalizatInput, value);
        }

        public bool ConfirmataInput
        {
            get => _confirmataInput;
            set => SetProperty(ref _confirmataInput, value);
        }

        public string ObservatiiInput
        {
            get => _observatiiInput;
            set => SetProperty(ref _observatiiInput, value);
        }

        public string TextCautare
        {
            get => _textCautare;
            set
            {
                if (SetProperty(ref _textCautare, value))
                    ProgramariView.Refresh();
            }
        }

        public string FiltruServiciu
        {
            get => _filtruServiciu;
            set
            {
                if (SetProperty(ref _filtruServiciu, value))
                    ProgramariView.Refresh();
            }
        }

        public string SortareSelectata
        {
            get => _sortareSelectata;
            set
            {
                if (SetProperty(ref _sortareSelectata, value))
                    AplicaSortare();
            }
        }

        public string GrupareSelectata
        {
            get => _gruparaSelectata;
            set
            {
                if (SetProperty(ref _gruparaSelectata, value))
                    AplicaGrupare();
            }
        }

        public string MesajStatus
        {
            get => _mesajStatus;
            set => SetProperty(ref _mesajStatus, value);
        }

        private bool FiltreazaProgramare(object element)
        {
            if (element is not ProgramareSalon p)
                return false;

            string text = TextCautare.Trim();
            bool potrivireText = text.Length == 0 ||
                                 p.NumeClient.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
                                 p.Serviciu.Contains(text, StringComparison.CurrentCultureIgnoreCase);

            bool potrivireServiciu = string.IsNullOrWhiteSpace(FiltruServiciu) ||
                                     FiltruServiciu == ToateServiciile ||
                                     string.Equals(p.Serviciu.Trim(), FiltruServiciu.Trim(),
                                         StringComparison.CurrentCultureIgnoreCase);

            return potrivireText && potrivireServiciu;
        }

        private void AplicaSortare()
        {
            ProgramariView.SortDescriptions.Clear();

            switch (SortareSelectata)
            {
                case "Client (A-Z)":
                    ProgramariView.SortDescriptions.Add(
                        new SortDescription(nameof(ProgramareSalon.NumeClient), ListSortDirection.Ascending));
                    break;
                case "Dată (cele mai apropiate)":
                    ProgramariView.SortDescriptions.Add(
                        new SortDescription(nameof(ProgramareSalon.DataOra), ListSortDirection.Ascending));
                    break;
                case "Preț (crescător)":
                    ProgramariView.SortDescriptions.Add(
                        new SortDescription(nameof(ProgramareSalon.Pret), ListSortDirection.Ascending));
                    break;
                case "Preț (descrescător)":
                    ProgramariView.SortDescriptions.Add(
                        new SortDescription(nameof(ProgramareSalon.Pret), ListSortDirection.Descending));
                    break;
                case "Durată":
                    ProgramariView.SortDescriptions.Add(
                        new SortDescription(nameof(ProgramareSalon.DurataMinute), ListSortDirection.Ascending));
                    break;
            }
        }

        private void AplicaGrupare()
        {
            ProgramariView.GroupDescriptions.Clear();

            switch (GrupareSelectata)
            {
                case "Stare":
                    // Convertorul transformă true/false în "Confirmată" / "În așteptare" pentru antetul grupului
                    ProgramariView.GroupDescriptions.Add(
                        new PropertyGroupDescription(nameof(ProgramareSalon.EsteConfirmata), new ConfirmareTextConverter()));
                    break;
                case "Serviciu":
                    ProgramariView.GroupDescriptions.Add(
                        new PropertyGroupDescription(nameof(ProgramareSalon.Serviciu)));
                    break;
                case "Specialist":
                    ProgramariView.GroupDescriptions.Add(
                        new PropertyGroupDescription($"{nameof(ProgramareSalon.SpecialistAlocat)}.{nameof(Specialist.Nume)}"));
                    break;
            }
        }

        private void SalveazaProgramare()
        {
            if (string.IsNullOrWhiteSpace(NumeClientInput))
            {
                _dialog.Atentie("Introduceți numele clientului!", "Atenție");
                return;
            }

            int durata = (int)Math.Round(DurataInput);
            decimal pret = decimal.TryParse(PretPersonalizatInput?.Trim(), out decimal pretIntrodus) && pretIntrodus > 0
                ? pretIntrodus
                : durata * 4m;

            string serviciu = string.IsNullOrWhiteSpace(ServiciuInput) ? ServiciiDisponibile[0] : ServiciuInput;
            DateTime dataOra = DataProgramariiInput ?? DateTime.Now;
            Specialist specialist = SpecialistInput ?? Specialisti.First();

            if (_programareInEditare == null)
            {
                int idNou = Programari.Count > 0 ? Programari.Max(x => x.Id) + 1 : 1;
                var noua = new ProgramareSalon
                {
                    Id = idNou,
                    NumeClient = NumeClientInput.Trim(),
                    Serviciu = serviciu,
                    DataOra = dataOra,
                    DurataMinute = durata,
                    Pret = pret,
                    EsteConfirmata = ConfirmataInput,
                    SpecialistAlocat = specialist,
                    Observatii = ObservatiiInput
                };

                Programari.Add(noua);
                _dialog.Informare("Programare adăugată cu succes!", "Succes");
                ReseteazaFormularul();
                MesajStatus = $"Programare adăugată pentru {noua.NumeClient}.";
            }
            else
            {
                _programareInEditare.NumeClient = NumeClientInput.Trim();
                _programareInEditare.Serviciu = serviciu;
                _programareInEditare.DataOra = dataOra;
                _programareInEditare.DurataMinute = durata;
                _programareInEditare.Pret = pret;
                _programareInEditare.EsteConfirmata = ConfirmataInput;
                _programareInEditare.SpecialistAlocat = specialist;
                _programareInEditare.Observatii = ObservatiiInput;

                // Modelul nu notifică schimbările proprietăților, deci reîmprospătăm lista
                ProgramariView.Refresh();
                string client = _programareInEditare.NumeClient;
                _dialog.Informare("Programare modificată cu succes!", "Succes");
                ReseteazaFormularul();
                MesajStatus = $"Programare actualizată pentru {client}.";
            }
        }

        private void IncarcaInFormular(ProgramareSalon p)
        {
            _programareInEditare = p;
            NumeClientInput = p.NumeClient;
            ServiciuInput = p.Serviciu;
            DataProgramariiInput = p.DataOra;
            DurataInput = p.DurataMinute;
            PretPersonalizatInput = p.Pret.ToString("0.##");
            ConfirmataInput = p.EsteConfirmata;
            ObservatiiInput = p.Observatii;

            if (p.SpecialistAlocat != null)
            {
                SpecialistInput = Specialisti.FirstOrDefault(s =>
                    s.Id == p.SpecialistAlocat.Id || s.Nume == p.SpecialistAlocat.Nume) ?? SpecialistInput;
            }

            MesajStatus = $"Editare: {p.NumeClient}.";
        }

        private void StergeProgramareSelectata()
        {
            if (ProgramareSelectata == null)
                return;

            var deSters = ProgramareSelectata;

            bool confirmat = _dialog.Confirma(
                $"Sigur doriți să ștergeți programarea pentru clientul {deSters.NumeClient}?",
                "Confirmare ștergere");

            if (!confirmat)
                return;

            if (ReferenceEquals(_programareInEditare, deSters))
                ReseteazaFormularul();

            Programari.Remove(deSters);
            ProgramareSelectata = null;
            MesajStatus = $"Ștearsă programarea pentru {deSters.NumeClient}";
        }

        private void ReseteazaFormularul()
        {
            _programareInEditare = null;
            NumeClientInput = string.Empty;
            ServiciuInput = null;
            SpecialistInput = Specialisti.FirstOrDefault();
            DataProgramariiInput = null;
            DurataInput = 30;
            PretPersonalizatInput = string.Empty;
            ConfirmataInput = false;
            ObservatiiInput = string.Empty;
            MesajStatus = "Formular resetat (Esc).";
        }

        private void InitializeazaDateDeTest()
        {
            var s1 = new Specialist { Id = 1, Nume = "Elena Popescu", Specializare = "Hair Stylist" };
            var s2 = new Specialist { Id = 2, Nume = "Maria Ionescu", Specializare = "Manichiuristă" };
            var s3 = new Specialist { Id = 3, Nume = "Andreea Dobre", Specializare = "Cosmeticiană / Make-up" };

            Specialisti.Add(s1);
            Specialisti.Add(s2);
            Specialisti.Add(s3);

            var initiale = new List<ProgramareSalon>
            {
                new() { Id = 1, NumeClient = "Victoria Lungu", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(1), DurataMinute = 45, Pret = 350, SpecialistAlocat = s1, Observatii = "Client fidel" },
                new() { Id = 2, NumeClient = "Dumitru Rusu", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(2), DurataMinute = 60, Pret = 250, SpecialistAlocat = s2, Observatii = "Simplu" },
                new() { Id = 3, NumeClient = "Cristina Ciobanu", Serviciu = "Tratament Facial", DataOra = DateTime.Now.AddDays(3), DurataMinute = 90, Pret = 600, SpecialistAlocat = s3, Observatii = "Ten sensibil" },
                new() { Id = 4, NumeClient = "Ion Creangă", Serviciu = "Machiaj Profesional", DataOra = DateTime.Now.AddDays(4), DurataMinute = 120, Pret = 800, SpecialistAlocat = s3, Observatii = "Eveniment" },
                new() { Id = 5, NumeClient = "Alina Răileanu", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(5), DurataMinute = 60, Pret = 400, SpecialistAlocat = s1, Observatii = "Fără vopsit" },
                new() { Id = 6, NumeClient = "Sergiu Munteanu", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(6), DurataMinute = 50, Pret = 220, SpecialistAlocat = s2, Observatii = "Clasic" },
                new() { Id = 7, NumeClient = "Natalia Codreanu", Serviciu = "Tratament Facial", DataOra = DateTime.Now.AddDays(7), DurataMinute = 75, Pret = 550, SpecialistAlocat = s3, Observatii = "Hidratare" },
                new() { Id = 8, NumeClient = "Radu Călugăru", Serviciu = "Tuns / Coafat", DataOra = DateTime.Now.AddDays(8), DurataMinute = 30, Pret = 200, SpecialistAlocat = s1, Observatii = "Tuns scurt" },
                new() { Id = 9, NumeClient = "Olga Bivol", Serviciu = "Machiaj Profesional", DataOra = DateTime.Now.AddDays(9), DurataMinute = 90, Pret = 750, SpecialistAlocat = s3, Observatii = "De seară" },
                new() { Id = 10, NumeClient = "Valeriu Gurschi", Serviciu = "Manichiură / Pedichiură", DataOra = DateTime.Now.AddDays(10), DurataMinute = 60, Pret = 280, SpecialistAlocat = s2, Observatii = "Medicală" }
            };

            foreach (var p in initiale)
            {
                Programari.Add(p);
            }
        }
    }
}
