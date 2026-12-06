using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Übungen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int wert = 5;
            int ergebnis = wert * 2;
            Console.WriteLine(ergebnis);
            
            static int Berechnen(int wert)
            {
                int ergebnis = wert * 2;
                return ergebnis;
            }
    }
}
