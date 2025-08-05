using OrderingProcessing.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderingProcessing.State
{
    public class ConfirmedState : IOrderState
    {
        private readonly Order order;
        public ConfirmedState(Order order)
        {
            this.order = order;
        }
        public void Cancel()
        {
         order.State = new CancelState(order);
        }

        public void Confirm()
        {
            throw new NotImplementedException();
        }

        public void Deliver()
        {
            throw new NotImplementedException();
        }

        public void Process()
        {
            order.State = new ProcessedState(order);
        }

        public void Return()
        {
            throw new NotImplementedException();
        }

        public void Ship()
        {
            throw new NotImplementedException();
        }
    }
}
