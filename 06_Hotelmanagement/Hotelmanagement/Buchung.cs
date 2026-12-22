namespace Hotelmanagement;

public class Buchung : IVerrechenbar
{
    private Gast gast;
    private Zimmer zimmer;

    public DateTime Anreise { get; }
    public int Naechte { get; }
    public int Personen { get; }

    public DateTime Abreise
    {
        get { return Anreise.AddDays(Naechte); }
    }

    public Gast Gast
    {
        get { return gast; }
    }

    public Zimmer Zimmer
    {
        get { return zimmer; }
    }

    public Buchung(Gast gast, Zimmer zimmer, DateTime anreise, int naechte, int personen)
    {
        if (gast == null)
        {
            throw new ArgumentNullException(nameof(gast));
        }
        if (zimmer == null)
        {
            throw new ArgumentNullException(nameof(zimmer));
        }
        this.gast = gast;
        this.zimmer = zimmer;

        Anreise = anreise;
        Naechte = naechte;
        Personen = personen;
    }

    public string Bezeichnung
    {
        get { return $"{Naechte} Nächte, Zimmer {Zimmer.Nummer}"; }
    }

    public decimal BerechneBetrag()
    {
        decimal betrag = Naechte * Zimmer.BerechneNachtpreis(Personen);
        if (Naechte >= 7)
        {
            betrag *= 0.90m;
        }
        return betrag;
    }
}
