using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Processing.Decorator
{
    internal class OrderProcessingProfileDecorator : IOrderProcess
    {
        private readonly IOrderProcess orderProcess;

        public OrderProcessingProfileDecorator(IOrderProcess orderProcess)
        {
            this.orderProcess = orderProcess;
        }
        public void Process(Order order)
        {
            var stopWatch =new  Stopwatch();
            stopWatch.Start();
            orderProcess.Process(order);
            stopWatch.Stop();

            Console.WriteLine($"The Process Took {stopWatch.Elapsed.TotalSeconds}s To Finshe");
        }
    }
}
