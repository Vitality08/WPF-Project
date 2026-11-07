# Jurnal de lucru — Tataru Vitalie, varianta nr. 28

## Sesiuni de lucru
| Data | Ore | Etapa | Ce am realizat | Dificultăți și rezolvare | Surse/IA |
|------|-----|-------|----------------|--------------------------|----------|
| 06.11 | 1,5 | S0    | Creare repo și proiect WPF | Structurare corectă în repo | Documentație |
| 06.11 | 2,5 | S1    | Implementare layout complet, meniu, GridSplitter, fereastra Despre modală și salvarea poziției ferestrei în JSON (Nivel Avansat) | Gestionarea setărilor avansate pentru dimensiunea ferestrei; rezolvat prin utilizarea unei clase de configurare serializată în JSON | Documentație / Asistent IA |
|07.11 | 3,0 | S2    | Implementare Nivel Minim (colecție cu 10 înregistrări, formular cu TextBox, ComboBox, DatePicker, Slider, CheckBox, căutare și filtrare), Nivel Mediu (ToolTip cu șablon detaliat, Expander, editare și ștergere cu confirmare Yes/No) și Nivel Avansat (sortare pe coloane la clic pe antet și localizare dinamică Ro/En cu dicționare de resurse) | Pierderea Contextului pe ToolTip și comutarea dinamică a dicționarului de resurse XAML; rezolvat prin setarea explicită a datelor pe ToolTip și utilizarea DynamicResource cu MergedDictionaries | Documentație / Asistent IA |

## Reflecția etapei S1
- **Realizat:** Am creat interfața principală cu structură pe rânduri și coloane în Grid, am adăugat meniul, bara de stare, GridSplitter-ul între formular și listă, fereastra secundară „Despre” deschisă cu ShowDialog, confirmarea la închidere și persistarea poziției și dimensiunii ferestrei la repornire.
- **Cea mai grea problemă:** Configurarea corectă a salvării coordonatelor ferestrei la închidere și restaurarea lor la lansare fără erori de compilare.
- **Ce am înțeles nou:** Modul în care se gestionează evenimentele de închidere ale ferestrei (`Closing`) și cum se utilizează serializarea JSON pentru stocarea stării aplicației.
- **Ce aș face diferit:** Aș structura fișierele de configurare și clasele ajutătoare încă de la începutul etapei.

## Reflecția etapei S2
- **Realizat:** Am implementat toate cerințele pentru Nivelul Minim (date de test, căutare și filtrare), Nivelul Mediu (Expander, ediatare elemente, ștergere securizată cu confirmare și ToolTip personalizat) și Nivelul Avansat (sortarea dinamică a elementelor din ListView la clic pe antetul coloanelor și sistemul de localizare a interfeței în limba română și engleză folosind dicționare de resurse externe).
- **Cea mai grea problemă:** Legarea corectă a `DataContext`-ului pentru fereastra de tip `ToolTip` din `ListView` astfel încât să afișeze corect proprietățile fiecărui rând la trecerea cu mouse-ul.
- **Ce am înțeles nou:** Modul în care se configurează sortarea automată a elementelor dintr-un `ICollectionView` prin intermediul antetului de coloană și cum se realizează internaționalizarea unei aplicații WPF folosind resurse comutabile din zbor.
- **Ce aș face diferit:** Aș structura fișierele de resurse pentru limbi încă din faza de proiectare inițială pentru a evita modificările ulterioare în XAML.

## Declarație privind utilizarea IA
| Data | Instrument | Pentru ce | Ce am modificat eu |
|------|------------|-----------|--------------------|
| 06.11 | Asistent IA | Generare schelet XAML pentru layout, structurare fereastră Despre și cod pentru salvarea poziției ferestrei în JSON | Am adaptat controalele la cerințele proiectului, am integrat codul în fișiere și am testat funcționalitatea |
| 07.11 | Asistent IA | Asistență la structurarea codului de sortare pe coloane, configurarea template-ului pentru ToolTip și integrarea dicționarelor de localizare Ro/En | Am verificat logica de editare și ștergere, am testat toate funcționalitățile în aplicație și am efectuat commit-urile |


## Fișa de autoevaluare
| Etapa | Tag creat la | Nr. commit-uri / zile | Nivel atins | Autoevaluare (1–5) | De exersat |
|-------|--------------|-----------------------|-------------|--------------------|------------|
| S0 | v0.1-setup | 1 / 1 zi | Minim | 5 | - |
| S1 | v0.2-layout | 4 / 2 zile | Avansat | 5 | Persistență date |
| S2 | v0.3-avansat | 4 / 1 zi | Avansat | 5 | Localizare avansată |
| S3 | | | | | |
| S4 | | | | | |
| S5 | | | | | |
| S6 | | | | | |
| S7 | | | | | |
| S8 | | | | | |
