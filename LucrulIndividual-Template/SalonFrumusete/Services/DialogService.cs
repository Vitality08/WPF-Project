using System.Windows;

namespace SalonFrumusete.Services
{
    public class DialogService : IDialogService
    {
        public void Informare(string mesaj, string titlu)
            => MessageBox.Show(mesaj, titlu, MessageBoxButton.OK, MessageBoxImage.Information);

        public void Atentie(string mesaj, string titlu)
            => MessageBox.Show(mesaj, titlu, MessageBoxButton.OK, MessageBoxImage.Warning);

        public bool Confirma(string mesaj, string titlu)
            => MessageBox.Show(mesaj, titlu, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}
