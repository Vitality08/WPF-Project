# Jurnal de lucru — Tataru Vitalie, proiectul SalonFrumusete

## Sesiuni de lucru
| Data | Ore | Etapa | Ce am realizat | Dificultăți și rezolvare | Surse/IA |
|------|-----|-------|----------------|--------------------------|----------|
| 06.11 | 2,5 | S0–S1 | Depozit, proiect WPF .NET 9, structura layout-ului, meniu, bară de stare, `DespreWindow` | Alinierea containerelor la redimensionare și respectarea dimensiunilor minime | Visual Studio, docs MS |
| 07.11 | 2,5 | S2 | Clasele `ProgramareSalon` și `Specialist`, `ListView`, căutare, filtrare, sortare, dicționare `Ro`/`En` | Potrivirea numelui proprietății `Pret` la sortare și păstrarea dicționarelor la schimbarea limbii | Visual Studio, docs MS |
| 08.11 | 3,0 | S3 | `IndicatorStare` (`DependencyProperty` + callback + validare), `AttachedProperties`, comenzi și scurtături, `PreviewKeyDown`/`KeyDown` | Unificarea ștergerii prin `ApplicationCommands.Delete` și evitarea blocării tastelor în câmpurile de text | Visual Studio, asistent IA |
| 29.11 | 3,0 | S4 | Logo vectorial (`Path`/`Ellipse`), `TransformGroup`, `DoubleAnimationUsingKeyFrames`, `Viewport3D`, `WindowSettings`, capturi și documentație Etapa I | Configurarea centrului de rotație/scalare, sincronizarea specialistului/prețului și alinierea căilor capturilor | Visual Studio, asistent IA |
| 29.11 | 2,5 | S5 | `Culori.xaml`, `TemaIntunecata.xaml`, `Stiluri.xaml` (stiluri implicite `Button`/`TextBox`, `BasedOn`, `DataTrigger`, `MultiDataTrigger`, `ControlTemplate`), `IValueConverter`, comutare teme/limbi și persistența temei/limbii | Rezolvarea `IOException` la încărcarea `TemaIntunecata.xaml` prin crearea fișierului în `Resources/` și folosirea `DynamicResource` pe proprietățile dependente de temă | Visual Studio, docs MS, asistent IA |
| 05.12 | 4,0 | S6 | `ViewModelBase`, `RelayCommand`, `MainViewModel` ca `DataContext`, `ObservableCollection`, comenzi `ICommand`, căutare/filtrare prin Binding, `DataTemplate` pentru listă, `IDialogService`, `ICollectionView` (sortare, grupare cu antet), proiect de teste xUnit (14 teste), aducerea ramurii `etapa/s5-stiluri` în ramura S6 | Codul S5 nu ajunsese în `main`; fișierul `.exe` blocat de o instanță rămasă pornită (`MSB3027`) | Visual Studio, docs MS, asistent IA |
| 06.12 | 3,5 | S7 | `INotifyDataErrorInfo` (erori multiple per câmp, validare la modificare), `Style` cu `Validation.ErrorTemplate` propriu, câmp `Telefon` în formular și CRUD, izolare prin `IProgramareService`/`ProgramareService`, migrări EF Core (`InitialCreate`, `AdaugaTelefonSpecialist`, `ActualizareSchemaSalon` cu `MigrateAsync`), operații asincrone (`ToListAsync`, `SaveChangesAsync`), capturi `s7-01`–`s7-04` | Neconcordanță inițială de versiuni (`dotnet-ef` / pachete `11.0.0` vs `net9.0-windows`) și eroare `PendingModelChangesWarning` la `MigrateAsync`; rezolvate prin alinierea pachetelor și `dotnet-ef` la `9.0.0` și generarea migrării de actualizare a schemei | Visual Studio, docs MS, asistent IA |
| 08.12 | — | S8 | Fereastra „Ghid de utilizare” cu FlowDocumentReader, document cu titluri, paragrafe, liste și tabel; raport al programărilor neconfirmate din baza SQLite și tipărire prin PrintDialog; actualizarea documentației finale | Integrarea ferestrei de ghid în meniul Ajutor și utilizarea IDocumentPaginatorSource pentru transmiterea documentului către PrintDialog | Visual Studio, documentație Microsoft, asistent IA |
| 08.12 | — | S8 – nivel mediu | Raport dinamic: reinterogarea SQLite la generare, filtrarea programărilor neconfirmate și construirea unui tabel dinamic în FlowDocument; adăugarea antetului și datei generării | Separarea construirii documentului în `RaportService` și păstrarea accesului la date prin serviciul existent | Visual Studio, documentație Microsoft, asistent IA |

