namespace Hotelmanagement;

public class Suite : Zimmer
{
    public int AnzahlRaeume { get; }

    public Suite(int nummer, decimal grundpreis, int anzahlRaeume) : base(nummer, grundpreis)
    {
        AnzahlRaeume = anzahlRaeume;
    }

    public override int MaxPersonen
    {
        get { return 2 * AnzahlRaeume; }
    }

    public override decimal BerechneNachtpreis(int personen)
    {
        return Grundpreis + 40m * AnzahlRaeume;
    }

    public override string GetBeschreibung()
    {
        return base.GetBeschreibung() + $" | SUITE mit {AnzahlRaeume} Räumen";
    }
}
