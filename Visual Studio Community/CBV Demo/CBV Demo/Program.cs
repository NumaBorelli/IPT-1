using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBV_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int wert = 10;
            Erhoehen(ref wert);
            Console.WriteLine(wert);

            wert = 0;
            Erhoehen(ref wert);
            Console.WriteLine(wert);
        }

        static void Erhoehen(ref int x)
        {
            x += 5;
        }
    }
}
