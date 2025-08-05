using OrderingProcessing.Core;

namespace OrderingProcessing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var Products = new ProductDataReader().GetProducts();
            Console.WriteLine("Products List:");
            foreach (var item in Products)
            {
                Console.WriteLine($"\t.{item.Id} {item.Name} -> ({item.Price})");
            }
            Console.WriteLine("-----------------------------------------");
            while (true)
            {
                Console.Write("Enter Id Of Product To Select (0 If You Finish): ");
                var ProductId = int.Parse(Console.ReadLine());
                if (ProductId == 0)
                    break;

                var Product = Products.FirstOrDefault(p => p.Id == ProductId);
                Console.WriteLine("Enter Quantity Of Product:");
                var Quantity = int.Parse(Console.ReadLine());

            }
            Console.WriteLine();
            var Order = new Order();
            while (true)
            {
                Console.WriteLine("[Select Action]:");
                Console.WriteLine("\t1. Confirm Order");
                Console.WriteLine("\t2. Process Order");
                Console.WriteLine("\t3. Cancel Order");
                Console.WriteLine("\t4. Ship Order");
                Console.WriteLine("\t5. Deliver Order");               
                Console.WriteLine("\t6. Return Order");
                Console.WriteLine("\t0. Exit");

                Console.WriteLine();
                var Action = int.Parse(Console.ReadLine());
                try
                {
                    if(Action == 0)
                        break;
                    if (Action == 1)
                        Order.Confirm();
                    else if (Action == 2)
                        Order.Process();
                    else if (Action == 3)
                        break;
                    else if (Action == 4)
                        Order.Ship();
                    else if (Action == 5)
                        Order.Deliver();
                    else if (Action == 6)
                        break;
                    else
                        Console.WriteLine("Invalid Action");

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Order State Changed To: `{Order.State.GetType().Name}`");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                catch(Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Don't Allowed Chenge from `{Order.State.GetType().Name}` To This Action ");
                    Console.ForegroundColor = ConsoleColor.White;
                }


            }
            
        }
    }
}
