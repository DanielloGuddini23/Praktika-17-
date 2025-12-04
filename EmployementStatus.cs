using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
        enum EmployementStatus { Active, OnLeave, Terminated }

        class Employee
        {
            public string Name;
            public DateTime? HireDate;
            public EmployementStatus Status;

            public int GetYearsWorked()
            {
                return HireDate == null ? -1 : DateTime.Now.Year;
            }

            public override string ToString()
            {
                string stash = HireDate == null ? "Не указан" : (DateTime.Now - HireDate).ToString();
                return ($"{Name}, cтатус {Status}, стаж {stash}");
            }
        }
    }

