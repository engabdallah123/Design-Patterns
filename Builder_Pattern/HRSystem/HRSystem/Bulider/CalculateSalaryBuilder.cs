using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem.Bulider
{
   internal class CalculateSalaryBuilder
    {
       private int _taxPercentage;
       private double _bonusPercentage;
       private double _trasportation;
       private double _educationPackage;
       private bool _sendPaySlip;
       private bool _postResultToGl;

        public CalculateSalaryBuilder WithTaxes(int taxPercentage)
        {
            LogMassage($"Setting tax percentage to {taxPercentage}%");
            _taxPercentage = taxPercentage;
            return this;
        }
        public CalculateSalaryBuilder WithBonus(double bonusPercentage)
        {
            LogMassage($"Setting bonus percentage to {bonusPercentage}%");
            _bonusPercentage = bonusPercentage;
            return this;
        }
        public CalculateSalaryBuilder WithTrasportation(double trasportation)
        {
            LogMassage($"Setting trasportation allowance to {trasportation}");
            _trasportation = trasportation;
            return this;
        }
        public CalculateSalaryBuilder WithEducationPa(double educationPackage)
        {
            LogMassage($"Setting education package to {educationPackage}");
            _educationPackage = educationPackage;
            return this;
        }
        public CalculateSalaryBuilder WithPaySlip(bool sendPaySlip)
        {
            _sendPaySlip = sendPaySlip;
            return this;
        }
        public CalculateSalaryBuilder WithPostResult(bool postResultToGl)
        {
            _postResultToGl = postResultToGl;
            return this;
        }
        public void LogMassage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ForegroundColor = ConsoleColor.White;
        }

        public CalculateSalary Build() 
        {
            return new CalculateSalary(_taxPercentage, _bonusPercentage, _trasportation,
                _educationPackage, _sendPaySlip, _postResultToGl);

        }
    }
}
