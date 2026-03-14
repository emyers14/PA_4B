using System;

namespace ProgrammingAssignment4B
{
    public class CommissionWorker : Employee
    {
        public double YearlySalary { get; set; }
        public double CommissionRate { get; set; }
        public double Sales { get; set; }

        public CommissionWorker(int employeeNumber, string firstName, string lastName,
            double yearlySalary, double commissionRate, double sales)
            : base(employeeNumber, firstName, lastName)
        {
            YearlySalary = yearlySalary;
            CommissionRate = commissionRate;
            Sales = sales;
        }

        public override double CalculateWeeklyPay()
        {
            return (YearlySalary / 52.0) + (CommissionRate * Sales);
        }

        public override string GetEmployeeType()
        {
            return "Commission Worker";
        }
    }
}