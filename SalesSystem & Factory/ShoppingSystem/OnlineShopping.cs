using CustomerDiscount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSystem
{
   public class OnlineShopping: ShoppingCart
    {
        protected override void ApplayDiscount(Invoice invoice)
        {
            if (invoice.TotalPrice >= 10000)
                invoice.DiscountPercentage = 0.05; // 5% discount for online shopping
        }
    }
}
