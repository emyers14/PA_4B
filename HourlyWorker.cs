using System;

namespace ProgrammingAssignment4B
{
    public class HourlyWorker : Employee
    {
        public double HoursWorked { get; set; }
        public double WageRate { get; set; }

        public HourlyWorker(int employeeNumber, string firstName, string lastName, double hoursWorked, double wageRate)
            : base(employeeNumber, firstName, lastName)
        {
            HoursWorked = hoursWorked;
            WageRate = wageRate;
        }

        public override double CalculateWeeklyPay()
        {
            return HoursWorked * WageRate;
        }

        public override string GetEmployeeType()
        {
            return "Hourly Worker";
        }
    }
}