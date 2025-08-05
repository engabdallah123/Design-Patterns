namespace Company
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Company company = new GameCompany(); // Create an instance of GameCompany
            company.CreatEmployees(); // Create employees for the company
            company.CreatYourWork(); // Each employee does their work

        }
    }
}
