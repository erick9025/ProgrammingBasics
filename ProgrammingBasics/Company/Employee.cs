using ProgrammingBasics.Financial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgrammingBasics.Employee
{
    public class Employee
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public DateTime HiringDate { get; private set; }
        public BanamexDebitCard PayrollCard { get; set; }

        public Employee(string firstName, string lastName, DateTime dateOfHiring)
        {
            this.FirstName = firstName;
            this.LastName = lastName;
            this.HiringDate = dateOfHiring;
        }

        public void PrintHiringDetails()
        {
            int month = this.HiringDate.Month;
            string details = string.Empty;

            // Build output message
            details = LastName + ", " + FirstName + " joined Unosquare on the year " + this.HiringDate.Year + " in the {qKey}.";

            switch (month)
            {
                case 1:
                case 2:
                case 3:
                    details = details.Replace("{qKey}", "Q1");
                    break;

                case 4:
                case 5:
                case 6:
                    details = details.Replace("{qKey}", "Q2");
                    break;

                case 7:
                case 8:
                case 9:
                    details = details.Replace("{qKey}", "Q3");
                    break;

                case 10:
                case 11:
                case 12:
                    details = details.Replace("{qKey}", "Q4");
                    break;
            }

            Console.WriteLine(details);
        }
    }
}
