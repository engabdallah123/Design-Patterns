using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
    class SoftwareCompany : Company
    {
        public override void CreatEmployees() // must be implemented in derived classes because it is abstract in the base class
        {
            Employees = new List<IEmployee>
            {
                new Developer(),
                new Tester(),
               
            };
        }
    }
}
