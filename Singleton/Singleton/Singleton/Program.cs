namespace Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.WriteLine("Enter Base Currency..");
                var baseCurrency = Console.ReadLine();
                Console.WriteLine("Enter Target Currency..");
                var targetCurrency = Console.ReadLine();
                Console.WriteLine("Enter Amount..");
                var amountInput = decimal.Parse(Console.ReadLine() ?? "0");

                try
                {
                    var converter = CurrencyConverter.Instance.Convert(baseCurrency, targetCurrency, amountInput);
                    Console.WriteLine($"{amountInput} {baseCurrency} = {converter} {targetCurrency}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                Console.WriteLine("=============================================");
            }
        }
    }
}
