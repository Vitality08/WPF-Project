# Tataru Vitalie — Lucrul individual TAP

**Disciplina:** Tehnologii avansate de programare · **Grupa:** PAP.2341 · **Anul de studii:** 2026–2027  
**Nr. în catalog (varianta):** 28 · **Tema:** „Salon de frumusețe”  
**Depozit:** `PAPP2341/StudiuIndividual-vitalie-tataru`

## Descriere
Aplicația „Salon de frumusețe” este o soluție desktop WPF destinată recepționerilor și administratorilor din cadrul saloanelor de înfrumusețare.
Aceasta sprijină evidența și planificarea programărilor clienților pentru servicii precum tuns/coafat, manichiură/pedichiură, tratamente faciale și machiaj profesional, 
alocând specialiștii corespunzători și calculând durata și prețul. Utilizatorii pot căuta, filtra, sorta, adăuga, edita și șterge programări (cu confirmare) 
folosind atât mouse-ul, cât și comenzi și scurtături de tastatură. Interfața include un control propriu cu proprietăți de dependență, grafică vectorială, animații, 
o scenă 3D în fereastra „Despre”, teme comutabile și persistente, stiluri/șabloane personalizate și comutare de limbă (Română / Engleză).
Logica aplicației este organizată după modelul MVVM: `MainViewModel` gestionează lista, formularul, căutarea, filtrarea, sortarea și gruparea, iar fereastra principală conține doar cod de interfață.

## Funcționalități
- [x] Layout adaptiv cu `Grid`, `DockPanel`, `StackPanel`, `GridSplitter`, `MinWidth`/`MinHeight`, meniu, bară de stare cu data curentă și confirmare la închidere.
- [x] Persistența poziției și dimensiunii ferestrei în `window_settings.json`.
- [x] Clasele-model `ProgramareSalon` și `Specialist` (relație 1:N) și colecție de test inițializată la pornire.
- [x] Vizualizare în `ListView`, căutare după text, filtrare după serviciu (`ComboBox`) și sortare (în S2 la clic pe antetul coloanei, în S6 prin `ComboBox` legat de `ICollectionView`).
- [x] Adăugarea, editarea (inclusiv la dublu clic) și ștergerea programărilor cu dialog de confirmare.
- [x] Controlul propriu `IndicatorStare` cu `DependencyProperty` (`Nivel`), `PropertyChangedCallback` și `ValidateValueCallback`, plus proprietatea atașată `AttachedProperties.HighlightBackground` la focus.
- [x] Evenimente de tastatură (`Enter`, `Esc`, `Delete`, `PreviewKeyDown` / `KeyDown`), `PreviewTextInput` pe câmpul numeric de preț, comenzi (`New`, `Save`, `Delete` cu `CanExecute`) și comanda proprie `AdaugaProgramareRapida` (`Ctrl+R`).
- [x] Comutare de limbă (`Ro.xaml` / `En.xaml`), logo vectorial (`Path` / `Ellipse`), `TransformGroup`, `DoubleAnimationUsingKeyFrames` (`EventTrigger` la `Loaded`) și scenă `Viewport3D` animată în `DespreWindow`.
- [x] Resurse partajate (`Culori.xaml`, `TemaIntunecata.xaml`, `Stiluri.xaml`), stiluri implicite (`Button`, `TextBox`), stil cu cheie și `BasedOn`, `Trigger`, `DataTrigger` și `MultiDataTrigger`, `IValueConverter` (`ConfirmareTextConverter`), `StringFormat`, `ControlTemplate` propriu pentru butoane și persistența temei/limbii (S5).
- [x] MVVM (S6): `ViewModelBase` cu `INotifyPropertyChanged` și `RelayCommand` (`ICommand`) implementate manual, `MainViewModel` ca `DataContext`, `ObservableCollection<T>` în locul `List<T>`, comenzi `Salvează` / `Editează` / `Șterge` / `Resetează` în ViewModel, căutare și filtrare prin Binding (`UpdateSourceTrigger=PropertyChanged`), `DataTemplate` pentru elementele listei (pictogramă, client, serviciu, dată, specialist, preț, stare) și serviciu de dialog (`IDialogService`).
- [x] `ICollectionView` (`CollectionViewSource.GetDefaultView`) pentru filtrare, sortare și grupare după stare, serviciu sau specialist, cu antet de grup (S6, nivel mediu).
- [x] Proiect de teste xUnit `SalonFrumusete.Tests` cu teste pentru `MainViewModel`, folosind un dialog fals (S6, nivel avansat).
- [x] Validarea datelor (`INotifyDataErrorInfo`, `Validation.ErrorTemplate`), migrări EF Core și persistența asincronă în SQLite (S7).
- [ ] Documente, tipărire și finalizare (S8).

## Capturi de ecran
![Pagina principală RO](SalonFrumusete/Capturi/etapa1-paginaprincipalaro.png)
![Pagina principală EN](SalonFrumusete/Capturi/etapa1-paginaprincipalaeng.png)
![Meniu și comenzi](SalonFrumusete/Capturi/etapa1-meniudenavigare.png)
![Fereastra Despre și scena 3D](SalonFrumusete/Capturi/etapa1-fereastradespre.png)
![Filtrarea listei](SalonFrumusete/Capturi/etapa1-filtrarea.png)
![Stiluri, Data Binding și teme S5](SalonFrumusete/Capturi/etapa2-s5-stiluri-teme.png)
![MVVM, DataTemplate și grupare S6](SalonFrumusete/Capturi/etapa2-s6-mvvm-grupare.png)
![Migrări EF Core S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-01-migrari-ef.png)
![Validare ErrorTemplate S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-02-validare-eroare.png)
![Persistență SQLite S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-03-persistenta-sqlite.png)
![Teste xUnit S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-04-teste-xunit.png)

## Tehnologii
.NET 9, WPF, C# 13, XAML, MVVM, xUnit, Git / GitHub (urmează SQLite și Entity Framework Core 9 în S7)

## Rulare
1. Clonați depozitul `PAPP2341/StudiuIndividual-vitalie-tataru` și deschideți fișierul `.slnx` din folderul `SalonFrumusete` în Visual Studio.
2. Verificați că este selectat framework-ul **.NET 9** și apăsați **F5** pentru compilare și rulare (datele de test se încarcă în memorie la pornire, iar preferințele de temă și limbă se păstrează local; persistența în baza de date SQLite se adaugă în etapele următoare din Etapa II).
3. Pentru teste: meniul **Test → Run All Tests** (proiectul `SalonFrumusete.Tests`, din folderul `LucrulIndividual-Template`; se adaugă în soluție prin **Add → Existing Project**).

## Etape
| Etapa | Tag | Data |
|-------|-----|------|
| S0 Pregătirea | v0.1-start | 06.11.2026 |
| S1 Layout | v0.2-layout | 06.11.2026 |
| S2 Controale | v0.3-controale | 07.11.2026 |
| S3 Comenzi | v0.4-comenzi | 08.11.2026 |
| S4 Grafică — Etapa I | v0.5-etapa1 | 29.11.2026 |
| S5 Stiluri | v0.6-stiluri | 29.11.2026 |
| S6 MVVM | v0.7-mvvm | 05.12.2026 |
| S7 Date | v0.8-date | 06.12.2026 |
| S8 Final — Etapa II | v1.0-final | |