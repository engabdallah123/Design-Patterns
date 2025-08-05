using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company
{
   internal abstract class Company
    {
        List<IEmployee> employees = new List<IEmployee>(); // List to hold employees of the company.
        public List<IEmployee> Employees
        {
            get
            {
                return employees;
            }
            set
            {
                employees = value ?? new List<IEmployee>(); // Ensure the list is never null.
            }
        } 

        public abstract void CreatEmployees(); // This method will be implemented in derived classes to create specific types of employees.  
        
        public void CreatYourWork()
        {
            foreach (var employee in employees)
            {
                employee.DoWork(); // Each employee does their work.  
            }
        }
    }      
}
