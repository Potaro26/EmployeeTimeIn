using System;
using System.Collections.Generic;

namespace TimeTrackingSystem
{
    abstract class TimeComputation
    {
        public abstract double ComputeHours(DateTime timeIn, DateTime timeOut);
    }

    class WorkHours : TimeComputation
    {
        public override double ComputeHours(DateTime timeIn, DateTime timeOut)
        {
            return (timeOut - timeIn).TotalHours;
        }
    }

    class Employee
    {
        public string EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string Location { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public int TotalHours { get; set; }
        public string Note { get; set; }
    }

    class Program
    {
        static Dictionary<string, Employee> EmployeeRecord = new Dictionary<string, Employee>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("===== EMPLOYEE TIME-IN SYSTEM =====\n");

                string empNo;
                while (true)
                {
                    Console.Write("Employee Number: ");
                    empNo = Console.ReadLine();
                    if (!string.IsNullOrEmpty(empNo) && long.TryParse(empNo, out _))
                        break;
                    Console.WriteLine("Invalid input!");
                }

                string location;
                while (true)
                {
                    Console.Write("Which office are you located? ");
                    location = Console.ReadLine();
                    if (location.Equals("Philippines", StringComparison.OrdinalIgnoreCase) ||
                        location.Equals("United States", StringComparison.OrdinalIgnoreCase) ||
                        location.Equals("India", StringComparison.OrdinalIgnoreCase))
                        break;
                    Console.WriteLine("Invalid location! Please enter exactly: Philippines, United States, or India.");
                }

                TimeZoneInfo tz = null;
                if (location.Equals("Philippines", StringComparison.OrdinalIgnoreCase))
                    tz = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
                else if (location.Equals("United States", StringComparison.OrdinalIgnoreCase))
                    tz = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                else if (location.Equals("India", StringComparison.OrdinalIgnoreCase))
                    tz = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime timeIn = TimeZoneInfo.ConvertTime(DateTime.Now, tz);

                Console.WriteLine("\nEmployee Number:");
                Console.WriteLine(empNo);

                Console.WriteLine("\nWhich office are you located?");
                Console.WriteLine(location);

                Console.WriteLine("\nYou clocked in at:");
                Console.WriteLine("Date: " + timeIn.ToString("MM/dd/yy"));
                Console.WriteLine("Time: " + timeIn.ToString("hh:mm:ss tt"));

                string empName;
                while (true)
                {
                    Console.Write("\nEnter Employee Name: ");
                    empName = Console.ReadLine();
                    if (!string.IsNullOrEmpty(empName) && IsAllLetters(empName))
                        break;
                    Console.WriteLine("Invalid input!");
                }

                Console.WriteLine("\nPress ENTER to Time-Out...");
                Console.ReadLine();
                DateTime timeOut = TimeZoneInfo.ConvertTime(DateTime.Now, tz);

                Console.WriteLine("\nYou clocked out at:");
                Console.WriteLine("Date: " + timeOut.ToString("MM/dd/yy"));
                Console.WriteLine("Time: " + timeOut.ToString("hh:mm:ss tt"));

                WorkHours wh = new WorkHours();
                int totalHours = (int)Math.Round(wh.ComputeHours(timeIn, timeOut));

                string note = "";
                if (totalHours < 9)
                    note = "Early Out. Hours left: " + (9 - totalHours) + " hours";
                else if (totalHours > 9)
                    note = "Overtime. Hours extended: " + (totalHours - 9) + " hours";

                Employee emp = new Employee
                {
                    EmployeeNumber = empNo,
                    EmployeeName = empName,
                    Location = location,
                    TimeIn = timeIn,
                    TimeOut = timeOut,
                    TotalHours = totalHours,
                    Note = note
                };

                EmployeeRecord[empNo] = emp;

                Console.WriteLine("\nEmployee Log:");
                Console.WriteLine("Name: " + emp.EmployeeName);
                Console.WriteLine("Location: " + emp.Location);
                Console.WriteLine("Time In:");
                Console.WriteLine("Date: " + emp.TimeIn.ToString("MM/dd/yy"));
                Console.WriteLine("Time: " + emp.TimeIn.ToString("hh:mm:ss tt"));
                Console.WriteLine("Time Out:");
                Console.WriteLine("Date: " + emp.TimeOut.ToString("MM/dd/yy"));
                Console.WriteLine("Time: " + emp.TimeOut.ToString("hh:mm:ss tt"));
                Console.WriteLine("Total Hours: " + emp.TotalHours);
                Console.WriteLine("Note: " + emp.Note);

                Console.Write("\nDo you want to enter another record? (y/n): ");
                string choice = Console.ReadLine();
                if (!choice.Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nThank you!");
                    break;
                }

                Console.WriteLine("\n----------------------------------------\n"); 
            }
        }
        static bool IsAllLetters(string s)
        {
            foreach (char c in s)
            {
                if (!char.IsLetter(c) && c != ' ')
                    return false;
            }
            return true;
        }
    }
}