using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core.WorkFlow
{
    internal class RequestHandlerValidation : RequestHandler
    {
        public override void Process(VcationRequest request)
        {
            if (request.TotalDays < 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Invalid request for {request.Employee.Name} from {request.StartDate.ToShortDateString()} to {request.EndDate.ToShortDateString()}. Total days must be at least 1.");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                CallNext(request);
            }
        }
    }
}
