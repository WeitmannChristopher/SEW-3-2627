namespace Paketdienst;

public class Tour
{
    private List<Sendung> sendungen = new List<Sendung>();

    public string Bezeichnung { get; }
    public int MaxSendungen { get; }

    public Tour(string bezeichnung, int maxSendungen)
    {
        Bezeichnung = bezeichnung;
        MaxSendungen = maxSendungen;
    }

    public IReadOnlyList<Sendung> Sendungen
    {
        get { return sendungen.AsReadOnly(); }
    }

    public bool Einladen(Sendung sendung)
    {
        if (sendung == null || sendung.IstZugeteilt || sendungen.Count >= MaxSendungen)
        {
            return false;
        }
        sendungen.Add(sendung);
        sendung.Tour = this;
        return true;
    }

    public bool Zustellen(Sendung sendung)
    {
        if (sendung == null || sendung.Tour != this)
        {
            return false;
        }
        sendungen.Remove(sendung);
        sendung.Tour = null;
        return true;
    }

    public decimal BerechneGesamtporto()
    {
        decimal gesamtporto = 0;
        foreach (Sendung sendung in sendungen)
        {
            gesamtporto += sendung.BerechnePorto();
        }
        return gesamtporto;
    }
}
