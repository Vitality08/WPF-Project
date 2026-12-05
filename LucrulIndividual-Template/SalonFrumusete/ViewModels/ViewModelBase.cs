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
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(numeProprietate));
            return true;
        }
    }
}