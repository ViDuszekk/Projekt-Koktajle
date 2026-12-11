namespace KoktajleAutomat;
public class Automat
{
    private readonly List<PorcjaKoktajlu> porcje = new();
    private int nastepneId = 1;

    public IReadOnlyList<PorcjaKoktajlu> Porcje => porcje;

    public PorcjaKoktajlu Przygotuj(IKoktajl koktajl)
    {
        // TODO: sprawdzanie i pobieranie składników z magazynu
        var porcja = PorcjaKoktajlu.UtworzZ(koktajl, nastepneId++);
        porcje.Add(porcja);
        return porcja;
    }

    // TODO: magazyn składników, zapis i odczyt porcji, event WystapilBlad 

}
