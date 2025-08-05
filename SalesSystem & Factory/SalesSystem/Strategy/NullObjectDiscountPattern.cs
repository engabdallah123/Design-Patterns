using CustomerDiscount.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSystem.Strategy
{
    public class NullObjectDiscountPattern : ICostumerDiscountStrategy
    {
        public double CalculateDiscountPercentage(double totalPrice)
        {
            return 0; // No discount applied for unsupported customer categories
        }
    }
}
