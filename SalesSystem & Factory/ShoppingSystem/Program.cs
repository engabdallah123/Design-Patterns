using CustomerDiscount;
using PaymentAbstractionMethods;
using SalesSystem;
using ShoppingSystem.Payment;

namespace ShoppingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var customers = new CustomerDataReader().GetCustomers().ToList();
            var items = new ItemDataReader().GetItems();
            Console.WriteLine("Customer List:");
            foreach (var customer in customers)
            {
                Console.WriteLine($"\t.{customer.ID} {customer.Name} ({customer.Category})");
            }
            Console.WriteLine();
            Console.WriteLine("Items List:");
            foreach (var item in items)
            {
                Console.WriteLine($"\t.{item.Id} {item.Name} ({item.Price})");
            }
            Console.WriteLine("=========================================");
           while(true)
            {
                Console.WriteLine("Enter Customer Id:");
                var cust = int.Parse(Console.ReadLine());

                Console.Write("Select Shopping Cart Type (Online | Instore): ");
                ShoppingCart shoppingCart = Console.ReadLine().Equals("Online", StringComparison.OrdinalIgnoreCase) ? new OnlineShopping() : new InstoreShopping();

                while (true)
                {
                    Console.WriteLine("Enter Id Of The Item (0 If You Finsh The Order):");
                    var itemId = int.Parse(Console.ReadLine());

                    if (itemId == 0)
                        break;

                    Console.WriteLine("Enter Quantity:");
                    var quantity = int.Parse(Console.ReadLine());
                    var item = items.FirstOrDefault(i => i.Id == itemId);
                    shoppingCart.AddItem(itemId, quantity, item.Price);
                }

                var selectedCustomer = customers.First(customers => customers.ID == cust);

                Console.Write("Select Payment Method (Visa | Paypal): ");
                PaymentProcessor paymentMethod = Console.ReadLine() == "Visa" ? new VisaFactoryProcessor() : new PaypalFactoryProcessor();
                shoppingCart.CheckOut(selectedCustomer,paymentMethod);
                Console.WriteLine();
                Console.WriteLine("Press Any Key To Create Anthor Invoice...");
                Console.ReadKey();
                Console.WriteLine("----------------------------------------------------------------");
            }
        }
    }
}
