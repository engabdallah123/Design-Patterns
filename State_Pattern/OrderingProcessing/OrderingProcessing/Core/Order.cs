using OrderingProcessing.State;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderingProcessing.Core
{
   public class Order
    {
        public Order()
        {
            State = new DraftState(this);
        }
       public IOrderState State { get; internal set; }
       public List<OrderLine> OrderLines { get; set; } = new();


        public void Cancel()
        {
            State.Cancel();
        }
        public void Confirm()
        {
            State.Confirm();
        }
        public void Deliver()
        {
            State.Deliver();
        }
        public void Process()
        {
            State.Process();
        }
        public void Return()
        {
            State.Return();
        }
        public void Ship()
        {
            State.Ship();
        }
    }
}
