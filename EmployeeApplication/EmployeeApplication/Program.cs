using System;

namespace ConsoleApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int EmployeeID = 0;
            string FirstName = string.Empty;
            string LastName = string.Empty;
            char Gender = '\0';
            bool IsManager = false;
            decimal AnnualSalary = 0;

            Console.WriteLine("Please Enter the Employee ID");
            EmployeeID = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please Enter the First Name");
            FirstName = Console.ReadLine();

            Console.WriteLine("Please Enter the Last Name");
            LastName = Console.ReadLine();

            Console.WriteLine("Please Enter the Salary");
            AnnualSalary = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Please Enter the Gender");
            Gender = Convert.ToChar(Console.ReadLine());

            Console.WriteLine("Please Enter the Manager");
            IsManager = Convert.ToBoolean(Console.ReadLine());

            string GenderSelection = (Gender == 'f' || Gender == 'F') ? "Female" : "Male";

            string ManagerSelection = (IsManager) ? "And He is a Manager" : "He is not a Manager";

            string Narrative = $"The Id for the Employee is {EmployeeID}";
            Narrative += $" And his Full Name is {FirstName} {LastName} {Environment.NewLine}";
            Narrative += $"He is a {GenderSelection} Employee and {ManagerSelection} {Environment.NewLine}";
            Narrative += $"His Annuall Salary is {AnnualSalary} Pounds";

            Console.Clear();

            Console.WriteLine(Narrative);

            Console.ReadKey();


        }
    }
}