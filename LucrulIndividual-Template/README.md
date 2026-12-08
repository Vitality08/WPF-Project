# Tataru Vitalie — Lucrul individual TAP

**Disciplina:** Tehnologii avansate de programare · **Grupa:** PAP.2341 · **Anul de studii:** 2026–2027  
**Nr. în catalog (varianta):** 28 · **Tema:** „Salon de frumusețe”  
**Depozit:** `PAPP2341/StudiuIndividual-vitalie-tataru`

## Descriere

Aplicația „Salon de frumusețe” este o soluție desktop dezvoltată în WPF, destinată gestionării programărilor într-un salon de înfrumusețare.
Aplicația permite administrarea clienților, serviciilor, specialiștilor și programărilor, oferind funcționalități de adăugare, editare, ștergere, căutare, filtrare, sortare și grupare.
Datele sunt gestionate prin Entity Framework Core și stocate într-o bază de date SQLite. Proiectul utilizează arhitectura MVVM, validarea datelor, comenzi și servicii pentru separarea responsabilităților.
Interfața include teme luminoasă și întunecată, localizare în română și engleză, elemente grafice vectoriale, animații și o fereastră „Despre” cu scenă 3D.
În etapa finală S8 au fost adăugate ghidul de utilizare bazat pe FlowDocumentReader și raportul dinamic al programărilor neconfirmate. Raportul este reîncărcat din SQLite, conține antet, data generării și un tabel construit din cod, apoi poate fi tipărit prin PrintDialog.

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
- [x] Ghid de utilizare (S8): document FlowDocument afișat prin FlowDocumentReader, cu titluri, paragrafe, liste și tabel, accesibil din meniul Ajutor.
- [x] Raport dinamic (S8, nivel mediu): reinterogarea bazei SQLite la generarea raportului, filtrarea programărilor neconfirmate și construirea tabelului dinamic din cod; raportul include antet, data generării și numărul de înregistrări.
- [x] Tipărire (S8): utilizarea PrintDialog și a interfeței IDocumentPaginatorSource pentru transmiterea documentului către sistemul de tipărire.
- [x] Documentație finală: actualizarea README.md și JURNAL.md.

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
![Raport dinamic S8 — tabel generat din SQLite](SalonFrumusete/Capturi/s8-04-raport-dinamic.png)
![PrintDialog S8 — nivel mediu](SalonFrumusete/Capturi/s8-05-printdialog-mediu.png)

## Tehnologii

- C# 13 și .NET 9
- WPF și XAML
- Entity Framework Core 9
- SQLite
- Arhitectura MVVM
- LINQ
- xUnit
- Git și GitHub
- FlowDocumentReader și PrintDialog

## Rulare

1. Clonează depozitul GitHub.
2. Deschide soluția `.slnx` în Visual Studio.
3. Verifică instalarea .NET 9 SDK.
4. Restaurează pachetele NuGet dacă este necesar.
5. Selectează proiectul WPF `SalonFrumusete` ca proiect de pornire.
6. Apasă F5 pentru compilare și rulare.
Aplicația utilizează SQLite și Entity Framework Core pentru persistența datelor. Baza de date este inițializată și actualizată prin migrările configurate în proiect.
Pentru rularea testelor, selectează proiectul `SalonFrumusete.Tests` în Test Explorer și execută Run All Tests.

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
| S8 Finalizare — Etapa II | v1.0-final | 08.12.2026 |