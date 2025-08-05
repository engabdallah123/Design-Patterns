using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_Students
{
    public class Departments
    {
        // subscriper
        public string DepartName { get; set; }
        HashSet<Students> students = new HashSet<Students>();

        public void Add(Students s)
        {
            students.Add(s);
            s.Event = Remove;  // regestration

        }
        public void Remove(Students s)
        {
            students.Remove(s);

        }
        public  void Print()
        {
            Console.WriteLine($" Depart of {DepartName} \n The Students :");
            foreach(var item in students)
            {
                Console.WriteLine(item);
            }

        }
        public override string ToString()
        {
            return $" Set of {DepartName} is contain of {students.Count} students";
        }
    }
}
