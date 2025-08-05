using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDiscount.Strategy
{
    public class SilverCustomerStrategy : ICostumerDiscountStrategy
    {
        public double CalculateDiscountPercentage(double totalPrice)
        {
            return totalPrice >= 10000 ? 0.05 : 0; // discount 5%
        }
    }
}
