using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HESCOExporter.ViewModel
{
    public class CommandBase : ICommand
    {
        private readonly Action _execute;
        private readonly Predicate<object> _canExecute;
        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;

        }
        public CommandBase(Action execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new NullReferenceException(nameof(execute));
            _canExecute = canExecute ?? (_ => true);
        }
        public bool CanExecute(object parameter = null) => _canExecute(parameter);
        public void Execute(object parameter) => _execute();
    }
}
