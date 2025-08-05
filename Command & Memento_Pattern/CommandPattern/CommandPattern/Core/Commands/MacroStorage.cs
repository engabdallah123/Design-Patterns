using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Core.Commands
{
   public class MacroStorage
    {
        private MacroStorage()
        {
            
        }
        public static MacroStorage Instance { get; } = new();  // singleton class
      
        private  List<Macro> _macros = new List<Macro>();
        public void CreateMacro(IEnumerable<ICommand> commands) // create a macro with a list of commands
        {
            var id = _macros.Count + 1;
            var macro = new Macro(id, commands.ToList());
            _macros.Add(macro);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Macro #{id} created with {commands.Count()} commands.");
            Console.ForegroundColor = ConsoleColor.White;
        }

        public IEnumerable<Macro> GetMacros() => _macros.AsReadOnly();

        public Macro? GetMacroById(int id)
        {
            return _macros.FirstOrDefault(m => m.Id == id);
        }


    }
}
