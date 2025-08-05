using CommandAndMementoPattern.Core.Memento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Core
{
    public class Order  // originator
    {
        public int Id { get; } = Random.Shared.Next(1, 1000);
        public List<OrderLine> _line = new();
        public IReadOnlyList<OrderLine> Lines => _line.AsReadOnly(); // domain driven design principle, encapsulation

        public void AddProduct(Product product, int quantity)
        {
            _line.Add(new OrderLine
            {
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = product.Price
            });
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Added {quantity} units of {product.Name}, Order now contain {_line.Count} products");
            Console.ForegroundColor = ConsoleColor.White;
        }

        internal void RemoveProduct(int index)
        {
            _line.RemoveAt(index);
        }

        // deal with Memento
        public OrderMemento SaveStateToMemento()
        {
            return new OrderMemento(_line.ToArray());
        }
        public void RestoreStatFromMemento(OrderMemento memento)
        {
            _line = new List<OrderLine>(memento.GetLines()); 
        }

       
    }
}
