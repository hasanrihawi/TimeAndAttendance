using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace Employees
{
    public class RelayCommand : ICommand
    {
        private Action<object> commandAction;
        private Func<bool> canExecuteFunc;
        private System.Threading.SynchronizationContext syncContext;

        public RelayCommand(Action<object> action, Func<bool> canExecute)
        {
            commandAction = action;
            canExecuteFunc = canExecute;
            syncContext = System.Threading.SynchronizationContext.Current;
        }

        public RelayCommand(Action<object> action)
            : this(action, null)
        {

        }

        public bool CanExecute(object parameter)
        {
            if (canExecuteFunc != null)
                return canExecuteFunc();
            else
                return true;
        }

        public void NotifyCanExecuteChanged()
        {
            if (canExecuteFunc != null && CanExecuteChanged != null)
            {
                syncContext.Post(new System.Threading.SendOrPostCallback((o) => {
                    CanExecuteChanged(o, EventArgs.Empty);
                }), this);
            }
        }

        public event EventHandler CanExecuteChanged;

        public void Execute(object parameter)
        {
            commandAction(parameter);
        }
    }
}
