using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var c1 = new RGB(255, 148, 8);
            var c2 = c1;
            c2.R = 100;
            Console.WriteLine(c1);
            Console.WriteLine(c2);

            var order = new Order { Id = 1001, Total = 1500.50m };
            var order1 = order;
            order1.Total = 1488.42m;
            Console.WriteLine(order.Total);

            var file = new File { Permissions = FileAccess.Read | FileAccess.Write };
            Console.WriteLine(file.CanRead());
            Console.WriteLine(file.CanWrite());

            var w1 = new Pogoda { City = "Москва", Temperature = 4 };
            var w2 = new Pogoda { City = "Сочи", Temperature = null };
            Console.WriteLine(w1);
            Console.WriteLine(w2);
            Console.WriteLine(w2.Temperature ?? -1488);

            var emp = new Employee
            {
                Name = "Огузок",
                HireDate = new DateTime(2020, 3, 15),
                Status = EmployementStatus.Active
            };
            Console.WriteLine(emp.GetYearsWorked());
            emp.HireDate = null;
            Console.WriteLine(emp.GetYearsWorked());
            Console.WriteLine(emp);
            Console.ReadKey();
        }
    }
}
