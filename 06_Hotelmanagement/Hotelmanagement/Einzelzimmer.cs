namespace Hotelmanagement;

public class Einzelzimmer : Zimmer
{
    public Einzelzimmer(int nummer, decimal grundpreis) : base(nummer, grundpreis)
    {
    }

    public override int MaxPersonen
    {
        get { return 1; }
    }

    public override decimal BerechneNachtpreis(int personen)
    {
        return Grundpreis;
    }
}
