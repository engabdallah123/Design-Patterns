using PaymentAbstractionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSystem.Payment
{
    public class PayPalPaymentMethod : IPaymentMethod
    {
        public PaymentAbstractionMethods.Payment Charge(int customerId, double amount)
        {
            return new PaymentAbstractionMethods.Payment
            {
                ReferanceNumbr = Guid.NewGuid(),
                ChargeAmount = amount + (amount * 0.05), // Adding a 5% transaction fee
                CustomerId = customerId,
            };
        }
    }
}
