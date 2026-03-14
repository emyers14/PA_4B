using System;

namespace ProgrammingAssignment4B
{
    public abstract class Employee
    {
        public int EmployeeNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Employee(int employeeNumber, string firstName, string lastName)
        {
            EmployeeNumber = employeeNumber;
            FirstName = firstName;
            LastName = lastName;
        }

        public abstract double CalculateWeeklyPay();

        public abstract string GetEmployeeType();
    }
}