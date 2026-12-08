namespace Paketdienst;

public class Paket : Sendung
{
    public const decimal PreisProKg = 0.50m;
    public const decimal Sperrgutzuschlag = 10m;

    public decimal GewichtKg { get; }

    public Paket(string sendungsNr, decimal grundgebuehr, Adresse ziel, decimal gewichtKg)
        : base(sendungsNr, grundgebuehr, ziel)
    {
        GewichtKg = gewichtKg;
    }

    public override decimal BerechnePorto()
    {
        decimal porto = (Grundgebuehr + PreisProKg * GewichtKg) * Ziel.Zone;
        if (GewichtKg >= 20)
        {
            porto += Sperrgutzuschlag;
        }
        return porto;
    }

    // Hinweis: GetEtikett() soll beim Paket NICHT überschrieben werden.
    // Ohne BerechnePorto() zu überschreiben, würde Paket nicht kompilieren:
    // Eine konkrete Klasse muss die abstrakten Methoden der Basisklasse implementieren.
    // GetEtikett() ist nur virtuell und hat bereits eine Implementierung in Sendung.
    // Diese Implementierung wird von Paket geerbt und kann direkt verwendet werden.

}
