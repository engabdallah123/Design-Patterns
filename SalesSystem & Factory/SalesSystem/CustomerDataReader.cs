using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDiscount
{
   public class CustomerDataReader
    {
        public IEnumerable<Customer> GetCustomers()
        {
            return new[]
            {
                new Customer()
                {
                    ID = 1,
                    Name = "Adallah Ebrahim",
                    Category = CustomerCategory.Gold
                }
                ,
                new Customer()
                {
                    ID = 2,
                    Name = "Mohamed Ali",
                    Category = CustomerCategory.Silver
                },
                new Customer()
                {
                    ID = 3,
                    Name = "Ahmed Hassan",
                    Category = CustomerCategory.NotSupported
                },

            };
        }
    }
}
