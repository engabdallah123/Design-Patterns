using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core.WorkFlow
{
    internal class RequsetHandlerTechnicalManager : RequestHandler
    {
        public override void Process(VcationRequest request)
        {
            // Technical Manager can approve a request of developer if its > 3 and rqequests of team leader 
            if (request.Employee.JobTitle == JobTitle.Developer && request.TotalDays > 3 || 
                request.Employee.JobTitle == JobTitle.TeamLeader)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Technical Manager approved the request for {request.Employee.Name} from {request.StartDate.ToShortDateString()} to {request.EndDate.ToShortDateString()}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                CallNext(request);
            }

        }
    }
}
