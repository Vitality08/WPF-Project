# Jurnal de lucru — Tataru Vitalie, varianta nr. 28

## Sesiuni de lucru
| Data | Ore | Etapa | Ce am realizat | Dificultăți și rezolvare | Surse/IA |
|------|-----|-------|----------------|--------------------------|----------|
| 06.11 | 1,5 | S0    | Creare repo și proiect WPF | Structurare corectă în repo | Documentație |
| 06.11 | 2,5 | S1    | Implementare layout complet, meniu, GridSplitter, fereastra Despre modală și salvarea poziției ferestrei în JSON (Nivel Avansat) | Gestionarea setărilor avansate pentru dimensiunea ferestrei; rezolvat prin utilizarea unei clase de configurare serializată în JSON | Documentație / Asistent IA |

## Reflecția etapei S1
- **Realizat:** Am creat interfața principală cu structură pe rânduri și coloane în Grid, am adăugat meniul, bara de stare, GridSplitter-ul între formular și listă, fereastra secundară „Despre” deschisă cu ShowDialog, confirmarea la închidere și persistarea poziției și dimensiunii ferestrei la repornire.
- **Cea mai grea problemă:** Configurarea corectă a salvării coordonatelor ferestrei la închidere și restaurarea lor la lansare fără erori de compilare.
- **Ce am înțeles nou:** Modul în care se gestionează evenimentele de închidere ale ferestrei (`Closing`) și cum se utilizează serializarea JSON pentru stocarea stării aplicației.
- **Ce aș face diferit:** Aș structura fișierele de configurare și clasele ajutătoare încă de la începutul etapei.

## Declarație privind utilizarea IA
| Data | Instrument | Pentru ce | Ce am modificat eu |
|------|------------|-----------|--------------------|
| 06.11 | Asistent IA | Generare schelet XAML pentru layout, structurare fereastră Despre și cod pentru salvarea poziției ferestrei în JSON | Am adaptat controalele la cerințele proiectului, am integrat codul în fișiere și am testat funcționalitatea |

## Fișa de autoevaluare
| Etapa | Tag creat la | Nr. commit-uri / zile | Nivel atins | Autoevaluare (1–5) | De exersat |
|-------|--------------|-----------------------|-------------|--------------------|------------|
| S0 | v0.1-setup | 1 / 1 zi | Minim | 5 | - |
| S1 | v0.2-layout | 4 / 2 zile | Avansat | 5 | Persistență date |
| S2 | | | | | |
| S3 | | | | | |
| S4 | | | | | |
| S5 | | | | | |
| S6 | | | | | |
| S7 | | | | | |
| S8 | | | | | |
