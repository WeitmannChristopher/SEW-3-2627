namespace Hotelmanagement;

public interface IVerrechenbar
{
    string Bezeichnung { get; }
    decimal BerechneBetrag();
}
