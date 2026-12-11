namespace KoktajleAutomat;

public class Skladnik
{
    public string Nazwa { get; }
    public int Ilosc { get; }
    public string Jednostka { get; }

    public Skladnik(string nazwa, int ilosc, string jednostka)
    {
        Nazwa = nazwa;
        Ilosc = ilosc;
        Jednostka = jednostka;
    }

    public override string ToString() => $"{Nazwa} {Ilosc} {Jednostka}";
}
