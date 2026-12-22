namespace Hotelmanagement;

public class Rechnung
{
    private Gast gast;
    private List<IVerrechenbar> positionen = new List<IVerrechenbar>();

    public Gast Gast
    {
        get { return gast; }
    }

    public IReadOnlyList<IVerrechenbar> Positionen
    {
        get { return positionen.AsReadOnly(); }
    }

    public Rechnung(Gast gast)
    {
        if (gast == null)
        {
            throw new ArgumentNullException(nameof(gast));
        }
        this.gast = gast;
    }

    public bool Hinzufuegen(IVerrechenbar position)
    {
        if (position == null || positionen.Contains(position))
        {
            return false;
        }
        positionen.Add(position);
        return true;
    }

    public decimal BerechneSumme()
    {
        decimal summe = 0;
        foreach (IVerrechenbar position in positionen)
        {
            summe += position.BerechneBetrag();
        }
        if (Gast.IstStammgast)
        {
            summe *= 0.95m;
        }
        return summe;
    }
}
