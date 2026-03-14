using System;
using System.Collections.Generic;
using System.IO;

namespace ProgrammingAssignment4B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            string inputFile = "employee.txt";
            string outputFile = "report.txt";

            try
            {
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine("Input file employee.txt was not found.");
                    return;
                }

                string[] lines = File.ReadAllLines(inputFile);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

                    string employeeTypeCode = parts[0];

                    switch (employeeTypeCode)
                    {
                        case "S":
                            employees.Add(new SalaryWorker(
                                int.Parse(parts[1]),
                                parts[2],
                                parts[3],
                                double.Parse(parts[4])
                            ));
                            break;

                        case "H":
                            employees.Add(new HourlyWorker(
                                int.Parse(parts[1]),
                                parts[2],
                                parts[3],
                                double.Parse(parts[4]),
                                double.Parse(parts[5])
                            ));
                            break;

                        case "C":
                            employees.Add(new CommissionWorker(
                                int.Parse(parts[1]),
                                parts[2],
                                parts[3],
                                double.Parse(parts[4]),
                                double.Parse(parts[5]),
                                double.Parse(parts[6])
                            ));
                            break;

                        case "P":
                            employees.Add(new PieceWorker(
                                int.Parse(parts[1]),
                                parts[2],
                                parts[3],
                                double.Parse(parts[4]),
                                int.Parse(parts[5])
                            ));
                            break;

                        default:
                            Console.WriteLine("Unknown employee type found: " + employeeTypeCode);
                            break;
                    }
                }

                using (StreamWriter writer = new StreamWriter(outputFile))
                {
                    writer.WriteLine("Gross-pay salary report");
                    writer.WriteLine();

                    writer.WriteLine("{0,-20}{1,-15}{2,-15}{3,-15}{4,12}",
                        "Employee Type", "Employee #", "First Name", "Last Name", "Weekly Pay");

                    writer.WriteLine(new string('-', 77));

                    foreach (Employee emp in employees)
                    {
                        writer.WriteLine("{0,-20}{1,-15}{2,-15}{3,-15}{4,12:F2}",
                            emp.GetEmployeeType(),
                            emp.EmployeeNumber,
                            emp.FirstName,
                            emp.LastName,
                            emp.CalculateWeeklyPay());
                    }
                }

                Console.WriteLine("Report successfully created: " + outputFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}