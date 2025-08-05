using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandAndMementoPattern.Core.Memento
{
   public class CareTaker
    {
        private readonly List<OrderMemento> _mementos = new List<OrderMemento>(); 
        public int AddMemento(OrderMemento memento) 
        {
            _mementos.Add(memento);
            return _mementos.Count - 1; // return the index o
        }
        public OrderMemento? GetMemento(int index) // get a memento by index
        {
            return _mementos[index];
        }
       
    }
}
