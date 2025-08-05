using CustomerDiscount.Strategy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerDiscount
{
    public class InvoiceManager
    {
        private ICostumerDiscountStrategy _costumerDiscountStrategy = null;
        public void SetDiscountStrategy(ICostumerDiscountStrategy strategy)
        {
            _costumerDiscountStrategy = strategy;
        }

        public Invoice SetInvoiceCustomer(Customer customer,int quantity, int unitPrice)
        {
            if (_costumerDiscountStrategy == null)
                throw new InvalidOperationException("Discount strategy has not been set.");

            var invoice = new Invoice()
            {
                Customer = customer,
                Lines = new[]
                {
                    new InvoiceLine() {Quantity=quantity, UnitPrice=unitPrice}
                }  
                
            };
            invoice.DiscountPercentage = _costumerDiscountStrategy.CalculateDiscountPercentage(invoice.TotalPrice);
            return invoice;
        }
    }
}
