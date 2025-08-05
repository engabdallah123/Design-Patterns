using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Handling
{
    internal class Sorting  // publisher
    {
        public event Func<int, int, bool> m; // Pointer

        public static void Swap<t> (ref t x, ref t y)
        {
            t temp;
            temp = x;
            x = y;
            y = temp;
        }
        public  void SortInt(int[] arr)  // event will be excute ,, this function is "instance" because axcepting variabl from delegate
        {
            for(int i = 0; i < arr.Length; i++)
            {
                for(int j = 0;j<arr.Length-1;j++)
                {
                    if (m.Invoke(arr[j], arr[j+1]))        // fire event  
                        Swap(ref arr[j], ref arr[j+1]);
                }
            }
        }

    }
}
