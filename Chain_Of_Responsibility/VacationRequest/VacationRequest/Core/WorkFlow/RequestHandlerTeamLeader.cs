using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core.WorkFlow
{
    internal class RequestHandlerTeamLeader : RequestHandler
    {
        public override void Process(VcationRequest request)
        {
            // Team Leader can approve a request of developer if its <= 3 dayes 
            if (request.Employee.JobTitle == JobTitle.Developer && request.TotalDays <= 3)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Team Leader approved the request for {request.Employee.Name} from {request.StartDate.ToShortDateString()} to {request.EndDate.ToShortDateString()}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
               CallNext(request);
            }
        }
    }
}
