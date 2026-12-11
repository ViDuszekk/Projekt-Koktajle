namespace KoktajleAutomat;

public class PorcjaKoktajlu
{
    public int Id { get; }
    public DateTime Data { get; }
    public string Rodzaj { get; }
    public List<string> Dodatki { get; }
    public decimal Cena { get; }
    public List<Skladnik> Skladniki { get; }

    public PorcjaKoktajlu(int id, DateTime data, string rodzaj, List<string> dodatki,
                          decimal cena, List<Skladnik> skladniki)
    {
        Id = id;
        Data = data;
        Rodzaj = rodzaj;
        Dodatki = dodatki;
        Cena = cena;
        Skladniki = skladniki;
    }

    public static PorcjaKoktajlu UtworzZ(IKoktajl koktajl, int id) =>
        new(id, DateTime.Now, koktajl.Rodzaj, koktajl.PobierzDodatki(),
            koktajl.Cena, koktajl.PobierzSkladniki());

    // TODO: DoLinii() / ZLinii() – zamiana porcji na linię pliku tekstowego i z powrotem

    public override string ToString()
    {
        string dodatki = Dodatki.Count > 0 ? " + " + string.Join(", ", Dodatki) : "";
        return $"#{Id} [{Data:dd.MM.yyyy HH:mm}] {Rodzaj}{dodatki} – {Cena:0.00} zł";
    }
}
