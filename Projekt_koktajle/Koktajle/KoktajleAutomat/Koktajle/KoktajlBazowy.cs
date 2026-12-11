namespace KoktajleAutomat;

/// <summary>
/// Wzorzec Decorator – KONKRETNY KOMPONENT (klasa bazowa).
/// Koktajl owocowy bez żadnych dodatków.
/// </summary>
public abstract class KoktajlBazowy : IKoktajl
{
    public abstract string Rodzaj { get; }
    public abstract decimal Cena { get; }
    public string Opis => Rodzaj;

    public abstract List<Skladnik> PobierzSkladniki();

    public List<string> PobierzDodatki() => new();
}
