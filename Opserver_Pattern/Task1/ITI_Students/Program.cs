namespace ITI_Students
{
    public class Program
    {
        static void Main(string[] args)
        {
            Students s1 = new Students() { Id = 1, Name = "Abdallah", Age = 22 };
            Students s2 = new Students() { Id = 2, Name = "Ahmed", Age = 23 };
            Students s3= new Students() { Id = 3, Name = "Hamada", Age = 24 };
            Students s4 = new Students() { Id = 4, Name = "Sara", Age = 25};
            Students s5 = new Students() { Id = 5, Name = "Mohamed", Age = 33 };
            Students s6 = new Students() { Id = 6, Name = "Malak", Age = 23};
            Students s7 = new Students() { Id = 7, Name = "Mariam", Age = 27};
            Students s8 = new Students() { Id = 8, Name = "Sanaa", Age = 29};


            

            Departments d1 = new Departments() { DepartName = "PD" };
            Departments d2 = new Departments() { DepartName = "OS" };

            d1.Add(s1);
            d1.Add(s2);
            d1.Add(s3);
            d1.Add(s4);
            Console.WriteLine(d1);
            d1.Print();


            Console.WriteLine("==========");
            d2.Add(s5);
            d2.Add(s6);
            d2.Add(s7);
            d2.Add(s8);

            s5.AbsentDays = 6;
            s6.AbsentDays = 7;

            Console.WriteLine(d2);
            d2.Print();


            /*
            Console.WriteLine("=============");
            Club club = new Club() { Name = "Markaz Shabab Elrobaa" };
            club.Print();
            Console.WriteLine(club);
            */
        }
    }
}