## Reflecții pe etape

### Reflecția etapei S1 (Interfața și layout-ul)
- **Ce am realizat:** structura ferestrei principale (`Grid`, `GroupBox`, `ListView`, `Menu`, `StatusBar`), fereastra `DespreWindow` și organizarea inițială a controalelor pentru gestionarea programărilor din salon.
- **Ce a fost mai dificil și cum am rezolvat:** păstrarea proporțiilor la redimensionarea ferestrei fără suprapuneri; am folosit `Grid` cu dimensiuni relative (`*` și `Auto`), `ScrollViewer` acolo unde este necesar și dimensiuni minime (`MinWidth`, `MinHeight`).
- **Ce aș face diferit:** aș defini de la început spațierea și marginile uniforme pe controale pentru a evita ajustările repetate din etapele următoare.

### Reflecția etapei S2 (Elementele de control și legarea datelor)
- **Ce am realizat:** modelele `ProgramareSalon` și `Specialist`, popularea `ListView`, filtrarea după serviciu și căutarea după text, sortarea la click pe antetul coloanelor și dicționarele de limbă `Ro.xaml` / `En.xaml`.
- **Ce a fost mai dificil și cum am rezolvat:** sincronizarea numelui coloanelor cu proprietățile sortate și păstrarea dicționarelor active în `MergedDictionaries`; am aliniat numele proprietăților și am înlocuit dicționarele de limbă fără a pierde restul resurselor.
- **Ce aș face diferit:** aș centraliza toate cheile de text din `Ro.xaml` și `En.xaml` încă de la prima versiune a interfeței.

### Reflecția etapei S3 (Proprietăți de dependență, evenimente și comenzi)
- **Ce am realizat:** controlul `IndicatorStare` cu `DependencyProperty` (callback de modificare și validare a valorii), proprietățile atașate (`AttachedProperties`), comenzi (`ApplicationCommands` și comenzi proprii) și gestionarea evenimentelor `PreviewKeyDown` (tunneling) și `KeyDown` (bubbling).
- **Ce a fost mai dificil și cum am rezolvat:** evitarea interceptării tastelor `Enter` și `Delete` atunci când focusul este într-un câmp text (`TextBox`); am verificat elementul focalizat înainte de a marca `e.Handled = true` și am unificat ștergerea în `StergeSelectat()`.
- **Ce aș face diferit:** aș testa mai devreme toate combinațiile de taste (`Enter`, `Esc`, `Delete`, `Ctrl+N`, `Ctrl+S`) în diferite stări ale formularului.

### Reflecția etapei S4 (Grafică și animație)
- **Ce am realizat:**
  - *Minim:* logo vectorial desenat cu `Path` și `Ellipse` și animație la încărcarea ferestrei.
  - *Mediu:* `TransformGroup` (`RotateTransform`, `ScaleTransform`) și animație cu cadre cheie (`DoubleAnimationUsingKeyFrames` cu `EasingDoubleKeyFrame` și `SplineDoubleKeyFrame`) declanșată prin `EventTrigger` la `Loaded`.
  - *Avansat:* scenă 3D animată (`Viewport3D`, `PerspectiveCamera`, `AmbientLight` și `DirectionalLight`, `MeshGeometry3D` și `DoubleAnimation` pe `AxisAngleRotation3D.Angle`) în `DespreWindow`, plus salvarea/restaurarea poziției și dimensiunii ferestrei (`WindowSettings`).
