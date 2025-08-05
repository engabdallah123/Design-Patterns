using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Processing.Decorator
{
    internal class OrderProcessingHandlingDecorator : IOrderProcess
    {
        private readonly IOrderProcess orderProcess;

        public OrderProcessingHandlingDecorator(IOrderProcess orderProcess)
        {
            this.orderProcess = orderProcess;
        }
        public void Process(Order order)
        {
            try
            {
                orderProcess.Process(order);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
           
        }
    }
}
