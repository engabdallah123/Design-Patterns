using Processing.Decorator;

namespace Processing
{
        /* 
             * The decorator pattern is a structural pattern that allows behavior to be added to individual objects,
            * either statically or dynamically, without affecting the behavior of other objects from the same class.
             * It is typically used to extend the functionalities of classes in a flexible and reusable way.
             * In this example, we have an order processing system where we can add various decorators to enhance the
             * functionality of the order processing without modifying the original order processing logic.
              * The decorators include profiling, queuing, and error handling.
         */
    
    internal class Program
    {
        static void Main(string[] args)
        {
            var order = new Order();
            order.AddOrderLine(1, 4, 100);
            order.AddOrderLine(2, 9, 200);
            order.AddOrderLine(3, 5, 500);

            IOrderProcess orderProcess = new OrderProcess(); // Concrete implementation of IOrderProcess

            // Decorate the order process with profiling
            IOrderProcess process = new OrderProcessingProfileDecorator(orderProcess);
            process.Process(order);

            // Decorate the order process with queuing
            IOrderProcess process1 = new OrderProcessingQueuingDecorator(orderProcess);
            process1.Process(order);
            process1.Process(order);
            process1.Process(order);

            // Decorate the order process with error handling
            IOrderProcess process2 = new OrderProcessingHandlingDecorator(orderProcess);
            process2.Process(order);
        }
    }
}
