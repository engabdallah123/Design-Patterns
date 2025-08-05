using CustomerDiscount;
using CustomerDiscount.Strategy;
using SalesSystem.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSystem.Factory
{
    public class CustomerDiscountStartegyFactory 
    {
        // Simple Factory
        public ICostumerDiscountStrategy GetCustomerDiscountStrategy(CustomerCategory customerCategory)
        {
            ICostumerDiscountStrategy costumerDiscountStrategy = null;
            switch (customerCategory)
            {
                case CustomerCategory.Gold:
                    costumerDiscountStrategy = new GoldCustomerStrategy();
                    break;
                case CustomerCategory.Silver:
                    costumerDiscountStrategy = new SilverCustomerStrategy();
                    break;
                case CustomerCategory.New:
                    costumerDiscountStrategy = new NewCustomerStrategy();
                    break;
                default:
                    return new NullObjectDiscountPattern();
            }
            return costumerDiscountStrategy;
        }

    }
}
