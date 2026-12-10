using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using SalonFrumusete.Commands;
using SalonFrumusete.Converters;
using SalonFrumusete.Models;
using SalonFrumusete.Services;

namespace SalonFrumusete.ViewModels
{
    public class MainViewModel : ViewModelBase, INotifyDataErrorInfo
    {
        private const string ToateServiciile = "Toate serviciile";
        private const string FaraSortare = "Fără sortare";
        private const string FaraGrupare = "Fără grupare";

        private readonly IDialogService _dialog;
        private readonly IProgramareService _date;
        private readonly Dictionary<string, List<string>> _eroriPeCamp = new();

        private ProgramareSalon? _programareSelectata;
        private ProgramareSalon? _programareInEditare;

        private string _numeClientInput = string.Empty;
        private string _telefonInput = string.Empty;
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
        private bool _esteOcupat;

        public ObservableCollection<ProgramareSalon> Programari { get; } = new();
        public ObservableCollection<Specialist> Specialisti { get; } = new();

        public ObservableCollection<string> ServiciiDisponibile { get; } = new()
        {
            "Tuns / Coafat",
            "Manichiură / Pedichiură",
            "Tratament Facial",
            "Machiaj Profesional"
        };

        // Se construiește în constructor din ServiciiDisponibile, ca lista serviciilor să existe într-un singur loc
        public ObservableCollection<string> OptiuniFiltruServiciu { get; }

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

        public ICollectionView ProgramariView { get; }

        public ICommand SalveazaCommand { get; }
        public ICommand EditeazaCommand { get; }
        public ICommand StergeCommand { get; }
        public ICommand ReseteazaCommand { get; }

        // Reinterogheaza baza SQLite pentru ca raportul sa contina cele mai recente date.
        public Task<List<ProgramareSalon>> CitesteProgramariPentruRaportAsync()
        {
            return _date.CitesteProgramariAsync();
        }

        // Reinterogheaza baza SQLite si pastreaza doar programarile care respecta filtrul curent
        // (serviciul ales si textul din casuta de cautare), la fel ca lista din fereastra principala.
        public async Task<List<ProgramareSalon>> CitesteProgramariFiltrateAsync()
        {
            var toate = await _date.CitesteProgramariAsync();
            return toate.Where(SePotrivesteFiltrului).ToList();
        }

        // Descrierea filtrului curent, afisata in antetul raportului.
        public string DescriereFiltruCurent
        {
            get
            {
                bool toateServiciile = string.IsNullOrWhiteSpace(FiltruServiciu) || FiltruServiciu == ToateServiciile;
                string serviciu = toateServiciile ? "toate serviciile" : FiltruServiciu.Trim();
                string text = TextCautare.Trim();

                return text.Length == 0
                    ? $"Serviciu: {serviciu}"
                    : $"Serviciu: {serviciu}; cautare: \"{text}\"";
            }
        }

        public MainViewModel() : this(new DialogService(), new ProgramareService())
        {
        }

        public MainViewModel(IDialogService dialog, IProgramareService date)
        {
            _dialog = dialog;
            _date = date;

            OptiuniFiltruServiciu = new ObservableCollection<string>(
                new[] { ToateServiciile }.Concat(ServiciiDisponibile));

            ProgramariView = CollectionViewSource.GetDefaultView(Programari);
            ProgramariView.Filter = FiltreazaProgramare;

            SalveazaCommand = new RelayCommand(_ => _ = SalveazaProgramareAsync(), _ => EsteValid && !EsteOcupat);
            EditeazaCommand = new RelayCommand(_ => IncarcaInFormular(ProgramareSelectata!),
                _ => ProgramareSelectata != null && !EsteOcupat);
            StergeCommand = new RelayCommand(_ => _ = StergeProgramareSelectataAsync(),
                _ => ProgramareSelectata != null && !EsteOcupat);
            ReseteazaCommand = new RelayCommand(_ => ReseteazaFormularul(), _ => !EsteOcupat);

            ReseteazaFormularul();
            MesajStatus = "Gata - Sistem Salon de Frumusețe";

            _ = IncarcaDateAsync();
        }

        public bool EsteOcupat
        {
            get => _esteOcupat;
            set
            {
                if (SetProperty(ref _esteOcupat, value))
                    CommandManager.InvalidateRequerySuggested();
            }
        }

