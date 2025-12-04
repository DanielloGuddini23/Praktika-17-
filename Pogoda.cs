using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    struct Pogoda
    {
        public string City;
        public double? Temperature;

        public override string ToString()
        {
            string D = Temperature == null ? "Нет данных" : Temperature.ToString();
            return ($"{City}: {D}");
        }
    }
}
