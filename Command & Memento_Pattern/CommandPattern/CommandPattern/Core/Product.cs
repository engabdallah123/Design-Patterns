using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandPattern.Core
{
   public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int UnitsInStock { get; set; }
        public Product(int id, string name , double price , int instock)  // domain driven 
        {
            Id = id;
            Name = name;
            Price = price;
            UnitsInStock = instock;

        }

        public void AddStock(int quantity)
        {
            UnitsInStock += quantity;
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Removed {quantity} units from stock for product {Name}. New stock level: {UnitsInStock} units.");
            Console.ForegroundColor = ConsoleColor.White;

        }
    }
}