        public ProgramareSalon? ProgramareSelectata
        {
            get => _programareSelectata;
            set => SetProperty(ref _programareSelectata, value);
        }

        // ----- Câmpurile formularului (validare în timp real cu INotifyDataErrorInfo) -----

        public string NumeClientInput
        {
            get => _numeClientInput;
            set
            {
                if (SetProperty(ref _numeClientInput, value))
                    ValideazaProprietate(nameof(NumeClientInput));
            }
        }

        public string TelefonInput
        {
            get => _telefonInput;
            set
            {
                if (SetProperty(ref _telefonInput, value))
                    ValideazaProprietate(nameof(TelefonInput));
            }
        }

        public string? ServiciuInput
        {
            get => _serviciuInput;
            set
            {
                if (SetProperty(ref _serviciuInput, value))
                    ValideazaProprietate(nameof(ServiciuInput));
            }
        }

        public Specialist? SpecialistInput
        {
            get => _specialistInput;
            set
            {
                if (SetProperty(ref _specialistInput, value))
                    ValideazaProprietate(nameof(SpecialistInput));
            }
        }

        public DateTime? DataProgramariiInput
        {
            get => _dataProgramariiInput;
            set
            {
                if (SetProperty(ref _dataProgramariiInput, value))
                    ValideazaProprietate(nameof(DataProgramariiInput));
            }
        }

        public double DurataInput
        {
            get => _durataInput;
            set
            {
                if (SetProperty(ref _durataInput, value))
                    ValideazaProprietate(nameof(DurataInput));
            }
        }

        public string PretPersonalizatInput
        {
            get => _pretPersonalizatInput;
            set
            {
                if (SetProperty(ref _pretPersonalizatInput, value))
                    ValideazaProprietate(nameof(PretPersonalizatInput));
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
                    ValideazaProprietate(nameof(ObservatiiInput));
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

        // ----- INotifyDataErrorInfo -----

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public bool HasErrors => _eroriPeCamp.Values.Any(lista => lista.Count > 0);

        public bool EsteValid => !HasErrors;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return _eroriPeCamp.Values.SelectMany(e => e).ToList();

            return _eroriPeCamp.TryGetValue(propertyName, out var erori)
                ? erori
                : Enumerable.Empty<string>();
        }

        public string ObtineEroriText(string propertyName)
        {
            var erori = GetErrors(propertyName).Cast<string>().ToList();
            return string.Join(Environment.NewLine, erori);
        }

        public string EroareNumeClient => ObtineEroriText(nameof(NumeClientInput));
        public string EroareTelefon => ObtineEroriText(nameof(TelefonInput));
        public string EroarePret => ObtineEroriText(nameof(PretPersonalizatInput));
        public string EroareObservatii => ObtineEroriText(nameof(ObservatiiInput));

        private void ValideazaToateCampurile()
        {
            ValideazaProprietate(nameof(NumeClientInput), notificaLaFinal: false);
            ValideazaProprietate(nameof(TelefonInput), notificaLaFinal: false);
            ValideazaProprietate(nameof(ServiciuInput), notificaLaFinal: false);
            ValideazaProprietate(nameof(SpecialistInput), notificaLaFinal: false);
            ValideazaProprietate(nameof(DataProgramariiInput), notificaLaFinal: false);
            ValideazaProprietate(nameof(DurataInput), notificaLaFinal: false);
            ValideazaProprietate(nameof(PretPersonalizatInput), notificaLaFinal: false);
            ValideazaProprietate(nameof(ObservatiiInput), notificaLaFinal: true);
        }

        private void ValideazaProprietate(string propertyName, bool notificaLaFinal = true)
        {
            var eroriNoi = propertyName switch
            {
                nameof(NumeClientInput) => EvalueazaNumeClient(),
                nameof(TelefonInput) => EvalueazaTelefon(),
                nameof(ServiciuInput) => EvalueazaServiciu(),
                nameof(SpecialistInput) => EvalueazaSpecialist(),
                nameof(DataProgramariiInput) => EvalueazaDataProgramarii(),
                nameof(DurataInput) => EvalueazaDurata(),
                nameof(PretPersonalizatInput) => EvalueazaPret(),
                nameof(ObservatiiInput) => EvalueazaObservatii(),
                _ => new List<string>()
            };

            if (eroriNoi.Count > 0)
                _eroriPeCamp[propertyName] = eroriNoi;
            else
                _eroriPeCamp.Remove(propertyName);

            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));

