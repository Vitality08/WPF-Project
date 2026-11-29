# Jurnal de lucru — Tataru Vitalie, proiectul SalonFrumusete

## Sesiuni de lucru
| Data | Ore | Etapa | Ce am realizat | Dificultăți și rezolvare | Surse/IA |
|------|-----|-------|----------------|--------------------------|----------|
| 06.11 | 2,5 | S0–S1 | Depozit, proiect WPF .NET 9, structura layout-ului, meniu, bară de stare, `DespreWindow` | Alinierea containerelor la redimensionare și respectarea dimensiunilor minime | Visual Studio, docs MS |
| 07.11 | 2,5 | S2 | Clasele `ProgramareSalon` și `Specialist`, `ListView`, căutare, filtrare, sortare, dicționare `Ro`/`En` | Potrivirea numelui proprietății `Pret` la sortare și păstrarea dicționarelor la schimbarea limbii | Visual Studio, docs MS |
| 08.11 | 3,0 | S3 | `IndicatorStare` (`DependencyProperty` + callback + validare), `AttachedProperties`, comenzi și scurtături, `PreviewKeyDown`/`KeyDown` | Unificarea ștergerii prin `ApplicationCommands.Delete` și evitarea blocării tastelor în câmpurile de text | Visual Studio, asistent IA |
| 29.11 | 3,0 | S4 | Logo vectorial (`Path`/`Ellipse`), `TransformGroup`, `DoubleAnimationUsingKeyFrames`, `Viewport3D`, `WindowSettings`, capturi și documentație Etapa I | Configurarea centrului de rotație/scalare, sincronizarea specialistului/prețului și alinierea căilor capturilor | Visual Studio, asistent IA |
| 29.11 | 2,5 | S5 | `Culori.xaml`, `TemaIntunecata.xaml`, `Stiluri.xaml` (stiluri implicite `Button`/`TextBox`, `BasedOn`, `DataTrigger`, `MultiDataTrigger`, `ControlTemplate`), `IValueConverter`, comutare teme/limbi și persistența temei/limbii | Rezolvarea `IOException` la încărcarea `TemaIntunecata.xaml` prin crearea fișierului în `Resources/` și folosirea `DynamicResource` pe proprietățile dependente de temă | Visual Studio, docs MS, asistent IA |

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

## Capturi de ecran
### Demonstrare Tunneling → Bubbling (S3)
![Demonstrare Tunneling și Bubbling în Output](SalonFrumusete/Capturi/etapa1-tunneling-bubbling.png)

### Demonstrare S5 — Stiluri, Data Binding și Teme
![Demonstrare S5 Stiluri și Teme](SalonFrumusete/Capturi/etapa2-s5-stiluri-teme.png)

## Declarație privind utilizarea IA
| Data | Instrument | Pentru ce | Ce am modificat eu |
|------|------------|-----------|--------------------|
| 08.11 | Asistent IA | Clarificări pentru `DependencyProperty`, `AttachedProperties`, comenzi și rutarea evenimentelor | Am integrat și adaptat codul în proiectul WPF .NET 9 și am testat comportamentul la tastatură și mouse |
| 29.11 | Asistent IA | Verificarea cerințelor Etapei I, depanare (`Delete`, sortare, comenzi, `WindowSettings`), structură XAML pentru `DespreWindow` (`TransformGroup`, `DoubleAnimationUsingKeyFrames`, `Viewport3D`) și redactare documentație | Am integrat și adaptat codul în proiectul WPF .NET 9, am verificat compilarea și am ajustat textele/capturile conform aplicației mele |
| 29.11 | Asistent IA | Structură XAML și C# pentru S5 (`Culori.xaml`, `TemaIntunecata.xaml`, `Stiluri.xaml`, `IValueConverter`, `MultiDataTrigger`, `ControlTemplate`, persistență temă/limbă) și redactare jurnal/README | Am integrat și testat codul în proiectul WPF .NET 9, am verificat comutarea temelor/limbilor și am completat captura și evidențele proprii |

## Fișa de autoevaluare
| Etapa | Tag creat la | Nr. commit-uri / zile | Nivel atins | Autoevaluare (1–5) | Ce trebuie să mai exersez |
|-------|--------------|----------------------|-------------|---------------------|---------------------------|
| S0 | v0.1-start (06.11.2026) | 2 / 1 | Med | 4 | Organizarea inițială a depozitului și verificarea regulilor de ignorare |
| S1 | v0.2-layout (06.11.2026) | 4 / 1 | Av | 4 | Dimensionarea adaptivă și salvarea/restaurarea curată a ferestrei |
| S2 | v0.3-controale (07.11.2026) | 4 / 1 | Av | 4 | Sincronizarea completă a dicționarelor de limbă pe toate elementele |
| S3 | v0.4-comenzi (08.11.2026) | 4 / 1 | Av | 4 | Stăpânirea comenzilor, `CanExecute` și rutării evenimentelor la susținere |
| S4 | v0.5-etapa1 (29.11.2026) | 4 / 1 | Av | 4 | Explicarea clară a codului și modificarea rapidă la susținere |
| S5 | v0.6-stiluri (29.11.2026) | 4 / 1 | Av | 4 | Verificarea completă a cheilor de traducere și a contrastului în temele comutate |
| S6 | | | | | |
| S7 | | | | | |
| S8 | | | | | |