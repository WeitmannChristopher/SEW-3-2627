namespace Hotelmanagement;

// Rechnung kennt nur IVerrechenbar. Deshalb kann diese neue Klasse als
// Rechnungsposition verwendet werden, ohne Rechnung dafür zu verändern.
public class Fahrradverleih : IVerrechenbar
{
    public int Stunden { get; }

    public Fahrradverleih(int stunden)
    {
        if (stunden < 0)
        {
            throw new ArgumentException("Stunden dürfen nicht negativ sein.", nameof(stunden));
        }
        Stunden = stunden;
    }

    public string Bezeichnung
    {
        get { return $"Fahrrad, {Stunden} h"; }
    }

    public decimal BerechneBetrag()
    {
        decimal betrag = Stunden * 6m;
        if (betrag > 30m)
        {
            return 30m;
        }
        return betrag;
    }
}
