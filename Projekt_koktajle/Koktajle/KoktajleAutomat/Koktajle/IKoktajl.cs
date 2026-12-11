namespace KoktajleAutomat;

public interface IKoktajl
{
    /// <summary>Rodzaj koktajlu bazowego (np. "Truskawkowy").</summary>
    string Rodzaj { get; }

    /// <summary>Pełny opis razem z dodatkami.</summary>
    string Opis { get; }

    decimal Cena { get; }

    List<Skladnik> PobierzSkladniki();

    List<string> PobierzDodatki();
}
