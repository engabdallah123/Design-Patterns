using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
  public  class CurrencyConverter
    {
      private IEnumerable<ExchangeRate>? _rates; // for storing exchange rates
        private CurrencyConverter() // private constructor for singleton pattern
        {
            LoadExchangeRates();
        }
        private static CurrencyConverter? _instance;
        private static readonly object _lock = new object();
        public static CurrencyConverter Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock) // for multi threading safety
                    {
                        if (_instance == null)
                        {
                            _instance = new CurrencyConverter();
                        }
                    }                    
                }
                return _instance;
            }
        }
        private void LoadExchangeRates()
        {
            Thread.Sleep(3000); // Simulate a delay for loading rates, e.g., from a database or API
            // Simulate loading exchange rates from a database or an API
            _rates = new List<ExchangeRate>
            {
                new ExchangeRate("USD", "EUR", 0.85m),
                new ExchangeRate("EUR", "USD", 1.18m),
                new ExchangeRate("USD", "GBP", 0.75m),
                new ExchangeRate("GBP", "USD", 1.33m)
            };
        }
        public decimal Convert(string baseCurrency, string targetCurrency, decimal amount)
        {
           
            var rate = _rates.FirstOrDefault(r => r.BaseCurrency == baseCurrency && r.TargetCurrency == targetCurrency);
            if (rate == null)
            {
                throw new InvalidOperationException($"Exchange rate from {baseCurrency} to {targetCurrency} not found.");
            }
            return amount * rate.Rate;
        }
    }
}
