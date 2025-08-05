using CommandPattern.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandAndMementoPattern.Core.Memento
{
   public class OrderMemento
    {
        private readonly IEnumerable<OrderLine>? _lines; // the state of the order lines

        public OrderMemento(IEnumerable<OrderLine> lines)
        {
            _lines = lines;
        }

        public IEnumerable<OrderLine> GetLines() => _lines;


    }
}
