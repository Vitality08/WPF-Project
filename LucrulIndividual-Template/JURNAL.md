# Jurnal de lucru — Tataru Vitalie, varianta nr. 28

## Sesiuni de lucru
| Data | Ore | Etapa | Ce am realizat | Dificultăți și rezolvare | Surse/IA |
|------|-----|-------|----------------|--------------------------|----------|
| 06.11 | 1,5 | S0    | Creare repo și proiect WPF | Structurare corectă în repo | Documentație |
| 06.11 | 2,5 | S1    | Implementare layout complet, meniu, GridSplitter, fereastra Despre modală și salvarea poziției ferestrei în JSON (Nivel Avansat) | Gestionarea setărilor avansate pentru dimensiunea ferestrei; rezolvat prin utilizarea unei clase de configurare serializată în JSON | Documentație / Asistent IA |
| 15.10 | 2,0 | S2    | Implementare model de date `ProgramareSalon`, legarea datelor (Data Binding), colecție `ObservableCollection`, filtrare dinamică cu `CollectionView` și validare câmpuri | Sincronizarea filtrelor din ComboBox cu căutarea în timp real din TextBox; rezolvat prin utilizarea `CollectionViewSource` și metoda de filtrare personalizată | Documentație / Asistent IA |
| 08.11 | 3,0 | S3    | Creare comenzi personalizate `RoutedUICommand`, `CommandBinding` și `InputBinding` (shortcut-uri `Ctrl+N`, `Ctrl+S`), proprietăți de dependență cu `PropertyChangedCallback` și `ValidateValueCallback`, proprietate atașată custom `HighlightBackground` și demonstrare Tunneling/Bubbling | Gestionarea fazelor de propagare a tastelor (Tunneling vs Bubbling) în evenimentul `PreviewKeyDown` și `KeyDown`; rezolvat prin logare în `Debug.WriteLine` și gestionarea proprietății `e.Handled` | Documentație / Asistent IA |

## Reflecția etapei S1
- **Realizat:** Am creat interfața principală cu structură pe rânduri și coloane în Grid, am adăugat meniul, bara de stare, GridSplitter-ul între formular și listă, fereastra secundară „Despre” deschisă cu ShowDialog, confirmarea la închidere și persistarea poziției și dimensiunii ferestrei la repornire.
- **Cea mai grea problemă:** Configurarea corectă a salvării coordonatelor ferestrei la închidere și restaurarea lor la lansare fără erori de compilare.
- **Ce am înțeles nou:** Modul în care se gestionează evenimentele de închidere ale ferestrei (`Closing`) și cum se utilizează serializarea JSON pentru stocarea stării aplicației.
- **Ce aș face diferit:** Aș structura fișierele de configurare și clasele ajutătoare încă de la începutul etapei.

## Reflecția etapei S2
- **Realizat:** Am definit modelul de date `ProgramareSalon` și structurile asociate, am configurat mecanismul de Data Binding între controalele din formular și obiecte, am implementat o listă bazată pe `ObservableCollection` și am adăugat filtrare dinamică în timp real folosind `CollectionView`.
- **Cea mai grea problemă:** Configurările legate de `CollectionView` și menținerea sincronizată a filtrelor multiple (căutare text și selecție din ComboBox).
- **Ce am înțeles nou:** Modul în care WPF gestionează vizualizarea, filtrarea și sortarea colecțiilor prin intermediul claselor de tip view.
- **Ce aș face diferit:** Aș implementa interfața `INotifyPropertyChanged` direct în modele într-un mod și mai structurat pentru a evita orice blocaj la actualizarea datelor.

## Reflecția etapei S3
- **Realizat:** Am integrat arhitectura avansată de comenzi în WPF folosind `RoutedUICommand`, `CommandBinding` și `InputBinding`, am creat un control personalizat cu proprietăți de dependență, callback-uri și validare (`ValidateValueCallback`), am adăugat o proprietate atașată proprie pentru efecte vizuale și am demonstrat fazele de Tunneling și Bubbling pentru evenimente.
- **Cea mai grea problemă:** Înțelegerea și configurarea corectă a ordinii de propagare a evenimentelor de tastatură și maparea comenzilor personalizate în XAML și code-behind.
- **Ce am înțeles nou:** Puterea sistemului de comenzi nativ din WPF și utilitatea proprietăților atașate/de dependență în crearea de controale reutilizabile și robuste.
- **Ce aș face diferit:** Aș proiecta controlul personalizat de la început cu toate regulile de validare integrate din faza de design.

## Declarație privind utilizarea IA
| Data | Instrument | Pentru ce | Ce am modificat eu |
|------|------------|-----------|--------------------|
| 06.11 | Asistent IA | Generare schelet XAML pentru layout, structurare fereastră Despre și cod pentru salvarea poziției ferestrei în JSON | Am adaptat controalele la cerințele proiectului, am integrat codul în fișiere și am testat funcționalitatea |
| 15.10 | Asistent IA | Structurarea claselor de date pentru S2 și configurarea logicii de filtrare în `CollectionView` | Am adaptat proprietățile la modelul entităților din salonul de frumusețe și am testat interfața |
| 08.11 | Asistent IA | Generarea structurii pentru proprietăți de dependență, `ValidateValueCallback` și definirea comenzilor `RoutedUICommand` | Am integrat codul în clasele proiectului, am adaptat logica de validare pentru intervalul 0-100 și am verificat fluxul în fereastra de Output |


## Fișa de autoevaluare
| Etapa | Tag creat la | Nr. commit-uri / zile | Nivel atins | Autoevaluare (1–5) | De exersat |
|-------|--------------|-----------------------|-------------|--------------------|------------|
| S0 | v0.1-setup | 1 / 1 zi | Minim | 5 | - |
| S1 | v0.2-layout | 4 / 2 zile | Avansat | 5 | Persistență date |
| S2 | v0.3-binding | 3 / 2 zile | Avansat | 5 | CollectionView avansat |
| S3 | v0.4-comenzi | 3 / 2 zile | Avansat | 5 | Comenzi și Routed Events |
| S4 | | | | | |
| S5 | | | | | |
| S6 | | | | | |
| S7 | | | | | |
| S8 | | | | | |
