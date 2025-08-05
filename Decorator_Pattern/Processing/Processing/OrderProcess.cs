using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Processing
{
    internal class OrderProcess : IOrderProcess
    {
        public void Process(Order order)
        {
            if (order.OrderLines.Count() == 0)
                throw new Exception("Order Line Is Empty!");
           
            // simulation
            Thread.Sleep(Random.Shared.Next(1000, 4000));

            Console.WriteLine("Process Has been Done.");
        }
    }
}
