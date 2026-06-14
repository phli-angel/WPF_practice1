using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace practice1.Utilities
{
    class RelayCommand : ICommand
    {
        private readonly Action<object> _exe;
        private readonly Func<object, bool> _canExe;
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object> exe, Func<object, bool> canExe = null)
        {
            _exe = exe;
            _canExe = canExe;
        }

        public bool CanExecute(object parameter)
        {
            return _canExe == null || _canExe(parameter);
        }

        public void Execute(object parameter) => _exe(parameter);
    }
}
