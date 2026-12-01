using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methodenlabor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Parameter
            ZeigeTitel("Campus Block 5");
            ZeigeTitel("Methodenlabor");
            EtikettDrucken("Schraube", 101);
            EtikettDrucken("Mutter", 202);

            // void vs. return
            ZeigeSumme(4, 7);
            int summe = Addieren(4, 7);
            int doppelt = summe * 2;
            Console.WriteLine("Addieren(4, 7) = " + summe + ", verdoppelt = " + doppelt);

            // lokale Variablen (F11 / Shift+F11)
            int wert = 5;
            int ergebnis = Berechnen(wert);
            Console.WriteLine("Berechnen(" + wert + ") = " + ergebnis);
            // resultat gibt's hier nicht, nur in Berechnen

            // Labor
            MenueAnzeigen();

            EtikettDrucken("Kabel", 7);

            Console.Write("Menge eingeben: ");
            int menge = ZahlEinlesen();
            if (IstMengeGueltig(menge))
            {
                decimal total = PreisBerechnen(2.50m, menge);
                Console.WriteLine("Preis für " + menge + " Stück: " + total);
            }
            else
            {
                Console.WriteLine("Ungültige Menge.");
            }

            // Tests
            Console.WriteLine();
            Console.WriteLine("Test PreisBerechnen(2.50m, 3) = " + PreisBerechnen(2.50m, 3) + " (soll 7.50)");
            Console.WriteLine("Test IstMengeGueltig(0) = " + IstMengeGueltig(0) + " (soll False)");
            Console.WriteLine("Test IstMengeGueltig(1) = " + IstMengeGueltig(1) + " (soll True)");
        }

        static void ZeigeTitel(string titel)
        {
            Console.WriteLine("=== " + titel + " ===");
        }

        static void EtikettDrucken(string artikel, int nummer)
        {
            Console.WriteLine("Artikel: " + artikel + " | Nr. " + nummer);
        }

        static void ZeigeSumme(int a, int b)
        {
            Console.WriteLine("Summe: " + (a + b));
        }

        static int Addieren(int a, int b)
        {
            return a + b;
        }

        static int Berechnen(int zahl)
        {
            int resultat = zahl * 2;
            return resultat;
        }

        static void MenueAnzeigen()
        {
            Console.WriteLine();
            Console.WriteLine("=== Menü ===");
            Console.WriteLine("1 = Etikett drucken");
            Console.WriteLine("2 = Preis berechnen");
            Console.WriteLine("0 = Ende");
        }

        // fragt nach, bis eine Zahl kommt
        static int ZahlEinlesen()
        {
            int zahl;
            while (!int.TryParse(Console.ReadLine(), out zahl))
            {
                Console.Write("Ungültig. Bitte eine ganze Zahl eingeben: ");
            }
            return zahl;
        }

        static decimal PreisBerechnen(decimal preis, int menge)
        {
            return preis * menge;
        }

        static bool IstMengeGueltig(int menge)
        {
            return menge > 0;
        }
    }
}
