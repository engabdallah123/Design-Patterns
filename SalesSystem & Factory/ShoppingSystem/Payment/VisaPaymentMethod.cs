using PaymentAbstractionMethods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSystem.Payment
{
    public class VisaPaymentMethod : IPaymentMethod
    {
        public PaymentAbstractionMethods.Payment Charge(int customerId, double amount)
        {
            var stat = amount >= 1000 ? 0.02 : 0;
            return new PaymentAbstractionMethods.Payment
            {
                CustomerId = customerId,
                ChargeAmount = amount + stat * amount, // 2% extra charge for amounts >= 1000
                ReferanceNumbr = Guid.NewGuid() // Generate a unique reference number
            };
        }
    }
}
