using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Core.Commands
{
   public class CommandInvoker   // This class is responsible for add command in list and ecxute them
    {
        private readonly List<ICommand> _commands = new List<ICommand>(); // List to hold commands

        private Stack<ICommand> _undoStack = new Stack<ICommand>(); 
        private Stack<ICommand> _redoStack = new Stack<ICommand>();
        public void AddCommand(ICommand command)
        {
            _commands.Add(command);
        }
        public void ExecuteCommands()
        {
            foreach (var command in _commands)
            {
                ExcuteCommand(command);
            }
            ClearCommands(); 
        }

        public void ExcuteCommand(ICommand command)
        {
            command.Execute();
            _undoStack.Push(command); // add command to undo stack
        }

        public void ClearCommands() { _commands.Clear(); }

        public IEnumerable<ICommand> GetCommands() => _commands.AsReadOnly(); // return read only list of commands

        public void Undo()
        {
            var command =  _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command); // add command to redo stack
        }
        public void Redo()
        {
            if (_redoStack.Count == 0) return; // if redo stack is empty, do nothing
            var command = _redoStack.Pop();
            ExcuteCommand(command); // execute command again
        }

    }
}
