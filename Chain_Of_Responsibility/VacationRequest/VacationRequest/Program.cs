using VacationRequest.Core;
using VacationRequest.Core.WorkFlow;

namespace VacationRequest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employee = new Employee
            {
                Id = 1,
                Name = "Abdallah Ebarhim",
                DateOfBirth = new DateOnly(2003, 6, 16),
                DateOfEmployment = new DateOnly(2026, 6, 15),
                IsTerminated = true,
                JobTitle = JobTitle.TeamLeader
            };
            var request = new VcationRequest
            {
                Employee = employee,
                StartDate = DateTime.Today.AddDays(3), 
                EndDate = DateTime.Today.AddDays(16)
            };

            Console.WriteLine($"`{employee.Name}` Is A {employee.JobTitle} He Want a Vacation Within ({request.TotalDays}) Dayes.");
            
            var validationHandler = new RequestHandlerValidation();
            var teamLeaderHandler = new RequestHandlerTeamLeader();
            var technicalManagerHandler = new RequsetHandlerTechnicalManager();
            var ctoHandler = new RequestHandlerCTO();
            var ceoHandler = new RequestHandlerCEO();

            // Set the chain of responsibility
            validationHandler.SetNextHandler(teamLeaderHandler);
            teamLeaderHandler.SetNextHandler(technicalManagerHandler);
            technicalManagerHandler.SetNextHandler(ctoHandler);
            ctoHandler.SetNextHandler(ceoHandler);

            // start the processing
            validationHandler.Process(request);

        }
    }
}
