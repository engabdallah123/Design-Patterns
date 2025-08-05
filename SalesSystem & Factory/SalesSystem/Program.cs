using CustomerDiscount.Strategy;
using CustomerDiscount;
using SalesSystem.Strategy;
using SalesSystem.Factory;

namespace SalesSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var customerDataReader = new CustomerDataReader();
            var customers = customerDataReader.GetCustomers().ToList();
            while (true)
            {
                Console.WriteLine("Customers's List:");
                foreach (var cust in customers)
                {
                    Console.WriteLine($"\tID: {cust.ID}, Name: {cust.Name}, Category: {cust.Category}");
                }
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("Please Enter Costumer's Id:");
                var costumerId = int.Parse(Console.ReadLine());
                Console.WriteLine("Please Enter Quantity:");
                var quantity = int.Parse(Console.ReadLine());
                Console.WriteLine("Please Enter Unit Price:");
                var unitPrice = int.Parse(Console.ReadLine());


                var customer = customers.First(x => x.ID == costumerId);
                           
                var invoiceManager = new InvoiceManager();
                ICostumerDiscountStrategy costumerDiscountStrategy = new CustomerDiscountStartegyFactory().GetCustomerDiscountStrategy(customer.Category);
                invoiceManager.SetDiscountStrategy(costumerDiscountStrategy);
                var invoice = invoiceManager.SetInvoiceCustomer(customer, quantity, unitPrice);

                Console.WriteLine($"Invoice Created for customer `{customer.Name}` With Net Discount ({invoice.NetPrice})");
                Console.WriteLine("Press any key to create anthor invoice");
                Console.ReadKey();
                Console.WriteLine("------------------------------------------------------");


            }
        }
    }
}
