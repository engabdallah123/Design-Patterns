using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITI_Students
{
    // Publisher
    public  class Students
    {
        public Action<Students> Event; 
        public string Name {  get; set; }
        public int Age { get; set; }
        public int Id {  get; set; }
        int absentDays;
        public int AbsentDays
        {
            get => absentDays;
            set
            {
                absentDays += value;
                if (absentDays > 5)
                    Event?.Invoke(this); // fire event ,,,, ? => Becuase the null referance exception

            }
        }
        public Students()
        {
            absentDays=AbsentDays;
        }
        public override string ToString()
        {
            return $"Id: {Id} , Name: {Name} , Age: {Age} , Absent days: {AbsentDays}";
        }
    }
}
