#Tataru Vitalie — Lucrul individual TAP

**Disciplina:** Tehnologii avansate de programare · **Grupa:** PAP.2341 · **Anul de studii:** 2026–2027
**Nr. în catalog (varianta):** 28 · **Tema:** „Salon de frumusețe”

> Înlocuiți titlul cu numele vostru și completați secțiunile de mai jos (vezi Anexa A din fișa de lucru).
> Depozitul se numește `LucrulIndividual-Tataru-Vitalie` și se află în organizația PAPP2341.

## Descriere
Descriere în 3–5 propoziții: pentru cine este aplicația și ce problemă rezolvă.
Aplicația „Salon de frumusețe” este o soluție software destinată recepționerilor și administratorilor din cadrul saloanelor de înfrumusețare.
Aceasta rezolvă problema programării clienților, evitând suprapunerile de timp și oferind o interfață intuitivă pentru filtrarea, sortarea și gestionarea serviciilor (tuns, manichiură, tratamente faciale, machiaj). 
De asemenea, include controale personalizate, validări de date și un sistem flexibil de comenzi și scurtături de tastatură.

## Funcționalități
- [x] Layout principal structurat pe grile, meniu complet și bară de stare.
- [x] Persistența poziției și dimensiunii ferestrei în format JSON.
- [x] Legarea datelor (Data Binding) și colecții observabile (`ObservableCollection`).
- [x] Filtrare dinamică în timp real cu `CollectionView` și căutare după text.
- [x] Comenzi personalizate (`RoutedUICommand`), `CommandBinding` și scurtături (`Ctrl+N`, `Ctrl+S`, `Ctrl+R`).
- [x] Control personalizat (`IndicatorStare`) cu proprietăți de dependență, callback-uri (`PropertyChangedCallback`, `ValidateValueCallback`) și proprietăți atașate custom.
- [x] Gestionarea avansată a evenimentelor de tastatură (demonstrare Tunneling și Bubbling).
- [ ] 
## Capturi de ecran
<!-- ![Fereastra principală](docs/capturi/principala.png) -->

## Tehnologii
.NET 9, WPF, C# 13, MVVM, SQLite, Entity Framework Core 9

## Rulare
1. Clonați depozitul și deschideți fișierul .sln din folderul aplicației în Visual Studio 2022.
2. Apăsați F5. Baza de date se creează automat la prima pornire.

## Etape
| Etapa | Tag | Data |
|-------|-----|------|
| S0 Pregătirea | v0.1-start | 06.11.2026 |
| S1 Layout | v0.2-layout | 06.11.2026 |
| S2 Controale | v0.3-controale | 07.11.2026 |
| S3 Comenzi | v0.4-comenzi | 08.11.2026 |
| S4 Grafică — Etapa I | v0.5-etapa1 | |
| S5 Stiluri | v0.6-stiluri | |
| S6 MVVM | v0.7-mvvm | |
| S7 Date | v0.8-date | |
| S8 Final — Etapa II | v1.0-final | |
