namespace Event_Handling
{

    internal class Program   // subscriper
    {

        public static bool Cond1(int x,int y)
        {
            return x > y;
        }
        static void Main(string[] args)
        {
            int[] arr1 = { 22, 33, 44, 12, 55, 33, 66, 74, 89 };
            Sorting s1 = new Sorting();
            s1.m += Cond1; // Register  ,, will be excuted
            s1.m += (x, y) => x < y;    // Register ,, will be excuted and will be returned
            s1.SortInt(arr1);
            foreach (int x in arr1)
            {
                Console.WriteLine(x);
            }
        }
    }
}