            if (notificaLaFinal)
            {
                OnPropertyChanged(nameof(HasErrors));
                OnPropertyChanged(nameof(EsteValid));
                OnPropertyChanged(nameof(EroareNumeClient));
                OnPropertyChanged(nameof(EroareTelefon));
                OnPropertyChanged(nameof(EroarePret));
                OnPropertyChanged(nameof(EroareObservatii));
            }
        }

        private List<string> EvalueazaNumeClient()
        {
            var erori = new List<string>();
            string nume = (NumeClientInput ?? string.Empty).Trim();

            if (nume.Length == 0)
                erori.Add("Numele clientului este obligatoriu.");
            if (nume.Length > 0 && nume.Length < 2)
                erori.Add("Numele trebuie să aibă cel puțin 2 caractere.");
            if (nume.Length > 50)
                erori.Add("Numele poate avea cel mult 50 de caractere.");

            return erori;
        }

        private List<string> EvalueazaTelefon()
        {
            var erori = new List<string>();
            string tel = (TelefonInput ?? string.Empty).Trim();

            if (tel.Length == 0)
                return erori;

            if (tel.Length < 6)
                erori.Add("Telefonul trebuie să aibă cel puțin 6 caractere.");
            if (tel.Length > 20)
                erori.Add("Telefonul poate avea cel mult 20 de caractere.");
            if (!tel.All(ch => char.IsDigit(ch) || ch is '+' or '-' or ' ' or '(' or ')'))
                erori.Add("Telefonul conține caractere nepermise.");

            return erori;
        }

        private List<string> EvalueazaServiciu()
        {
            var erori = new List<string>();
            if (string.IsNullOrWhiteSpace(ServiciuInput))
                erori.Add("Alegeți serviciul.");
            return erori;
        }

        private List<string> EvalueazaSpecialist()
        {
            var erori = new List<string>();
            if (SpecialistInput == null)
                erori.Add("Alegeți specialistul.");
            return erori;
        }

        private List<string> EvalueazaDataProgramarii()
        {
            var erori = new List<string>();
            if (DataProgramariiInput.HasValue && DataProgramariiInput.Value.Year < 2020)
                erori.Add("Data programării este prea veche.");
            return erori;
        }

        private List<string> EvalueazaDurata()
        {
            var erori = new List<string>();
            if (DurataInput < 15 || DurataInput > 180)
                erori.Add("Durata trebuie să fie între 15 și 180 de minute.");
            if (Math.Abs(DurataInput % 5) > 0.001)
                erori.Add("Durata trebuie să fie multiplu de 5 minute.");
            return erori;
        }

        private List<string> EvalueazaPret()
        {
            var erori = new List<string>();
            string text = (PretPersonalizatInput ?? string.Empty).Trim();

            if (text.Length == 0)
                return erori;

            if (!decimal.TryParse(text, out decimal pret))
            {
                erori.Add("Prețul trebuie să fie un număr valid.");
                return erori;
            }

            if (pret <= 0)
                erori.Add("Prețul trebuie să fie mai mare decât 0.");
            if (pret > 100000)
                erori.Add("Prețul nu poate depăși 100000 MDL.");

            return erori;
        }

        private List<string> EvalueazaObservatii()
        {
            var erori = new List<string>();
            string obs = ObservatiiInput ?? string.Empty;

            if (obs.Length > 200)
                erori.Add("Observațiile pot avea cel mult 200 de caractere.");
            if (obs.Trim().Length == 1)
                erori.Add("Observația este prea scurtă dacă este completată.");

            return erori;
        }

        // ----- Filtrare, sortare, grupare -----

        private bool FiltreazaProgramare(object element)
        {
            return element is ProgramareSalon p && SePotrivesteFiltrului(p);
        }

