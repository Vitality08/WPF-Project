using System.Windows.Input;

namespace SalonFrumusete.Commands
{
    public static class ComenziSalon
    {
        public static readonly RoutedUICommand AdaugaProgramareRapida = new RoutedUICommand(
            "Adaugă Programare Rapidă",
            "AdaugaProgramareRapida",
            typeof(ComenziSalon)
        );
    }
}