- **Ce a fost mai dificil și cum am rezolvat:** configurarea centrului de rotație și verificarea căilor capturilor de ecran în documentație; am ajustat centrele de transformare și căile relative către `SalonFrumusete/Capturi/`.
- **Ce aș face diferit:** aș face commit-uri separate pe fiecare nivel (minim, mediu, avansat) pe măsură ce verific fiecare componentă.

### Reflecția etapei S5 (Resurse, stiluri, Data Binding și teme)
- **Ce am realizat:**
  - *Minim:* stiluri implicite (fără `x:Key`) pentru `Button` și `TextBox`, stil cu cheie (`StilGroupBoxSalon`), stil `BasedOn` (`StilEtichetaEvidentiata`), `Trigger` (`IsMouseOver`) și `DataTrigger` (`EsteConfirmata`), converter propriu (`ConfirmareTextConverter` în `Converters`), `StringFormat` pentru dată și preț și două teme (`Culori.xaml` și `TemaIntunecata.xaml`) comutate din meniul **Vizualizare**.
  - *Mediu:* `MultiDataTrigger` pe `StilRandListaProgramare` (`EsteConfirmata` și `DurataMinute` = `120`) și păstrarea temei alese la următoarea pornire (`tema-s5.txt`).
  - *Avansat:* `ControlTemplate` propriu (`SablonButonSalon`) pentru butoane și localizare română/engleză prin dicționare (`Ro.xaml` / `En.xaml`) comutată din meniu și păstrată la repornire (`limba-s5.txt`).
- **Diferența `StaticResource` vs `DynamicResource` pe exemplul proiectului meu:**
  - **`StaticResource`** citește valoarea resursei o singură dată la încărcarea XAML-ului. Îl folosesc acolo unde resursa rămâne fixă pe durata rulării (de exemplu `SablonButonSalon` sau un converter). Dacă aș folosi `StaticResource` pentru culorile temei (`BrushFundalFereastra`, `BrushFundalCard`, `BrushPrimar`, `BrushTextPrincipal`), acestea nu s-ar schimba la apăsarea opțiunilor din meniul **Vizualizare**.
  - **`DynamicResource`** urmărește resursa în timp real și actualizează automat controalele când se modifică `MergedDictionaries`. Îl folosesc pe culorile și pensulele temei (`BrushFundalFereastra`, `BrushFundalCard`, `BrushTextPrincipal`, `BrushPrimar`) și pe șirurile de localizare (`TitleApp`, `BtnSave`, etc.), astfel încât schimbarea temei sau a limbii se aplică imediat în timpul execuției.
- **Ce a fost mai dificil și cum am rezolvat:** eroarea `IOException` la încărcarea `TemaIntunecata.xaml` și actualizarea completă a culorilor la schimbarea temei; am creat `Resources/TemaIntunecata.xaml`, am înlocuit dicționarul de temă din `MergedDictionaries` și am folosit `DynamicResource` pe elementele vizuale.
- **Ce aș face diferit:** aș crea de la început toate fișierele de temă și aș verifica toate cheile de culoare înainte de a rula testul de comutare.

### Reflecția etapei S6 (MVVM, colecții și șabloane de date)
- **Ce am realizat:**
  - *Minim:* `ViewModelBase` (`INotifyPropertyChanged`, `SetProperty`) și `RelayCommand` implementate manual; `MainViewModel` setat ca `DataContext` al ferestrei; `ObservableCollection<T>` în locul `List<T>`; comenzile `Salvează`, `Editează`, `Șterge` și `Resetează` ca `ICommand` în ViewModel; căutarea și filtrarea legate prin Binding cu `UpdateSourceTrigger=PropertyChanged`; `DataTemplate` pentru elementele listei (pictogramă desenată în XAML, client, serviciu, dată, specialist, preț și stare). Mesajele `MessageBox` au fost mutate într-un serviciu de dialog (`IDialogService` / `DialogService`), iar code-behind-ul ferestrei principale a scăzut de la 525 la 262 de linii și conține doar cod de interfață.
  - *Mediu:* `ICollectionView` (`CollectionViewSource.GetDefaultView`) pentru filtrare și sortare (prin `SortDescriptions`) și grupare (prin `PropertyGroupDescription`) după stare, serviciu sau specialist, cu antet de grup (`GroupStyle`). Pentru grupul „Stare” am refolosit `ConfirmareTextConverter`, ca antetul să afișeze „Confirmată” / „În așteptare”.
  - *Avansat:* proiectul de teste xUnit `SalonFrumusete.Tests` cu 14 teste pentru `MainViewModel` (adăugare, editare, ștergere cu și fără confirmare, validarea butonului Salvează, căutare, filtrare, sortare, grupare, resetare), folosind `FakeDialogService` în locul ferestrelor `MessageBox`.
