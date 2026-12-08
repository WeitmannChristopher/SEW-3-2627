namespace Paketdienst;

public abstract class Sendung
{
    private Adresse ziel;
    private Tour? tour;

    public string SendungsNr { get; }
    protected decimal Grundgebuehr { get; }

    protected Sendung(string sendungsNr, decimal grundgebuehr, Adresse ziel)
    {
        SendungsNr = sendungsNr;
        Grundgebuehr = grundgebuehr;
        if (ziel == null)
        {
            throw new ArgumentNullException(nameof(ziel));
        }
        this.ziel = ziel;
    }

    public Adresse Ziel
    {
        get { return ziel; }
    }

    public void Umleiten(Adresse neuesZiel)
    {
        if (neuesZiel == null)
        {
            throw new ArgumentNullException(nameof(neuesZiel));
        }
        ziel = neuesZiel;
    }

    public Tour? Tour
    {
        get { return tour; }
        internal set { tour = value; }
    }

    public bool IstZugeteilt => Tour != null;

    public abstract decimal BerechnePorto();

    public virtual string GetEtikett()
    {
        return $"{SendungsNr} | an: {Ziel.Plz} {Ziel.Ort}";
    }
}
