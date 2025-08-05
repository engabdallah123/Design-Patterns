using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentAbstractionMethods
{
   public abstract class PaymentProcessor
    {
        protected abstract IPaymentMethod  CreatePaymentMethod(); // Factory method to create a payment method

        public Payment ProcessPayment(int customerId, double amount)
        {
            // Create the payment method
             var paymentMethod = CreatePaymentMethod();
            // Charge the payment
            var payment = paymentMethod.Charge(customerId, amount);
            // Return the processed payment
            return payment;
        }

    }
}
