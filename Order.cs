using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
        internal class Order
        {
            public int Id { get; set; }
            public decimal Total { get; set; }
            public override string ToString()
            {
                return ($"({Id}, {Total})");
            }
        }
    }

