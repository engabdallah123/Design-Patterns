using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem
{
   internal class Employee  // Imutable class
    {
        public string Name { get;  }
        public string Email { get; }
        public double BasicSalary { get; }
        public Employee(string name = "",string email = "", double salary = 0.00)
        {
            Name = name;
            Email = email;
            BasicSalary = salary;

        }
    }
}
