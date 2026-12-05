using System;
using System.Windows.Input;

namespace SalonFrumusete.Commands
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _executa;
        private readonly Predicate<object?>? _poateExecuta;

        public RelayCommand(Action<object?> executa, Predicate<object?>? poateExecuta = null)
        {
            _executa = executa ?? throw new ArgumentNullException(nameof(executa));
            _poateExecuta = poateExecuta;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _poateExecuta?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _executa(parameter);
    }
}