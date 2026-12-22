namespace Hotelmanagement;

public class Gast
{
    public string Name { get; }
    public bool IstStammgast { get; }

    public Gast(string name, bool istStammgast)
    {
        Name = name;
        IstStammgast = istStammgast;
    }
}
