namespace KoktajleAutomat;

// Wzorzec Decorator – KONKRETNE DEKORATORY (dodatki do koktajli)

public class DodatekMiod : DodatekDecorator
{
    public DodatekMiod(IKoktajl koktajl) : base(koktajl) { }

    protected override string NazwaDodatku => "Miód";
    protected override decimal CenaDodatku => 1.50m;
    protected override Skladnik SkladnikDodatku => new("Miód", 20, "g");
}

public class DodatekBorowki : DodatekDecorator
{
    public DodatekBorowki(IKoktajl koktajl) : base(koktajl) { }

    protected override string NazwaDodatku => "Borówki";
    protected override decimal CenaDodatku => 3.00m;
    protected override Skladnik SkladnikDodatku => new("Borówki", 50, "g");
}

// TODO: DodatekMieta, DodatekLod 
