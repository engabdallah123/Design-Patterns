using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem
{
   internal class CalculateSalary  // Imutable class
    {
        public int TaxPercentage { get; }
        public double BonusPercentage { get; }
        public double Trasportation { get; }
        public double EducationPackage { get; }
        public bool SendPaySlip { get; }
        public bool PostResultToGl { get; }
        public CalculateSalary(int taxPercentage =0, double bonusPercentage = 0,double trasportation = 0, 
            double educationPackage = 0,bool sendPaySlip = true, bool postResultToGl = true)
        {
            TaxPercentage = taxPercentage;
            BonusPercentage = bonusPercentage;
            Trasportation = trasportation;
            EducationPackage = educationPackage;
            SendPaySlip = sendPaySlip;
            PostResultToGl = postResultToGl;

        }

        public double CalculateNetSalary(Employee employee)
        {
           var bonus = employee.BasicSalary * BonusPercentage / 100;
            var tax = employee.BasicSalary * TaxPercentage / 100;
            var netSalary = employee.BasicSalary + bonus - tax + Trasportation + EducationPackage;

            if(SendPaySlip)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Pay slip for `{employee.Name}` has been sent to {employee.Email}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            if (PostResultToGl)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Salary: {netSalary} for `{employee.Name}` has been posted to GL");
                Console.ForegroundColor = ConsoleColor.White;
            }
            return netSalary;

        }
    }
}
