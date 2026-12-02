using System;
using project_war.UI.Interfaces;

namespace project_war.UI.Commands
{
    public class GenericActionCommand : ICommand
    {
        private readonly Action _action;

        public GenericActionCommand(Action action)
        {
            _action = action ?? throw new ArgumentNullException(nameof(action));
        }

        public void Execute()
        {
            _action.Invoke();
        }
    }
}
