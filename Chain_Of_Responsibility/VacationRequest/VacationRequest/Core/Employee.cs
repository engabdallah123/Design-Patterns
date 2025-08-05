using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core
{
   internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateOnly DateOfEmployment { get; set; }
        public bool IsTerminated { get; set; }
        public JobTitle JobTitle { get; set; }
    }
}
