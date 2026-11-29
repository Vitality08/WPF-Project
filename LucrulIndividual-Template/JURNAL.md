# Jurnal de lucru — Tataru Vitalie, proiectul SalonFrumusete

## Sesiuni de lucru
| Data | Ore | Etapa | Ce am realizat | Dificultăți și rezolvare | Surse/IA |
|------|-----|-------|----------------|--------------------------|----------|
| 06.11 | 2,5 | S0–S1 | Depozit, proiect WPF .NET 9, structura layout-ului, meniu, bară de stare, `DespreWindow` | Alinierea containerelor la redimensionare și respectarea dimensiunilor minime | Visual Studio, docs MS |
| 07.11 | 2,5 | S2 | Clasele `ProgramareSalon` și `Specialist`, `ListView`, căutare, filtrare, sortare, dicționare `Ro`/`En` | Potrivirea numelui proprietății `Pret` la sortare și păstrarea dicționarelor la schimbarea limbii | Visual Studio, docs MS |
| 08.11 | 3,0 | S3 | `IndicatorStare` (`DependencyProperty` + callback + validare), `AttachedProperties`, comenzi și scurtături, `PreviewKeyDown`/`KeyDown` | Unificarea ștergerii prin `ApplicationCommands.Delete` și evitarea blocării tastelor în câmpurile de text | Visual Studio, asistent IA |
| 29.11 | 3,0 | S4 | Logo vectorial (`Path`/`Ellipse`), `TransformGroup`, `DoubleAnimationUsingKeyFrames`, `Viewport3D`, `WindowSettings`, capturi și documentație Etapa I | Configurarea centrului de rotație/scalare, sincronizarea specialistului/prețului și alinierea căilor capturilor | Visual Studio, asistent IA |

## Reflecția etapei S4
- **Ce am realizat din nivelurile minim / mediu / avansat:**
  - *Minim:* logo vectorial desenat cu `Path` și `Ellipse` (fără imagini raster), transformări (`ScaleTransform`, `RotateTransform`) și animații la încărcare.
  - *Mediu:* `TransformGroup` și animație cu cadre cheie (`DoubleAnimationUsingKeyFrames` cu `EasingDoubleKeyFrame` și `SplineDoubleKeyFrame`) declanșată prin `EventTrigger` la `Loaded`.
  - *Avansat:* scenă `Viewport3D` animată în `DespreWindow` (`PerspectiveCamera`, `AmbientLight` + `DirectionalLight`, `MeshGeometry3D` și `DoubleAnimation` pe `AxisAngleRotation3D.Angle`).

### Demonstrare Tunneling → Bubbling (S3)
![Demonstrare Tunneling și Bubbling în Output](SalonFrumusete/Capturi/etapa1-tunneling-bubbling.png)

- **Care a fost cea mai dificilă problemă și cum am rezolvat-o:**
  - Coordonarea rutării tastaturii (`PreviewKeyDown` / `KeyDown`) cu `CommandBinding` pentru `Delete` și `Enter` fără a afecta câmpurile multi-linie sau textele editabile; am rezolvat unificând logica de ștergere într-o singură metodă (`StergeSelectat`) și verificând elementul focalizat înainte de a marca `e.Handled = true`.
- **Ce concept nou am înțeles și unde anume l-am aplicat în proiect:**
  - Am înțeles cum funcționează proprietățile de dependență și atașate (`DependencyProperty.Register` / `RegisterAttached` cu `PropertyChangedCallback` și `ValidateValueCallback`) în `IndicatorStare` și `AttachedProperties`, precum și transformările/animațiile XAML (`TransformGroup`, `DoubleAnimationUsingKeyFrames`, `Viewport3D`) în `MainWindow` și `DespreWindow`.
- **Ce aș face diferit dacă aș relua etapa:**
  - Aș verifica din timp denumirile exacte ale proprietăților folosite la sortare/binding și aș face commit-uri mai dese pe măsură ce testez fiecare funcționalitate nouă.

## Declarație privind utilizarea IA
| Data | Instrument | Pentru ce | Ce am modificat eu |
|------|------------|-----------|--------------------|
| 08.11 | Asistent IA | Clarificări pentru `DependencyProperty`, `AttachedProperties`, comenzi și rutarea evenimentelor | Am integrat și adaptat codul în proiectul WPF .NET 9 și am testat comportamentul la tastatură și mouse |
| 29.11 | Asistent IA | Verificarea cerințelor Etapei I, depanare (`Delete`, sortare, comenzi, `WindowSettings`), structură XAML pentru `DespreWindow` (`TransformGroup`, `DoubleAnimationUsingKeyFrames`, `Viewport3D`) și redactare documentație | Am integrat și adaptat codul în proiectul WPF .NET 9, am verificat compilarea și am ajustat textele/capturile conform aplicației mele |

## Fișa de autoevaluare
| Etapa | Tag creat la | Nr. commit-uri / zile | Nivel atins | Autoevaluare (1–5) | Ce trebuie să mai exersez |
|-------|--------------|----------------------|-------------|---------------------|---------------------------|
| S0 | v0.1-start (06.11.2026) | [ex: 2 / 1] | Med | 4 | Organizarea inițială a depozitului și verificarea regulilor de ignorare |
| S1 | v0.2-layout (06.11.2026) | [ex: 4 / 1] | Av | 4 | Dimensionarea adaptivă și salvarea/restaurarea curată a ferestrei |
| S2 | v0.3-controale (07.11.2026) | [ex: 4 / 1] | Av | 4 | Sincronizarea completă a dicționarelor de limbă pe toate elementele |
| S3 | v0.4-comenzi (08.11.2026) | [ex: 4 / 1] | Av | 4 | Stăpânirea comenzilor, `CanExecute` și rutării evenimentelor la susținere |
| S4 | v0.5-etapa1 (29.11.2026) | [ex: 4 / 1] | Av | 4 | Explicarea clară a codului și modificarea rapidă la susținere |
| S5 | | | | | |
| S6 | | | | | |
| S7 | | | | | |
| S8 | | | | | |