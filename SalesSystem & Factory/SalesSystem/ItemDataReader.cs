using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSystem
{
   public class ItemDataReader
    {
    
        public IEnumerable<Item> GetItems()
        {
            return new[]
            {
                new Item()
                {
                    Id = 1,
                    Name = "Labtop",
                    Price = 10000
                },
                new Item()
                {
                    Id = 2,
                    Name = "LCD",
                    Price = 5000
                },
                new Item()
                {
                    Id = 3,
                    Name = "KeyBoard",
                    Price = 1000
                },
                new Item()
                {
                    Id = 4,
                    Name = "Mouse",
                    Price = 500
                },
            };
            
        }
    }
}
