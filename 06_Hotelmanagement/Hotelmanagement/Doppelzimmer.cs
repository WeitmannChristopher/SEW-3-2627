namespace Hotelmanagement;

public class Doppelzimmer : Zimmer
{
    public bool HatZustellbett { get; }

    public Doppelzimmer(int nummer, decimal grundpreis, bool hatZustellbett) : base(nummer, grundpreis)
    {
        HatZustellbett = hatZustellbett;
    }

    public override int MaxPersonen
    {
        get
        {
            if (HatZustellbett)
            {
                return 3;
            }
            return 2;
        }
    }

    public override decimal BerechneNachtpreis(int personen)
    {
        if (personen == 3)
        {
            return Grundpreis + 25m;
        }
        return Grundpreis;
    }
}
