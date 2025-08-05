using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Processing
{
   internal interface IOrderProcess 
    {
        void Process(Order order);
    }
}
