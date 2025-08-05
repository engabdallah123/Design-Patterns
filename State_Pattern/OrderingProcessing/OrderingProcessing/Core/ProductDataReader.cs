using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderingProcessing.Core
{
   public class ProductDataReader
    {
        public IEnumerable<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product { Id = 1, Name = "Labtop", Price = 10000.0 },
                new Product { Id = 2, Name = "LCD", Price = 2000.0 },
                new Product { Id = 3, Name = "Keyboard", Price = 500.0 },
                new Product { Id = 4, Name = "Mouse", Price = 100.0 },
                new Product { Id = 5, Name = "Filasha", Price = 400.0 }
            };
        }
    }
}
