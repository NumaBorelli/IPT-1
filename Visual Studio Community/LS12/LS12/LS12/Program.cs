using System;

namespace LS12
{
    internal class Program
    {
        // Campus-Kontrollzentrum 2.0 - CR-001: Kapazität im Betrieb ändern (Menüpunkt 4)
        static void Main(string[] args)
        {
            int kapazitaet = 12;
            int anwesend = 0;
            bool laeuft = true;

            while (laeuft)
            {
                // Menü und Status anzeigen
                Console.WriteLine();
                Console.WriteLine("=== Campus-Kontrollzentrum 2.0 ===");
                Console.WriteLine("Anwesend: " + anwesend + " / Kapazität: " + kapazitaet + " / frei: " + (kapazitaet - anwesend));
                Console.WriteLine("1 = Einlass");
                Console.WriteLine("2 = Ausgang");
                Console.WriteLine("3 = Status");
                Console.WriteLine("4 = Kapazität ändern");
                Console.WriteLine("0 = Ende");
                Console.Write("Auswahl: ");

                int auswahl;
                if (!int.TryParse(Console.ReadLine(), out auswahl))
                {
                    auswahl = -1; // keine ganze Zahl -> ungültige Auswahl
                }

                if (auswahl == 1)
                {
                    // Einlass - nutzt die AKTUELLE Kapazität
                    Console.Write("Gruppengrösse Einlass: ");
                    int gruppe;
                    if (int.TryParse(Console.ReadLine(), out gruppe) && gruppe > 0 && gruppe <= kapazitaet - anwesend)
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
                    // Ausgang - unverändert
                    Console.Write("Gruppengrösse Ausgang: ");
                    int gruppe;
                    if (int.TryParse(Console.ReadLine(), out gruppe) && gruppe > 0 && gruppe <= anwesend)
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
                    // Status - nutzt die AKTUELLE Kapazität
                    Console.WriteLine("Status: anwesend " + anwesend + ", Kapazität " + kapazitaet + ", frei " + (kapazitaet - anwesend));
                }
                else if (auswahl == 4)
                {
                    // NEU (CR-001): Kapazität ändern, erlaubt 1-12 und mindestens anwesend
                    Console.Write("Neue Kapazität (1-12): ");
                    int neu;
                    if (int.TryParse(Console.ReadLine(), out neu) && neu >= 1 && neu <= 12 && neu >= anwesend)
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
    }
}