- **Ce a fost mai dificil și cum am rezolvat:** codul S5 (resurse, stiluri, teme) rămăsese doar pe ramura `etapa/s5-stiluri`, pentru că ultimul commit de documentație S5 fusese făcut direct pe `main`; ramura S6 pornise din acel `main` și nu avea stilurile. Am unit ramura S5 în ramura S6 (`git merge`), fără conflicte, apoi am continuat S6. Tag-ul `v0.6-stiluri` a rămas pe commit-ul de la finalul S4 și nu mai poate fi mutat. O altă problemă a fost eroarea `MSB3027` (fișierul `.exe` blocat de o instanță a aplicației rămasă pornită), rezolvată prin închiderea procesului din Task Manager și un `Rebuild`.
- **Ce am înțeles nou și unde l-am aplicat:** separarea responsabilităților. ViewModel-ul nu cunoaște controalele ferestrei, iar View-ul se leagă prin Binding la proprietăți și comenzi. Aceeași logică devine verificabilă separat, prin testele xUnit care înlocuiesc `DialogService` cu `FakeDialogService`. Am înțeles și de ce lista din `ListView` se actualizează la adăugare și ștergere prin `ObservableCollection`, dar nu la modificarea unei proprietăți din model (clasa `ProgramareSalon` nu implementează `INotifyPropertyChanged`), motiv pentru care după editare apelez `ProgramariView.Refresh()`.
- **Ce aș face diferit:** aș face commit-uri mici după fiecare funcționalitate mutată din code-behind și aș folosi de la început ramura corectă pentru documentația fiecărei etape. Aș implementa `INotifyPropertyChanged` în model, ca lista să se actualizeze fără `Refresh()`.

### Reflecția etapei S7 (Validare și persistență în baza de date)
- **Ce am realizat:**
  - *Mediu:* validare prin `INotifyDataErrorInfo` pe câmpurile formularului (inclusiv mai multe erori per câmp și evaluare la fiecare modificare), stil propriu cu `Validation.ErrorTemplate` în `MainWindow.xaml`, adăugarea câmpului `Telefon` și izolarea completă a accesului la date în `IProgramareService` / `ProgramareService` (fără acces direct la `DbContext` din `MainViewModel`).
  - *Avansat:* trecerea la migrări EF Core (`MigrateAsync`, pachete `.Tools` și `.Design` versiunea `9.0.0`) cu migrări de schemă (`InitialCreate`, `AdaugaTelefonSpecialist`, `ActualizareSchemaSalon`) și operații asincrone (`ToListAsync`, `SaveChangesAsync`, `MigrateAsync`) pe tot lanțul.
- **Ce a fost mai dificil și cum am rezolvat:** instalarea accidentală a pachetelor/tool-ului EF Core `11.0.0` pe un proiect `net9.0-windows` și apariția `PendingModelChangesWarning` la pornire; am instalat versiunile `9.0.0`, am șters baza veche creată anterior și am aplicat migrările actualizate.
- **Ce am înțeles nou și unde l-am aplicat:** diferența dintre `EnsureCreated` și migrările EF Core la evoluția schemei, precum și rularea asincronă (`async`/`await`) a operațiilor I/O cu SQLite pentru a păstra interfața receptivă și a prinde excepțiile prietenos.
- **Ce aș face diferit:** aș verifica versiunea `.NET` a proiectului înainte de a instala pachetele EF Core și tool-ul `dotnet-ef` și aș realiza capturile și commit-urile pe etape mai mici.

### Reflecția etapei S8 (Documente, tipărire și finalizare)

