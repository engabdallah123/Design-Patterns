using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Core.Commands
{
   public class Macro
    {
        public int Id { get; set; }
        public IEnumerable<ICommand>? Commands { get; set; }
        public Macro(int id , IEnumerable<ICommand> commands)
        {
            Id = id;
            Commands = commands;
        }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
