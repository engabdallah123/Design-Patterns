using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDiscount.Strategy
{
   public interface ICostumerDiscountStrategy
    {
        public double CalculateDiscountPercentage(double totalPrice);
    }
}
