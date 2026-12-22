using System.Globalization;
using Hotelmanagement;

// Testprogramm für B1 bis B4.
// Die erwartete Ausgabe steht jeweils im Kommentar.

CultureInfo.CurrentCulture = new CultureInfo("de-AT");

Console.WriteLine("Testprogramm Hotelmanagement");

// ----- B1 -----
Zimmer z1 = new Einzelzimmer(101, 70m);
Zimmer z2 = new Doppelzimmer(205, 110m, true);
Zimmer z3 = new Suite(301, 150m, 3);
Console.WriteLine(z1.GetBeschreibung());               // Zimmer 101 (max. 1 Pers.)
Console.WriteLine(z3.GetBeschreibung());
        // Zimmer 301 (max. 6 Pers.) | SUITE mit 3 Räumen
Console.WriteLine($"{z2.BerechneNachtpreis(2):F2}");   // 110,00
Console.WriteLine($"{z2.BerechneNachtpreis(3):F2}");   // 135,00
Console.WriteLine($"{z3.BerechneNachtpreis(4):F2}");   // 270,00

// ----- B2 -----
Gast anna = new Gast("Anna Berger", true);
Gast ben = new Gast("Ben Hofer", false);
DateTime tag = new DateTime(2027, 2, 1);
Buchung? b1 = z2.Buchen(anna, tag, 3, 3);
Buchung? b2 = z2.Buchen(ben, tag.AddDays(2), 2, 2);
Buchung? b3 = z2.Buchen(ben, tag.AddDays(3), 7, 2);
Buchung? b4 = z1.Buchen(ben, tag, 1, 2);
Console.WriteLine(b1 != null);                         // True
Console.WriteLine(b2 != null);                         // False
Console.WriteLine(b3 != null);                         // True
Console.WriteLine(b4 != null);                         // False
Console.WriteLine(z2.Buchungen.Count);                 // 2
Console.WriteLine(b1!.Zimmer == z2);                   // True
Console.WriteLine(z2.Stornieren(b3!));                 // True
Console.WriteLine(z2.Stornieren(b3!));                 // False
Console.WriteLine(z2.Buchungen.Count);                 // 1

// ----- B3 -----
Console.WriteLine($"{b1!.BerechneBetrag():F2}");       // 405,00
Console.WriteLine($"{b3!.BerechneBetrag():F2}");       // 693,00
Rechnung r = new Rechnung(anna);
Console.WriteLine(r.Hinzufuegen(b1!));                 // True
Console.WriteLine(r.Hinzufuegen(b1!));                 // False
r.Hinzufuegen(new Konsumation("Mineralwasser", 4, 3.50m));
foreach (IVerrechenbar p in r.Positionen)
    Console.WriteLine(p.Bezeichnung);
        // 3 Nächte, Zimmer 205 / 4 x Mineralwasser
Console.WriteLine($"{r.BerechneSumme():F2}");          // 398,05

// ----- B4 -----
r.Hinzufuegen(new Fahrradverleih(3));
r.Hinzufuegen(new Fahrradverleih(8));
Console.WriteLine($"{r.BerechneSumme():F2}");          // 443,65
