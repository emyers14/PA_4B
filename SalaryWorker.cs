using System;

namespace ProgrammingAssignment4B
{
    public class SalaryWorker : Employee
    {
        public double YearlySalary { get; set; }

        public SalaryWorker(int employeeNumber, string firstName, string lastName, double yearlySalary)
            : base(employeeNumber, firstName, lastName)
        {
            YearlySalary = yearlySalary;
        }

        public override double CalculateWeeklyPay()
        {
            return YearlySalary / 52.0;
        }

        public override string GetEmployeeType()
        {
            return "Salary Worker";
        }
    }
}