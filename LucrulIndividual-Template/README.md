# Tataru Vitalie — Lucrul individual TAP

**Disciplina:** Tehnologii avansate de programare · **Grupa:** PAP.2341 · **Anul de studii:** 2026–2027  
**Nr. în catalog (varianta):** 28 · **Tema:** „Salon de frumusețe”  
**Depozit:** `PAPP2341/LucrulIndividual-Tataru-Vitalie`

## Descriere
Aplicația „Salon de frumusețe” este o soluție desktop WPF destinată recepționerilor și administratorilor din cadrul saloanelor de înfrumusețare.
Aceasta sprijină evidența și planificarea programărilor clienților pentru servicii precum tuns/coafat, manichiură/pedichiură, tratamente faciale și machiaj profesional, 
alocând specialiștii corespunzători și calculând durata și prețul. Utilizatorii pot căuta, filtra, sorta, adăuga, edita și șterge programări (cu confirmare) 
folosind atât mouse-ul, cât și comenzi și scurtături de tastatură. Interfața include un control propriu cu proprietăți de dependență, grafică vectorială, animații, 
o scenă 3D în fereastra „Despre”, teme comutabile și persistente, stiluri/șabloane personalizate și comutare de limbă (Română / Engleză).

## Funcționalități
- [x] Layout adaptiv cu `Grid`, `DockPanel`, `StackPanel`, `GridSplitter`, `MinWidth`/`MinHeight`, meniu, bară de stare cu data curentă și confirmare la închidere.
- [x] Persistența poziției și dimensiunii ferestrei în `window_settings.json`.
- [x] Clasele-model `ProgramareSalon` și `Specialist` (relație 1:N) și colecție de test inițializată la pornire.
- [x] Vizualizare în `ListView` (`GridView`), căutare după text (`TextChanged`), filtrare după serviciu (`ComboBox`) și sortare la clic pe antetul coloanei.
- [x] Adăugarea, editarea (inclusiv la dublu clic) și ștergerea programărilor cu dialog de confirmare.
- [x] Controlul propriu `IndicatorStare` cu `DependencyProperty` (`Nivel`), `PropertyChangedCallback` și `ValidateValueCallback`, plus proprietatea atașată `AttachedProperties.HighlightBackground` la focus.
- [x] Evenimente de tastatură (`Enter`, `Esc`, `Delete`, `PreviewKeyDown` / `KeyDown`), `PreviewTextInput` pe câmpul numeric de preț, comenzi (`New`, `Save`, `Delete` cu `CanExecute`) și comanda proprie `AdaugaProgramareRapida` (`Ctrl+R`).
- [x] Comutare de limbă (`Ro.xaml` / `En.xaml`), logo vectorial (`Path` / `Ellipse`), `TransformGroup`, `DoubleAnimationUsingKeyFrames` (`EventTrigger` la `Loaded`) și scenă `Viewport3D` animată în `DespreWindow`.
- [x] Resurse partajate (`Culori.xaml`, `TemaIntunecata.xaml`, `Stiluri.xaml`), stiluri implicite (`Button`, `TextBox`), stil cu cheie și `BasedOn`, `Trigger`, `DataTrigger` și `MultiDataTrigger`, `IValueConverter` (`ConfirmareTextConverter`), `StringFormat`, `ControlTemplate` propriu pentru butoane și persistența temei/limbii (S5).
- [ ] Refactorizare MVVM și persistență în SQLite prin EF Core 9 (Etapa II: S6–S8).

## Capturi de ecran
![Pagina principală RO](SalonFrumusete/Capturi/etapa1-paginaprincipalaro.png)
![Pagina principală EN](SalonFrumusete/Capturi/etapa1-paginaprincipalaeng.png)
![Meniu și comenzi](SalonFrumusete/Capturi/etapa1-meniudenavigare.png)
![Fereastra Despre și scena 3D](SalonFrumusete/Capturi/etapa1-fereastradespre.png)
![Filtrarea listei](SalonFrumusete/Capturi/etapa1-filtrarea.png)
![Stiluri, Data Binding și teme S5](SalonFrumusete/Capturi/etapa2-s5-stiluri-teme.png)

## Tehnologii
.NET 9, WPF, C# 13, XAML, Git / GitHub (urmează MVVM, SQLite, Entity Framework Core 9 în Etapa II)

## Rulare
1. Clonați depozitul `PAPP2341/LucrulIndividual-Tataru-Vitalie` și deschideți fișierul `.sln` din folderul aplicației în Visual Studio 2022.
2. Verificați că este selectat framework-ul **.NET 9** și apăsați **F5** pentru compilare și rulare (datele de test se încarcă în memorie la pornire, iar preferințele de temă și limbă se păstrează local; persistența în baza de date SQLite se adaugă în etapele următoare din Etapa II).

## Etape
| Etapa | Tag | Data |
|-------|-----|------|
| S0 Pregătirea | v0.1-start | 06.11.2026 |
| S1 Layout | v0.2-layout | 06.11.2026 |
| S2 Controale | v0.3-controale | 07.11.2026 |
| S3 Comenzi | v0.4-comenzi | 08.11.2026 |
| S4 Grafică — Etapa I | v0.5-etapa1 | 29.11.2026 |
| S5 Stiluri | v0.6-stiluri | 29.11.2026 |
| S6 MVVM | v0.7-mvvm | |
| S7 Date | v0.8-date | |
| S8 Final — Etapa II | v1.0-final | |