using HRSystem.Bulider;

namespace HRSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = new CalculateSalaryBuilder();
            while (true)
            {
                Console.WriteLine("Select An Option:");
                Console.WriteLine("\t1. Add 20% Bouns");
                Console.WriteLine("\t2. Deduce 10% Tax");
                Console.WriteLine("\t3. Add 1000 Trasportation");
                Console.WriteLine("\t4. Add 2000 Education Package");
                Console.WriteLine("\t5. Send Pay Slip To Employee");
                Console.WriteLine("\t6. Post Result To GL");
                Console.WriteLine("\t0. Calculate Salary");

                var input = int.Parse(Console.ReadLine());

                if (input == 1)
                    builder.WithBonus(20);

                else if (input == 2)
                    builder.WithTaxes(10);

                else if (input == 3)
                    builder.WithTrasportation(1000);

                else if (input == 4)
                    builder.WithEducationPa(2000);

                else if (input == 5)
                    builder.WithPaySlip(true);

                else if (input == 6)
                    builder.WithPostResult(true);

                else if (input == 0)
                {
                  var calculator =  builder.Build();
                    var employee = new Employee("Abdallah Ebrahim", "abdallah@gmail.com", 90000);
                    calculator.CalculateNetSalary(employee);
                }
                    

                Console.ReadKey();
                Console.WriteLine("------------------------------------------");
            }
               
        }
    }
}
