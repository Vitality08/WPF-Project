using System;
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
    public class MainViewModel : ViewModelBase, IDataErrorInfo
    {
        private const string ToateServiciile = "Toate serviciile";
        private const string FaraSortare = "Fără sortare";
        private const string FaraGrupare = "Fără grupare";

        private static readonly string[] CampuriValidate =
        {
            nameof(NumeClientInput),
            nameof(ServiciuInput),
            nameof(SpecialistInput),
            nameof(DurataInput),
            nameof(PretPersonalizatInput),
            nameof(ObservatiiInput)
        };

        private readonly IDialogService _dialog;
        private readonly IProgramareService _date;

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

        // Lista afișată în ListView: filtrare, sortare și grupare prin ICollectionView
        public ICollectionView ProgramariView { get; }

        public ICommand SalveazaCommand { get; }
        public ICommand EditeazaCommand { get; }
        public ICommand StergeCommand { get; }
        public ICommand ReseteazaCommand { get; }

        public MainViewModel() : this(new DialogService(), new ProgramareService())
        {
        }

        public MainViewModel(IDialogService dialog, IProgramareService date)
        {
            _dialog = dialog;
            _date = date;

            IncarcaDate();

            ProgramariView = CollectionViewSource.GetDefaultView(Programari);
            ProgramariView.Filter = FiltreazaProgramare;

            SalveazaCommand = new RelayCommand(_ => SalveazaProgramare(), _ => EsteValid);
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

        // ----- Câmpurile formularului (cu validare) -----

        public string NumeClientInput
        {
            get => _numeClientInput;
            set
            {
                if (SetProperty(ref _numeClientInput, value))
                    NotificaValidarea();
            }
        }

        public string? ServiciuInput
        {
            get => _serviciuInput;
            set
            {
                if (SetProperty(ref _serviciuInput, value))
                    NotificaValidarea();
            }
        }

        public Specialist? SpecialistInput
        {
            get => _specialistInput;
            set
            {
                if (SetProperty(ref _specialistInput, value))
                    NotificaValidarea();
            }
        }

        public DateTime? DataProgramariiInput
        {
            get => _dataProgramariiInput;
            set => SetProperty(ref _dataProgramariiInput, value);
        }

        public double DurataInput
        {
            get => _durataInput;
            set
            {
                if (SetProperty(ref _durataInput, value))
                    NotificaValidarea();
            }
        }

        public string PretPersonalizatInput
        {
            get => _pretPersonalizatInput;
            set
            {
                if (SetProperty(ref _pretPersonalizatInput, value))
                    NotificaValidarea();
            }
        }

        public bool ConfirmataInput
        {
            get => _confirmataInput;
            set => SetProperty(ref _confirmataInput, value);
        }

        public string ObservatiiInput
        {
            get => _observatiiInput;
            set
            {
                if (SetProperty(ref _observatiiInput, value))
                    NotificaValidarea();
            }
        }

        // ----- Căutare, filtrare, sortare, grupare -----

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

        // ----- Validarea datelor (IDataErrorInfo) -----

        public string Error => string.Empty;

        public string this[string numeProprietate] => numeProprietate switch
        {
            nameof(NumeClientInput) => ValideazaNume(),
            nameof(ServiciuInput) => string.IsNullOrWhiteSpace(ServiciuInput) ? "Alegeți serviciul." : string.Empty,
            nameof(SpecialistInput) => SpecialistInput == null ? "Alegeți specialistul." : string.Empty,
            nameof(DurataInput) => DurataInput < 15 || DurataInput > 180
                ? "Durata trebuie să fie între 15 și 180 de minute."
                : string.Empty,
            nameof(PretPersonalizatInput) => ValideazaPretul(),
            nameof(ObservatiiInput) => (ObservatiiInput ?? string.Empty).Length > 200
                ? "Observațiile pot avea cel mult 200 de caractere."
                : string.Empty,
            _ => string.Empty
        };

        public bool EsteValid => CampuriValidate.All(camp => string.IsNullOrEmpty(this[camp]));

        // Mesajele afișate lângă câmpuri
        public string EroareNumeClient => this[nameof(NumeClientInput)];
        public string EroarePret => this[nameof(PretPersonalizatInput)];
        public string EroareObservatii => this[nameof(ObservatiiInput)];

        private string ValideazaNume()
        {
            string nume = (NumeClientInput ?? string.Empty).Trim();

            if (nume.Length == 0)
                return "Numele clientului este obligatoriu.";
            if (nume.Length < 2)
                return "Numele trebuie să aibă cel puțin 2 caractere.";
            if (nume.Length > 50)
                return "Numele poate avea cel mult 50 de caractere.";

            return string.Empty;
        }

        private string ValideazaPretul()
        {
            string text = (PretPersonalizatInput ?? string.Empty).Trim();

            if (text.Length == 0)
                return string.Empty; // gol = preț calculat automat (durată x 4)

            if (!decimal.TryParse(text, out decimal pret))
                return "Prețul trebuie să fie un număr.";
            if (pret <= 0)
                return "Prețul trebuie să fie mai mare decât 0.";
            if (pret > 100000)
                return "Prețul nu poate depăși 100000 MDL.";

            return string.Empty;
        }

        private void NotificaValidarea()
        {
            OnPropertyChanged(nameof(EroareNumeClient));
            OnPropertyChanged(nameof(EroarePret));
            OnPropertyChanged(nameof(EroareObservatii));
            OnPropertyChanged(nameof(EsteValid));
        }

        // ----- Filtrare, sortare, grupare -----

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

        // ----- Operațiile cu baza de date (CRUD) -----

        // Rulează o operație cu baza de date; excepțiile sunt prinse și afișate prietenos
        private bool Executa(Action operatie, string mesajEroare)
        {
            try
            {
                operatie();
                return true;
            }
            catch (Exception ex)
            {
                _dialog.Atentie($"{mesajEroare}\n\nDetalii: {ex.GetBaseException().Message}", "Eroare bază de date");
                MesajStatus = mesajEroare;
                return false;
            }
        }

        private void IncarcaDate()
        {
            Executa(() =>
            {
                _date.InitializeazaBaza();

                foreach (var specialist in _date.CitesteSpecialisti())
                    Specialisti.Add(specialist);

                foreach (var programare in _date.CitesteProgramari())
                    Programari.Add(programare);
            }, "Nu s-au putut încărca datele din baza de date.");
        }

        private void SalveazaProgramare()
        {
            if (!EsteValid)
            {
                _dialog.Atentie("Corectați câmpurile marcate înainte de a salva.", "Date invalide");
                return;
            }

            int durata = (int)Math.Round(DurataInput);
            decimal pret = decimal.TryParse(PretPersonalizatInput?.Trim(), out decimal pretIntrodus) && pretIntrodus > 0
                ? pretIntrodus
                : durata * 4m;

            string serviciu = ServiciuInput!;
            DateTime dataOra = DataProgramariiInput ?? DateTime.Now;
            Specialist specialist = SpecialistInput!;

            if (_programareInEditare == null)
            {
                var noua = new ProgramareSalon
                {
                    NumeClient = NumeClientInput.Trim(),
                    Serviciu = serviciu,
                    DataOra = dataOra,
                    DurataMinute = durata,
                    Pret = pret,
                    EsteConfirmata = ConfirmataInput,
                    SpecialistAlocat = specialist,
                    SpecialistId = specialist.Id,
                    Observatii = ObservatiiInput
                };

                if (!Executa(() => _date.Adauga(noua), "Nu s-a putut salva programarea în baza de date."))
                    return;

                Programari.Add(noua);
                _dialog.Informare("Programare adăugată cu succes!", "Succes");
                ReseteazaFormularul();
                MesajStatus = $"Programare adăugată pentru {noua.NumeClient}.";
            }
            else
            {
                var modificata = new ProgramareSalon
                {
                    Id = _programareInEditare.Id,
                    NumeClient = NumeClientInput.Trim(),
                    Telefon = _programareInEditare.Telefon,
                    Serviciu = serviciu,
                    DataOra = dataOra,
                    DurataMinute = durata,
                    Pret = pret,
                    EsteConfirmata = ConfirmataInput,
                    SpecialistAlocat = specialist,
                    SpecialistId = specialist.Id,
                    Observatii = ObservatiiInput
                };

                if (!Executa(() => _date.Modifica(modificata), "Nu s-a putut actualiza programarea în baza de date."))
                    return;

                // Baza de date a fost actualizată; sincronizăm și obiectul afișat în listă
                _programareInEditare.NumeClient = modificata.NumeClient;
                _programareInEditare.Serviciu = modificata.Serviciu;
                _programareInEditare.DataOra = modificata.DataOra;
                _programareInEditare.DurataMinute = modificata.DurataMinute;
                _programareInEditare.Pret = modificata.Pret;
                _programareInEditare.EsteConfirmata = modificata.EsteConfirmata;
                _programareInEditare.SpecialistAlocat = modificata.SpecialistAlocat;
                _programareInEditare.SpecialistId = modificata.SpecialistId;
                _programareInEditare.Observatii = modificata.Observatii;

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

            if (!Executa(() => _date.Sterge(deSters), "Nu s-a putut șterge programarea din baza de date."))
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
            ServiciuInput = ServiciiDisponibile.FirstOrDefault();
            SpecialistInput = Specialisti.FirstOrDefault();
            DataProgramariiInput = null;
            DurataInput = 30;
            PretPersonalizatInput = string.Empty;
            ConfirmataInput = false;
            ObservatiiInput = string.Empty;
            MesajStatus = "Formular resetat (Esc).";
        }
    }
}
