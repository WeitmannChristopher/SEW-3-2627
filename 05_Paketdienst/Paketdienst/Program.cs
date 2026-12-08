using System.Globalization;
using Paketdienst;
using VersandLib;

CultureInfo.CurrentCulture = new CultureInfo("de-AT");

var waidhofen = new Adresse("3340", "Waidhofen/Ybbs", 1);
var linz = new Adresse("4020", "Linz", 1);
var muenchen = new Adresse("80331", "München", 2);

Sendung p1 = new Paket("PK-1001", 4.90m, waidhofen, 3m);
Sendung p2 = new Paket("PK-1002", 4.90m, muenchen, 24m);
Sendung e1 = new Einschreiben("ES-2001", 2.40m, linz, true);

// Testprogramm für B1, B2 und B3.
// Die erwartete Ausgabe steht jeweils als Kommentar am Zeilenende.

// --- B1 Vererbung (benötigt auch B2a für Zieladresse und Zone) ---
Console.WriteLine("--- B1 Vererbung ---");
Console.WriteLine(p1.GetEtikett());                                // PK-1001 | an: 3340 Waidhofen/Ybbs
Console.WriteLine(e1.GetEtikett());                                // ES-2001 | an: 4020 Linz | EINSCHREIBEN eigenhändig
Console.WriteLine($"Porto PK-1001: {p1.BerechnePorto():0.00}");    // 6,40
Console.WriteLine($"Porto PK-1002: {p2.BerechnePorto():0.00}");    // 43,80
Console.WriteLine($"Porto ES-2001: {e1.BerechnePorto():0.00}");    // 5,50

// --- B2 Assoziationen ---
Console.WriteLine("--- B2 Assoziationen ---");
var tourA = new Tour("Tour A", 2);
var tourB = new Tour("Tour B", 5);
Console.WriteLine($"Tour A lädt PK-1001: {tourA.Einladen(p1)}");    // True
Console.WriteLine($"Tour A lädt ES-2001: {tourA.Einladen(e1)}");    // True
Console.WriteLine($"Tour A lädt PK-1002: {tourA.Einladen(p2)}");    // False (Tour voll)
Console.WriteLine($"Tour B lädt PK-1001: {tourB.Einladen(p1)}");    // False (bereits zugeteilt)
Console.WriteLine($"Tour B lädt PK-1002: {tourB.Einladen(p2)}");    // True
Console.WriteLine($"PK-1001 ist in: {p1.Tour?.Bezeichnung}");      // Tour A
Console.WriteLine($"Tour A hat {tourA.Sendungen.Count} Sendungen"); // 2
Console.WriteLine($"Gesamtporto Tour A: {tourA.BerechneGesamtporto():0.00}"); // 11,90
e1.Umleiten(muenchen);
Console.WriteLine($"ES-2001 geht jetzt nach: {e1.Ziel.Ort}");      // München
Console.WriteLine($"Gesamtporto Tour A: {tourA.BerechneGesamtporto():0.00}"); // 14,30
try
{
    e1.Umleiten(null!);
}
catch (ArgumentNullException)
{
    Console.WriteLine("Umleiten auf null verhindert");             // Umleiten auf null verhindert
}
Console.WriteLine($"Tour A stellt PK-1001 zu: {tourA.Zustellen(p1)}"); // True
Console.WriteLine($"PK-1001 zugeteilt: {p1.IstZugeteilt}");        // False
Console.WriteLine($"Tour A stellt PK-1002 zu: {tourA.Zustellen(p2)}"); // False (PK-1002 ist in Tour B)
decimal porto = tourB.BerechneGesamtporto();

// --- B3 Klassenbibliothek ---
// VersandLib.dll ist als Verweis eingebunden.
// Beleg berechnet die Umsatzsteuer und formatiert den Euro-Betrag.
Console.WriteLine("--- B3 Klassenbibliothek ---");
Console.WriteLine($"Tour B brutto: {Beleg.Euro(Beleg.MitUst(porto))}"); // 52,56 €

