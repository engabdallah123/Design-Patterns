using OrderingProcessing.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderingProcessing.State
{
    public class DileverdState : IOrderState
    {
        private readonly Order order;
        public DileverdState(Order order)
        {
            this.order = order;
        }
        public void Cancel()
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public void Return()
        {
            order.State = new ReturnedState(order);
        }

        public void Ship()
        {
            throw new NotImplementedException();
        }
    }
}