- **Ce am realizat:**
  - **Minim:** am creat fereastra „Ghid de utilizare”, care afișează un document `FlowDocument` prin `FlowDocumentReader`, cu titluri, paragrafe, liste și tabel.
  - Am integrat generarea raportului programărilor neconfirmate și tipărirea prin `PrintDialog`.
  - **Mediu:** raportul este generat dinamic prin recitirea datelor din SQLite; tabelul este construit din cod și include antetul, data și ora generării, numărul de înregistrări și detaliile programărilor.
  - Am actualizat README.md și jurnalul de lucru pentru versiunea finală a proiectului.

- **Ce a fost mai dificil și cum am rezolvat:** separarea citirii datelor, construirii documentului și tipăririi. Am păstrat accesul la SQLite prin serviciul existent și am centralizat generarea documentului în `RaportService`.

- **Ce am înțeles nou și unde am aplicat:** am înțeles cum se construiește programatic un `FlowDocument` cu `Table`, `TableRowGroup`, `TableRow` și `TableCell`, apoi cum se transmite către imprimantă prin `IDocumentPaginatorSource`.

- **Ce aș face diferit:** aș planifica mai devreme documentarea etapelor și realizarea capturilor de ecran, pentru a avea toate dovezile organizate înainte de finalizarea proiectului.

## Capturi de ecran
### Demonstrare Tunneling → Bubbling (S3)
![Demonstrare Tunneling și Bubbling în Output](SalonFrumusete/Capturi/etapa1-tunneling-bubbling.png)

### Demonstrare S5 — Stiluri, Data Binding și Teme
![Demonstrare S5 Stiluri și Teme](SalonFrumusete/Capturi/etapa2-s5-stiluri-teme.png)

### Demonstrare S6 — MVVM, DataTemplate și grupare
![Demonstrare S6 MVVM](SalonFrumusete/Capturi/etapa2-s6-mvvm-grupare.png)

### Demonstrare S6 — Teste xUnit (nivel avansat)
![Teste xUnit S6](SalonFrumusete/Capturi/etapa2-s6-teste-xunit.png)

### Demonstrare S7 — Migrări EF Core, validare, persistență SQLite și teste xUnit
![Migrări EF Core S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-01-migrari-ef.png)
![Validare ErrorTemplate S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-02-validare-eroare.png)	
![Persistență SQLite S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-03-persistenta-sqlite.png)
![Teste xUnit S7](LucrulIndividual-Template/SalonFrumusete/Capturi/s7-04-teste-xunit.png)

### Demonstrare S8 — Ghid de utilizare
![Ghid de utilizare](SalonFrumusete/Capturi/s8-01-ghid-utilizare.png)

### Demonstrare S8 — Raport programări neconfirmate
![Raport programări neconfirmate](SalonFrumusete/Capturi/s8-02-raport-programari-neconfirmate.png)

### Demonstrare S8 — Tipărire prin PrintDialog
![PrintDialog](SalonFrumusete/Capturi/s8-03-printdialog.png)


