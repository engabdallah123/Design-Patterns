using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDiscount.Strategy
{
    public class GoldCustomerStrategy : ICostumerDiscountStrategy
    {
        public double CalculateDiscountPercentage(double totalPrice)
        {
            return totalPrice >= 10000 ? 0.1 : 0; // discount 10%
        }
    }
}
