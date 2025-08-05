using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentAbstractionMethods
{
  public interface IPaymentMethod
    {
        public Payment Charge(int customerId, double amount); // Charge a payment for a customer
    }
}
