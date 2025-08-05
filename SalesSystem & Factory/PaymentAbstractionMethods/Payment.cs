using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentAbstractionMethods
{
  public  class Payment
    {
        public int CustomerId { get; set; }
        public double ChargeAmount { get; set; }
        public Guid ReferanceNumbr { get; set; }
    }
}
