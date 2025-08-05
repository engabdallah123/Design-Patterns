using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Processing
{
   internal class Order
    {
        private List<OrderLine> orderLines = new();
        public IEnumerable<OrderLine> OrderLines => orderLines;

        
        public void AddOrderLine(int id, int quantity, decimal price)
        {
           orderLines.Add(new OrderLine
           {
               ProductId = id,
               Quantity = quantity,
               Price = price
           });

        }
    }
}
