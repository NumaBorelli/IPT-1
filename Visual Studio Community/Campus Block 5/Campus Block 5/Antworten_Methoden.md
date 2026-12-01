# Methoden – Antworten

## 1. Methodenkopf und Methodenrumpf

`static int Addieren(int a, int b) { return a + b; }`

| Teil | Im Beispiel |
|---|---|
| Modifizierer | `static` |
| Rückgabetyp | `int` |
| Name | `Addieren` |
| Parameterliste | `(int a, int b)` |
| Rumpf | `{ return a + b; }` |

Methodenkopf = `static int Addieren(int a, int b)`, Methodenrumpf = `{ ... }`.

Aufruf `Addieren(2, 3)`: Argument `2` → Parameter `a`, Argument `3` → Parameter `b`. Ergebnis 5.

- **Parameter** = Platzhalter-Variable in der Methodendefinition (`a`, `b`).
- **Argument** = konkreter Wert beim Aufruf (`2`, `3`).

## 2. Parameter – erwartete Ausgaben

| Aufruf | Ausgabe |
|---|---|
| `ZeigeTitel("Campus Block 5")` | `=== Campus Block 5 ===` |
| `ZeigeTitel("Methodenlabor")` | `=== Methodenlabor ===` |
| `EtikettDrucken("Schraube", 101)` | `Artikel: Schraube \| Nr. 101` |
| `EtikettDrucken("Mutter", 202)` | `Artikel: Mutter \| Nr. 202` |

## 3. return – Ergebnisse weiterverwenden

- `ZeigeSumme(4, 7)` gibt `Summe: 11` auf der Konsole aus (`void`) – das Ergebnis ist danach weg.
- `int summe = Addieren(4, 7);` liefert 11 zurück, das gespeichert und weiterverwendet werden kann: `summe * 2` = **22**.
- `ZahlEinlesen()` liest mit `int.TryParse` so lange ein, bis eine gültige ganze Zahl kommt, und gibt sie zurück.

## 4. Lokale Variablen und Aufrufreihenfolge

`resultat` ist eine lokale Variable von `Berechnen`. Sie existiert nur innerhalb des Rumpfs dieser Methode und nur während des Aufrufs; danach wird sie freigegeben. `Main` kennt sie deshalb nicht (Compilerfehler „Der Name 'resultat' ist im aktuellen Kontext nicht vorhanden“). Der Wert kommt nur über `return` zurück: `int ergebnis = Berechnen(wert);` → **10**.

Debugger: Haltepunkt auf `int ergebnis = Berechnen(wert);` setzen, **F11** springt in `Berechnen` (zahl = 5, resultat = 10), **Shift+F11** führt die Methode zu Ende aus und kehrt zu `Main` zurück (ergebnis = 10).

## 5. Exit-Ticket

Methodenkopf und Aufruf:

```csharp
static int FreiePlaetze(int anwesend, int kapazitaet)
{
    return kapazitaet - anwesend;
}

int frei = FreiePlaetze(5, 12);   // 7
```

- **void** heisst: Die Methode gibt nichts zurück, sie tut nur etwas (z. B. Ausgabe). Bei **return** mit Rückgabetyp (z. B. `int`, `bool`) liefert die Methode einen Wert an den Aufrufer, der gespeichert und weiterverwendet werden kann.
- Eine **lokale Variable** gilt nur in dem Block `{ }`, in dem sie deklariert wurde, und lebt nur während des Methodenaufrufs. Andere Methoden haben ihren eigenen Bereich und sehen sie nicht – Daten werden über Parameter hinein und über `return` heraus übergeben.
- **Hypothese:** Ein `int` wird als Kopie übergeben (Wertübergabe). Verändert die Methode ihren Parameter, bleibt die Variable beim Aufrufer unverändert. Beispiel: `anwesend = 5`, Methode macht `zahl = zahl + 1` → in `Main` ist `anwesend` weiterhin 5.

## Campus 2.1 – Methoden

| Methode | Variante |
|---|---|
| `MenueAnzeigen(int anwesend, int kapazitaet)` | void, Menüausgabe |
| `StatusAnzeigen(int anwesend, int kapazitaet)` | void mit Parametern |
| `FreiePlaetze(int anwesend, int kapazitaet)` | int-Rückgabe |
| `IstEinlassMoeglich(int gruppe, int anwesend, int kapazitaet)` | bool-Rückgabe |
| `IstAusgangMoeglich(int gruppe, int anwesend)` | bool-Rückgabe |
| `IstKapazitaetGueltig(int neu, int anwesend)` | bool-Rückgabe |
| `ZahlEinlesen(string text)` | int-Rückgabe, gültige Eingabe |

Test bei Kapazität 12: Einlass 5 → 5/12, Einlass 8 abgelehnt → 5/12, Ausgang 2 → 3/12, Kapazität 2 abgelehnt → 3/12.
