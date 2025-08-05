using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_Students
{
    public class Club
    {
        public string Name { get; set; }
        HashSet<Students> student =new HashSet<Students>();

        public void Add(Students s)
        {
            student.Add(s);
            s.Event = RemoveSt;  // regestration

        }
        public void RemoveSt(Students s)
        {
            student.Remove(s);

        }
        public void Print()
        {
            Console.WriteLine($" Club of {Name} \n The Students :");
            foreach (var item in student)
            {
                Console.WriteLine(item);
            }

        }
        public override string ToString()
        {
            return $" Club of {Name} is contain of {student.Count} students";
        }
    }
}
