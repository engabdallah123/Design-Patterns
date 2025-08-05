using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDiscount
{
   public class Customer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public CustomerCategory Category { get; set; }
    }
}
