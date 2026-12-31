using System.Text.Json;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string cesta = args.Length > 0 ? args[0] : "config/config.json";

            if (!File.Exists(cesta) && !Path.IsPathRooted(cesta))
            {
                cesta = Path.Combine(AppContext.BaseDirectory, cesta);
            }

            Konfigurace konfigurace = SpravceKonfigurace.Nacti(cesta);

            Console.WriteLine("=== PLÁNOVÁNÍ SMĚN ===");
            Console.WriteLine();
            Console.WriteLine($"Nemocnice: {konfigurace.Nemocnice}");
            Console.WriteLine($"Začátek plánování: {konfigurace.Zacatek:dd.MM.yyyy}");
            Console.WriteLine($"Počet dní: {konfigurace.Dni}");
            Console.WriteLine($"Počet lékařů: {konfigurace.Lekari.Length}");
            Console.WriteLine($"Režim: {konfigurace.Rezim}");
            Console.WriteLine();

            Console.WriteLine("Pro spuštění výpočtu stiskněte ENTER.");
            Console.ReadLine();

            using var stop = new CancellationTokenSource();

            if (konfigurace.Rezim == "TIMEOUT")
            {
                stop.CancelAfter(TimeSpan.FromSeconds(konfigurace.Sekundy));
            }

            long pocetReseni = 0;

            Planovac planovac = new Planovac(konfigurace);

            planovac.Hledej(rozpis =>
            {
                pocetReseni++;

                // Vypiseme pouze prvnich 10 rozpisu
                if (pocetReseni <= 10)
                {
                    Console.WriteLine($"\nRozpis {pocetReseni}");

                    for (int den = 0; den < konfigurace.Dni; den++)
                    {
                        string denni = ZiskejLekare(konfigurace, rozpis, den, Smena.Denni);
                        string nocni = ZiskejLekare(konfigurace, rozpis, den, Smena.Nocni);

                        Console.WriteLine($"{konfigurace.Zacatek.AddDays(den):dd.MM.} " +
                                          $"Denní: {denni} | Noční: {nocni}");
                    }
                }

                if (konfigurace.Rezim == "LIMIT" && pocetReseni >= konfigurace.Limit)
                {
                    stop.Cancel();
                }

            }, stop.Token);

            Console.WriteLine();
            Console.WriteLine($"Celkový počet nalezených rozpisů: {pocetReseni}");

            if (pocetReseni > 10)
            {
                Console.WriteLine("Zobrazeno pouze prvních 10 rozpisů.");
            }

            if (stop.IsCancellationRequested)
            {
                Console.WriteLine("Výpočet byl ukončen po dosažení limitu.");
            }
            else if (pocetReseni == 0)
            {
                Console.WriteLine("Pro zadané podmínky neexistuje žádný rozpis.");
            }
            else
            {
                Console.WriteLine("Výpočet dokončen.");
            }
        }
        catch (JsonException chyba)
        {
            Console.WriteLine($"Chyba v JSON souboru na řádku {chyba.LineNumber + 1}.");
            Console.WriteLine(chyba.Message);
            Environment.ExitCode = 2;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Konfigurační soubor nebyl nalezen.");
            Environment.ExitCode = 1;
        }
        catch (InvalidDataException chyba)
        {
            Console.WriteLine($"Neplatná konfigurace: {chyba.Message}");
            Environment.ExitCode = 1;
        }
        catch (Exception chyba) when (chyba is IOException
                                     or UnauthorizedAccessException
                                     or ArgumentException
                                     or OverflowException
                                     or NotSupportedException)
        {
            Console.WriteLine($"Chyba: {chyba.Message}");
            Environment.ExitCode = 1;
        }
    }

    private static string ZiskejLekare(Konfigurace konfigurace, Rozpis rozpis,
                                       int den, Smena smena)
    {
        List<string> jmena = new List<string>();

        for (int i = 0; i < konfigurace.Lekari.Length; i++)
        {
            if (rozpis.Sluzby[den, i] == smena)
            {
                jmena.Add(konfigurace.Lekari[i].Jmeno);
            }
        }

        return string.Join(", ", jmena);
    }
}