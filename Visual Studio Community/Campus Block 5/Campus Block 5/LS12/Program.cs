using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LS12
{
    internal class Program
    {
        // Campus 2.1 mit Methoden
        static void Main(string[] args)
        {
            int kapazitaet = 12;
            int anwesend = 0;
            bool laeuft = true;

            while (laeuft)
            {
                MenueAnzeigen(anwesend, kapazitaet);
                int auswahl = ZahlEinlesen("Auswahl: ");

                if (auswahl == 1)
                {
                    int gruppe = ZahlEinlesen("Gruppengrösse Einlass: ");
                    if (IstEinlassMoeglich(gruppe, anwesend, kapazitaet))
                    {
                        anwesend = anwesend + gruppe;
                        Console.WriteLine("Einlass erfolgreich.");
                    }
                    else
                    {
                        Console.WriteLine("Einlass abgelehnt.");
                    }
                }
                else if (auswahl == 2)
                {
                    int gruppe = ZahlEinlesen("Gruppengrösse Ausgang: ");
                    if (IstAusgangMoeglich(gruppe, anwesend))
                    {
                        anwesend = anwesend - gruppe;
                        Console.WriteLine("Ausgang erfolgreich.");
                    }
                    else
                    {
                        Console.WriteLine("Ausgang abgelehnt.");
                    }
                }
                else if (auswahl == 3)
                {
                    StatusAnzeigen(anwesend, kapazitaet);
                }
                else if (auswahl == 4)
                {
                    int neu = ZahlEinlesen("Neue Kapazität (1-12): ");
                    if (IstKapazitaetGueltig(neu, anwesend))
                    {
                        kapazitaet = neu;
                        Console.WriteLine("Kapazität geändert auf " + kapazitaet + ".");
                    }
                    else
                    {
                        Console.WriteLine("Änderung abgelehnt. Kapazität bleibt " + kapazitaet + ".");
                    }
                }
                else if (auswahl == 0)
                {
                    laeuft = false;
                }
                else
                {
                    Console.WriteLine("Ungültige Auswahl.");
                }
            }

            Console.WriteLine("Programm beendet.");
        }

        // Menü zeigen
        static void MenueAnzeigen(int anwesend, int kapazitaet)
        {
            Console.WriteLine();
            Console.WriteLine("=== Campus-Kontrollzentrum 2.1 ===");
            StatusAnzeigen(anwesend, kapazitaet);
            Console.WriteLine("1 = Einlass");
            Console.WriteLine("2 = Ausgang");
            Console.WriteLine("3 = Status");
            Console.WriteLine("4 = Kapazität ändern");
            Console.WriteLine("0 = Ende");
        }

        // Status zeigen
        static void StatusAnzeigen(int anwesend, int kapazitaet)
        {
            Console.WriteLine("Status: " + anwesend + "/" + kapazitaet + ", frei " + FreiePlaetze(anwesend, kapazitaet));
        }

        // freie Plätze
        static int FreiePlaetze(int anwesend, int kapazitaet)
        {
            return kapazitaet - anwesend;
        }

        // Einlass ok?
        static bool IstEinlassMoeglich(int gruppe, int anwesend, int kapazitaet)
        {
            return gruppe > 0 && gruppe <= FreiePlaetze(anwesend, kapazitaet);
        }

        // Ausgang ok?
        static bool IstAusgangMoeglich(int gruppe, int anwesend)
        {
            return gruppe > 0 && gruppe <= anwesend;
        }

        // Kapazität ok? (1-12, nicht unter anwesend)
        static bool IstKapazitaetGueltig(int neu, int anwesend)
        {
            return neu >= 1 && neu <= 12 && neu >= anwesend;
        }

        // fragt nach, bis eine Zahl kommt
        static int ZahlEinlesen(string text)
        {
            int zahl;
            Console.Write(text);
            while (!int.TryParse(Console.ReadLine(), out zahl))
            {
                Console.Write("Bitte eine ganze Zahl eingeben: ");
            }
            return zahl;
        }
    }
}
