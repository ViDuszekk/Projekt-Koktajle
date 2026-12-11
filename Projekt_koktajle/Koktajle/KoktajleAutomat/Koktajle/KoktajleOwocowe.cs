namespace KoktajleAutomat;

public class KoktajlTruskawkowy : KoktajlBazowy
{
    public override string Rodzaj => "Truskawkowy";
    public override decimal Cena => 12.00m;

    public override List<Skladnik> PobierzSkladniki() => new()
    {
        new Skladnik("Truskawki", 150, "g"),
        new Skladnik("Mleko", 200, "ml")
    };
}

public class KoktajlBananowy : KoktajlBazowy
{
    public override string Rodzaj => "Bananowy";
    public override decimal Cena => 11.00m;

    public override List<Skladnik> PobierzSkladniki() => new()
    {
        new Skladnik("Banany", 150, "g"),
        new Skladnik("Mleko", 200, "ml")
    };
}

public class KoktajlMangowy : KoktajlBazowy
{
    public override string Rodzaj => "Mangowy";
    public override decimal Cena => 14.00m;

    public override List<Skladnik> PobierzSkladniki() => new()
    {
        new Skladnik("Mango", 150, "g"),
        new Skladnik("Jogurt naturalny", 200, "ml")
    };
}
