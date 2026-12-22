namespace Hotelmanagement;

public abstract class Zimmer
{
    private List<Buchung> buchungen = new List<Buchung>();

    public int Nummer { get; }
    protected decimal Grundpreis { get; }

    public IReadOnlyList<Buchung> Buchungen
    {
        get { return buchungen.AsReadOnly(); }
    }

    protected Zimmer(int nummer, decimal grundpreis)
    {
        Nummer = nummer;
        Grundpreis = grundpreis;
    }

    public abstract int MaxPersonen { get; }

    public abstract decimal BerechneNachtpreis(int personen);

    public virtual string GetBeschreibung()
    {
        return $"Zimmer {Nummer} (max. {MaxPersonen} Pers.)";
    }

    // Jede konkrete Unterklasse muss MaxPersonen überschreiben.
    // GetBeschreibung() verwendet zur Laufzeit den Wert des tatsächlichen Objekts,
    // z. B. 1 beim Einzelzimmer oder 6 bei einer Suite mit 3 Räumen.

    public bool IstFrei(DateTime anreise, int naechte)
    {
        if (naechte <= 0)
        {
            return false;
        }

        DateTime abreise = anreise.AddDays(naechte);
        foreach (Buchung buchung in buchungen)
        {
            if (anreise < buchung.Abreise && buchung.Anreise < abreise)
            {
                return false;
            }
        }
        return true;
    }

    public Buchung? Buchen(Gast gast, DateTime anreise, int naechte, int personen)
    {
        if (gast == null)
        {
            throw new ArgumentNullException(nameof(gast));
        }
        if (personen <= 0 || personen > MaxPersonen || !IstFrei(anreise, naechte))
        {
            return null;
        }

        Buchung buchung = new Buchung(gast, this, anreise, naechte, personen);
        buchungen.Add(buchung);
        return buchung;
    }

    public bool Stornieren(Buchung buchung)
    {
        // Eine Buchung gehört laut Kardinalität immer zu genau einem Zimmer.
        // Beim Stornieren wird nur die Reservierung aus der Liste entfernt.
        // Der Zimmerverweis bleibt für die Daten der Buchung und ihre Berechnung erhalten.
        return buchungen.Remove(buchung);
    }
}
