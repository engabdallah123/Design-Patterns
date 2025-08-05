using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core.WorkFlow
{
    internal class RequestHandlerCEO : RequestHandler
    {
        public override void Process(VcationRequest request)
        {
            if(request.Employee.JobTitle == JobTitle.CTO)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"CEO approved the request for {request.Employee.Name} from {request.StartDate.ToShortDateString()} to {request.EndDate.ToShortDateString()}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                CallNext(request);
            }
                 
        }
    }
}
