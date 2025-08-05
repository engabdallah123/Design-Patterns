using System.Collections;

namespace Day_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = [23, 44, 3, 55, 6, 255];
            int[] arr = [23, 5, 44, 66, 2, 33, 89];
           var res= MyFindAll(list, x => x > 44);
            foreach (int i in res)
            {
                Console.WriteLine(i);
            }
        }

        public static List<int> MyFindAll(List<int> list, Func<int, bool> m)
        {
            List<int> result = new List<int>();
            foreach (int item in list)
            {
                if (m.Invoke(item)) 
                    result.Add(item);
            }
            return result;
        }


    }
}
