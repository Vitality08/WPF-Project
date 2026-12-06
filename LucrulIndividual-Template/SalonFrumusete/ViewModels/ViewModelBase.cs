using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SalonFrumusete.ViewModels
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T camp, T valoare,
            [CallerMemberName] string? numeProprietate = null)
        {
            if (EqualityComparer<T>.Default.Equals(camp, valoare))
                return false;

            camp = valoare;
            OnPropertyChanged(numeProprietate);
            return true;
        }

        // Permite anunțarea manuală a unei proprietăți calculate (de exemplu mesajele de eroare)
        protected void OnPropertyChanged([CallerMemberName] string? numeProprietate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(numeProprietate));
        }
    }
}
