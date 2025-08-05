using CustomerDiscount.Strategy;

namespace CustomerDiscount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var customerDataReader = new CustomerDataReader();
            var customers = customerDataReader.GetCustomers().ToList();
            while (true) {

                Console.WriteLine("Costumer List: [1] Abdallah Ebrahim [2] Mohamed Ali");
                Console.WriteLine("Please Enter Costumer's Id:");
                var costumerId = int.Parse(Console.ReadLine());
                Console.WriteLine("Please Enter Quantity:");
                var quantity = int.Parse(Console.ReadLine());
                Console.WriteLine("Please Enter Unit Price:");
                var unitPrice = int.Parse(Console.ReadLine());


                var customer = customers.First(x => x.ID == costumerId);

                ICostumerDiscountStrategy costumerDiscountStrategy = null;
                switch (customer.Category)
                {
                    case CustomerCategory.Gold:
                        costumerDiscountStrategy = new GoldCustomerStrategy();
                        break;
                    case CustomerCategory.Silver:
                        costumerDiscountStrategy = new SilverCustomerStrategy();
                        break;
                    default:
                        Console.WriteLine("No discount available");
                        continue;
                }
                var invoiceManager = new InvoiceManager();
                invoiceManager.SetDiscountStrategy(costumerDiscountStrategy);
                var invoice = invoiceManager.SetInvoiceCustomer(customer, quantity, unitPrice);
              
                Console.WriteLine($"Invoice Created for customer {customer.Name} With Net Discount {invoice.NetPrice}");
                Console.WriteLine("Press any key to create anthor invoice");
                Console.ReadKey();
                Console.WriteLine("------------------------------------------------------");


            }
        }
    }
}
