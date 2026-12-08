namespace Paketdienst;

public class Einschreiben : Sendung
{
    public const decimal Einschreibgebuehr = 3.10m;

    public bool Eigenhaendig { get; }

    public Einschreiben(string sendungsNr, decimal grundgebuehr, Adresse ziel, bool eigenhaendig)
        : base(sendungsNr, grundgebuehr, ziel)
    {
        Eigenhaendig = eigenhaendig;
    }

    public override decimal BerechnePorto()
    {
        return Grundgebuehr * Ziel.Zone + Einschreibgebuehr;
    }

    public override string GetEtikett()
    {
        string etikett = base.GetEtikett() + " | EINSCHREIBEN";
        if (Eigenhaendig)
        {
            etikett += " eigenhändig";
        }
        return etikett;
    }
}
