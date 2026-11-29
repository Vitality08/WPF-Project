using System.Windows.Input;

namespace SalonFrumusete.Commands
{
    public static class ComenziSalon
    {
        public static readonly RoutedUICommand AdaugaProgramareRapida = new(
            "Adaugă Programare Rapidă",
            nameof(AdaugaProgramareRapida),
            typeof(ComenziSalon),
            new InputGestureCollection
            {
                new KeyGesture(Key.R, ModifierKeys.Control)
            });
    }
}   