namespace Hotelmanagement;

public class Konsumation : IVerrechenbar
{
    public string Artikel { get; }
    public int Menge { get; }
    public decimal Einzelpreis { get; }

    public Konsumation(string artikel, int menge, decimal einzelpreis)
    {
        Artikel = artikel;
        Menge = menge;
        Einzelpreis = einzelpreis;
    }

    public string Bezeichnung
    {
        get { return $"{Menge} x {Artikel}"; }
    }

    public decimal BerechneBetrag()
    {
        return Menge * Einzelpreis;
    }
}
