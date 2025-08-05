using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
    internal class Developer : IEmployee
    {
        public void DoWork()
        {
            // Simulate developing software
            Console.WriteLine("Developer is writing code.");
        }
    }
}
