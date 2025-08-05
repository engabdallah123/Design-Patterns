using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
    class GameCompany : Company
    {
        public override void CreatEmployees() // must override the abstract method from the base class
        {
            Employees = new List<IEmployee>
            {
                new Developer(),
                new Designer(),
                
            };
        }

        public override string ToString()
        {
            return $"Game Company with {Employees.Count} employees";
        }
    }
}
