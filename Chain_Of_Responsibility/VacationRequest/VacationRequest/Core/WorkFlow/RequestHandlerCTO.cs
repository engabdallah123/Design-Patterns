using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core.WorkFlow
{
    internal class RequestHandlerCTO : RequestHandler
    {
        public override void Process(VcationRequest request)
        {
            // CTO can approve Technical Manager requests 
            if (request.Employee.JobTitle == JobTitle.TechnicalManager)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"CTO approved the request for {request.Employee.Name} from {request.StartDate.ToShortDateString()} to {request.EndDate.ToShortDateString()}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                CallNext(request);
            }
        }
    }
}
