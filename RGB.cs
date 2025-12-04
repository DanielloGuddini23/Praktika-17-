using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
        struct RGB
        {
            public int R, G, B;

            public RGB(int r, int g, int b)
            {
                R = r;
                G = g;
                B = b;
            }

            public override string ToString()
            {
                return ($"RGB({R},{G},{B})");
            }
        }
    }
