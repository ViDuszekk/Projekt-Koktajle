using System.Text;

namespace KoktajleAutomat;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== AUTOMAT Z KOKTAJLAMI OWOCOWYMI ===");

        var automat = new Automat();

        // Test wzorca Decorator – dodatki "owijają" koktajl bazowy
        IKoktajl k1 = new DodatekMiod(new KoktajlTruskawkowy());
        IKoktajl k2 = new DodatekBorowki(new DodatekMiod(new KoktajlBananowy()));
        IKoktajl k3 = new KoktajlMangowy();

        foreach (var k in new[] { k1, k2, k3 })
        {
            var porcja = automat.Przygotuj(k);
            Console.WriteLine($"Gotowe: {porcja}");
            Console.WriteLine($"   składniki: {string.Join(", ", porcja.Skladniki)}");
        }

        // TODO: menu, statystyki LINQ 

        Console.WriteLine();
        Console.WriteLine("Naciśnij Enter, aby zakończyć...");
        Console.ReadLine();
    }
}
