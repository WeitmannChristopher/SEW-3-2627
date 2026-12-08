namespace Paketdienst;

/// <summary>
/// Zieladresse einer Sendung. Die Zone bestimmt das Porto (1 = Österreich, 2 = EU, 3 = Welt).
/// Die Adresse kennt "ihre" Sendungen NICHT (unidirektionale Assoziation).
/// </summary>
public class Adresse
{
    public string Plz { get; }
    public string Ort { get; }
    public int Zone { get; }

    public Adresse(string plz, string ort, int zone)
    {
        Plz = plz;
        Ort = ort;
        Zone = zone;
    }
}
