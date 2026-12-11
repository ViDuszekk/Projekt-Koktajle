namespace KoktajleAutomat;

public abstract class DodatekDecorator : IKoktajl
{
    protected readonly IKoktajl koktajl;

    protected DodatekDecorator(IKoktajl koktajl)
    {
        this.koktajl = koktajl ?? throw new ArgumentNullException(nameof(koktajl));
    }

    protected abstract string NazwaDodatku { get; }
    protected abstract decimal CenaDodatku { get; }
    protected abstract Skladnik SkladnikDodatku { get; }

    public string Rodzaj => koktajl.Rodzaj;
    public string Opis => $"{koktajl.Opis} + {NazwaDodatku}";
    public decimal Cena => koktajl.Cena + CenaDodatku;

    public List<Skladnik> PobierzSkladniki()
    {
        var skladniki = koktajl.PobierzSkladniki();
        skladniki.Add(SkladnikDodatku);
        return skladniki;
    }

    public List<string> PobierzDodatki()
    {
        var dodatki = koktajl.PobierzDodatki();
        dodatki.Add(NazwaDodatku);
        return dodatki;
    }
}
