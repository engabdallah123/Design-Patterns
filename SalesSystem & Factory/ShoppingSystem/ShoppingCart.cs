using CustomerDiscount;
using PaymentAbstractionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSystem
{
    public abstract class ShoppingCart
    {
        private List<InvoiceLine> _line = new List<InvoiceLine>();

        public void AddItem(int itemID, int quantity, int unitPrice)
        {
            _line.Add(new InvoiceLine { ItemId = itemID, Quantity = quantity, UnitPrice = unitPrice });

        }
        public void CheckOut(Customer customer, PaymentProcessor payment)
        {
            var invoice = new Invoice()
            {
                Customer = customer,
                Lines = _line
            };

            // start Template Method pattern
            ApplayTaskes(invoice);    // [1]
            ApplayDiscount(invoice);  // [2]
            ProcessPayment(invoice, payment);  // [3]
        }

        protected abstract void ApplayDiscount(Invoice invoice); // Template Method pattern ==> Online -> 5% discount, InStore -> No discount

        private void ProcessPayment(Invoice invoice, PaymentProcessor payment)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\tProcessing payment for customer `{invoice.Customer.Name}` with Net Price: {invoice.NetPrice}");
            var paymentResult = payment.ProcessPayment(invoice.Customer.ID, invoice.NetPrice);
            Console.WriteLine($"\tPayment Charge {paymentResult.ChargeAmount} , Payment Reference {paymentResult.ReferanceNumbr}");
            Console.ForegroundColor = ConsoleColor.White;

        }

        private void ApplayTaskes(Invoice invoice)
        {
            invoice.Taxes = invoice.TotalPrice * 0.15; // 15% taxes
        }
    }
}
