using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Processing.Decorator
{
    internal class OrderProcessingQueuingDecorator : IOrderProcess
    {
        private readonly IOrderProcess orderProcess;
        private Queue<Order> orderQueue = new Queue<Order>();
        public OrderProcessingQueuingDecorator(IOrderProcess orderProcess)
        {
            this.orderProcess = orderProcess;
        }
        public void Process(Order order)
        {
            orderQueue.Enqueue(order);
            Console.WriteLine($"Order has been added to the queue. Current queue size: {orderQueue.Count}");
        }
    }
}