## Declarație privind utilizarea IA
| Data | Instrument | Pentru ce | Ce am modificat eu |
|------|------------|-----------|--------------------|
| 08.11 | Asistent IA | Clarificări pentru `DependencyProperty`, `AttachedProperties`, comenzi și rutarea evenimentelor | Am integrat și adaptat codul în proiectul WPF .NET 9 și am testat comportamentul la tastatură și mouse |
| 29.11 | Asistent IA | Verificarea cerințelor Etapei I, depanare (`Delete`, sortare, comenzi, `WindowSettings`), structură XAML pentru `DespreWindow` (`TransformGroup`, `DoubleAnimationUsingKeyFrames`, `Viewport3D`) și redactare documentație | Am integrat și adaptat codul în proiectul WPF .NET 9, am verificat compilarea și am ajustat textele/capturile conform aplicației mele |
| 29.11 | Asistent IA | Structură XAML și C# pentru S5 (`Culori.xaml`, `TemaIntunecata.xaml`, `Stiluri.xaml`, `IValueConverter`, `MultiDataTrigger`, `ControlTemplate`, persistență temă/limbă) și redactare jurnal/README | Am integrat și testat codul în proiectul WPF .NET 9, am verificat comutarea temelor/limbilor și am completat captura și evidențele proprii |
| 05.12 | Asistent IA | Explicarea modelului MVVM, structura `MainViewModel`, `DataTemplate` și `ICollectionView` (filtrare, sortare, grupare), serviciul de dialog, proiectul de teste xUnit, depanarea Git (aducerea ramurii S5 în S6) și redactare jurnal/README | Am integrat codul în proiectul WPF .NET 9, l-am testat la rulare, am ajustat aranjamentul zonei de căutare/filtrare/sortare/grupare, am rulat cele 14 teste xUnit (toate trecute) și am făcut capturile |
| 06.12 | Asistent IA | Implementarea validării `INotifyDataErrorInfo` și `Validation.ErrorTemplate`, câmpul `Telefon`, migrări EF Core `.NET 9`, operații asincrone și redactare jurnal/README S7 | Am integrat și testat modificările în proiectul WPF .NET 9, am rulat migrările și testele xUnit, am făcut capturile `s7-01`–`s7-04` și am verificat funcționarea în aplicație |
| 08.12 | Asistent IA | Verificarea integrării ghidului de utilizare, implementarea raportului cu programările neconfirmate, depanarea tipăririi prin PrintDialog și redactarea documentației finale | Am integrat și adaptat codul în proiectul WPF .NET 9, am verificat funcționalitatea în aplicație și am pregătit capturile și documentația finală |

## Fișa de autoevaluare
| Etapa | Tag creat la | Nr. commit-uri / zile | Nivel atins | Autoevaluare (1–5) | Ce trebuie să mai exersez |
|-------|--------------|----------------------|-------------|---------------------|---------------------------|
| S0 | v0.1-start (06.11.2026) | 2 / 1 | Med | 4 | Organizarea inițială a depozitului și verificarea regulilor de ignorare |
| S1 | v0.2-layout (06.11.2026) | 4 / 1 | Av | 4 | Dimensionarea adaptivă și salvarea/restaurarea curată a ferestrei |
| S2 | v0.3-controale (07.11.2026) | 4 / 1 | Av | 4 | Sincronizarea completă a dicționarelor de limbă pe toate elementele |
| S3 | v0.4-comenzi (08.11.2026) | 4 / 1 | Av | 4 | Stăpânirea comenzilor, `CanExecute` și rutării evenimentelor la susținere |
| S4 | v0.5-etapa1 (29.11.2026) | 4 / 1 | Av | 4 | Explicarea clară a codului și modificarea rapidă la susținere |
| S5 | v0.6-stiluri (29.11.2026) | 4 / 1 | Av | 4 | Verificarea completă a cheilor de traducere și a contrastului în temele comutate |
| S6 | v0.7-mvvm (05.12.2026) | 6 / 1 | Av | 4 | Explicarea legării prin `ICollectionView` și a testelor cu dialog fals; trecerea la `CommunityToolkit.Mvvm` |
| S7 | v0.8-date (06.12.2026) | 1 / 1 | Av | 4 | Alinierea rapidă a versiunilor EF Core la framework și scrierea mai multor teste asincrone/de validare |
| S8 | v1.0-final (08.12.2026) | — / 1 | Min | 4 | Exersarea construirii documentelor FlowDocument și a tipăririi rapoartelor în WPF |

### Reflecția etapei S8 (Documente și tipărire)

- **Ce am realizat:** ghidul de utilizare prin `FlowDocumentReader`, raportul programărilor neconfirmate și tipărirea prin `PrintDialog`. La nivelul mediu, raportul este construit dinamic din date recitite din SQLite, conține antet, data generării și un tabel creat în cod.
- **Ce a fost mai dificil și cum am rezolvat:** separarea citirii datelor, construirii documentului și tipăririi; am folosit serviciul existent pentru citirea din SQLite și am centralizat generarea documentului în `RaportService`.
- **Ce concept nou am înțeles:** un `FlowDocument` poate fi construit programatic, inclusiv cu `Table`, `TableRowGroup`, `TableRow` și `TableCell`, apoi transmis către imprimantă prin `IDocumentPaginatorSource`.