        // Aceeasi regula de filtrare este folosita si pentru lista, si pentru raport.
        private bool SePotrivesteFiltrului(ProgramareSalon p)
        {
            string text = TextCautare.Trim();
            bool potrivireText = text.Length == 0 ||
                                 p.NumeClient.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
                                 p.Serviciu.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
                                 p.Telefon.Contains(text, StringComparison.CurrentCultureIgnoreCase);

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

        // ----- Operațiile asincrone cu baza de date prin IProgramareService -----

        private async Task<bool> ExecutaAsync(Func<Task> operatie, string mesajEroare)
        {
            try
            {
                EsteOcupat = true;
                await operatie();
                return true;
            }
            catch (Exception ex)
            {
                _dialog.Atentie($"{mesajEroare}\n\nDetalii: {ex.GetBaseException().Message}", "Eroare bază de date");
                MesajStatus = mesajEroare;
                return false;
            }
            finally
            {
                EsteOcupat = false;
            }
        }

        private async Task IncarcaDateAsync()
        {
            await ExecutaAsync(async () =>
            {
                await _date.InitializeazaBazaAsync();

                var specialisti = await _date.CitesteSpecialistiAsync();
                Specialisti.Clear();
                foreach (var specialist in specialisti)
                    Specialisti.Add(specialist);

                var programari = await _date.CitesteProgramariAsync();
                Programari.Clear();
                foreach (var programare in programari)
                    Programari.Add(programare);

                SpecialistInput ??= Specialisti.FirstOrDefault();
                ValideazaProprietate(nameof(SpecialistInput));
            }, "Nu s-au putut încărca datele din baza de date.");
        }

        private async Task SalveazaProgramareAsync()
        {
            ValideazaToateCampurile();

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
            string telefon = (TelefonInput ?? string.Empty).Trim();
            string observatii = (ObservatiiInput ?? string.Empty).Trim();

            if (_programareInEditare == null)
            {
                var noua = new ProgramareSalon
                {
                    NumeClient = NumeClientInput.Trim(),
                    Telefon = telefon,
                    Serviciu = serviciu,
                    DataOra = dataOra,
                    DurataMinute = durata,
                    Pret = pret,
                    EsteConfirmata = ConfirmataInput,
                    SpecialistAlocat = specialist,
                    SpecialistId = specialist.Id,
                    Observatii = observatii
                };

                if (!await ExecutaAsync(() => _date.AdaugaAsync(noua), "Nu s-a putut salva programarea în baza de date."))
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
                    Telefon = telefon,
                    Serviciu = serviciu,
                    DataOra = dataOra,
                    DurataMinute = durata,
                    Pret = pret,
                    EsteConfirmata = ConfirmataInput,
                    SpecialistAlocat = specialist,
                    SpecialistId = specialist.Id,
                    Observatii = observatii
                };

                if (!await ExecutaAsync(() => _date.ModificaAsync(modificata), "Nu s-a putut actualiza programarea în baza de date."))
                    return;

                int index = Programari.IndexOf(_programareInEditare);
                if (index >= 0)
                    Programari[index] = modificata;

                _dialog.Informare("Programare modificată cu succes!", "Succes");
                ReseteazaFormularul();
                MesajStatus = $"Programare actualizată pentru {modificata.NumeClient}.";
            }
        }

        private void IncarcaInFormular(ProgramareSalon p)
        {
            _programareInEditare = p;
            NumeClientInput = p.NumeClient;
            TelefonInput = p.Telefon;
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

            ValideazaToateCampurile();
            MesajStatus = $"Editare: {p.NumeClient}.";
        }

        private async Task StergeProgramareSelectataAsync()
        {
            if (ProgramareSelectata == null)
                return;

            var deSters = ProgramareSelectata;

            bool confirmat = _dialog.Confirma(
                $"Sigur doriți să ștergeți programarea pentru clientul {deSters.NumeClient}?",
                "Confirmare ștergere");

            if (!confirmat)
                return;

            if (!await ExecutaAsync(() => _date.StergeAsync(deSters), "Nu s-a putut șterge programarea din baza de date."))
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
            TelefonInput = string.Empty;
            ServiciuInput = ServiciiDisponibile.FirstOrDefault();
            SpecialistInput = Specialisti.FirstOrDefault();
            DataProgramariiInput = null;
            DurataInput = 30;
            PretPersonalizatInput = string.Empty;
            ConfirmataInput = false;
            ObservatiiInput = string.Empty;
            ValideazaToateCampurile();
            MesajStatus = "Formular resetat (Esc).";
        }
    }
}
