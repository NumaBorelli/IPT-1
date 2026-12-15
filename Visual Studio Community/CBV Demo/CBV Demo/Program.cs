using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Speicherlabor_Call_by_ValueCall_by_Reference
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int wert = 10;
            Erhoehen(wert);
            wert = PlusFuenf(wert);
            Erhoehen(ref wert);
            Console.WriteLine(wert);
        }

        static void Erhoehen(int x)
        {
            x += 5;
        }
        static void Erhoehen(ref int x)
        {
            x += 5;
        }
        static int PlusFuenf(int x)
        {
            return x + 5;
        }
    }
}