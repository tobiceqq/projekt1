// Autor projektu: Tobiáš Bíreš

using System.Text;
using System.Text.Json;

public class Program
{
    static string cesta = "config/config.json";
    static Konfigurace? nastaveni;
    static SpravceVypoctu? beh;
    static bool oznameno;
    static volatile bool konec;

    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CancelKeyPress += Prerus;
        Console.WriteLine("=== PLÁNOVÁNÍ SMĚN ===");
        if (args.Length > 0) cesta = args[0];
        else if (!File.Exists(cesta)) cesta = Path.Combine(AppContext.BaseDirectory, cesta);

        try { Nacti(cesta); }
        catch (Exception e) { VypisChybu(e); }
        Menu();
        try
        {
            while (!konec)
            {
                Console.Write("> ");
                string? volba = CtiRadek();
                if (volba == null || volba == "0") break;
                try { Proved(volba); }
                catch (Exception e) { VypisChybu(e); }
            }
        }
        finally { beh?.Dispose(); }
    }

    static void Prerus(object? odesilatel, ConsoleCancelEventArgs e)
    {
        e.Cancel = true;
        konec = true;
    }

    // Dokonceni vypoctu oznamime i behem cekani na klavesnici.
    static string? CtiRadek()
    {
        var vstup = Task.Run(Console.ReadLine);
        while (!vstup.IsCompleted && !konec)
        {
            if (beh != null && beh.Hotovo && !oznameno)
            {
                Console.WriteLine("\n" + beh.Souhrn);
                Console.Write("> ");
                oznameno = true;
            }
            Thread.Sleep(100);
        }
        if (konec) return null;
        return vstup.Result?.Trim();
    }

    static void Proved(string volba)
    {
        if (volba == "" || volba == "?") { Menu(); return; }
        if (volba == "1")
        {
            Console.WriteLine("Cesta nebo název (např. VT2), Enter načte stejný soubor.");
            Console.WriteLine("Úspěšné načtení ukončí původní běh a vymaže náhled.");
            string? nova = CtiRadek()?.Trim('"');
            if (nova == null) konec = true;
            else Nacti(nova == "" ? cesta : nova);
            return;
        }
        if (nastaveni == null)
        {
            Console.WriteLine("Nejdřív načti konfiguraci volbou 1.");
            return;
        }
        if (volba == "9") { Diagnostikuj(nastaveni); return; }
        if (volba == "6" || (volba == "2" && beh == null)) { Spust(nastaveni); return; }
        if (beh == null)
        {
            Console.WriteLine("Výpočet spustíš volbou 2. Pro menu zadej ?");
            return;
        }
        switch (volba)
        {
            case "2": Console.WriteLine("Pro restart zadej 6."); return;
            case "3": Console.WriteLine(beh.StavPracovniku); break;
            case "4": beh.Pauza(true); break;
            case "5": beh.Pauza(false); break;
            case "7": Ukaz(nastaveni, beh, false); return;
            case "8": Ukaz(nastaveni, beh, true); return;
            case "s": beh.Zastav(); break;
            default: Console.WriteLine("Neznámá volba. Pro menu zadej ?"); return;
        }
        Console.WriteLine(beh.Souhrn);
    }

    static void Nacti(string soubor)
    {
        if (!File.Exists(soubor) && Path.GetFileName(soubor) == soubor && !Path.HasExtension(soubor))
            soubor = Path.Combine("config", soubor + ".json");

        // Chybny soubor nesmi zrusit rozpracovany vypocet.
        var k = SpravceKonfigurace.Nacti(soubor);
        beh?.Dispose();
        beh = null;
        nastaveni = k;
        cesta = soubor;
        Console.WriteLine($"Načteno: {cesta}");
        Console.WriteLine($"{k.Nemocnice} | od {k.Zacatek:dd.MM.yyyy} | dní: {k.Dni} | lékařů: {k.Lekari.Length}");
        Console.WriteLine($"Pracovníci: {k.Pracovnici} | režim: {k.Rezim} | ukládat vše: {(k.UkladatVse ? "ano" : "ne")}");
        if (k.Rezim == "LIMIT") Console.WriteLine($"Nejvýše {k.Limit} rozpisů.");
        if (k.Rezim == "TIMEOUT") Console.WriteLine($"Limit {k.Sekundy} s včetně pauzy.");
    }

    static void Spust(Konfigurace k)
    {
        beh?.Dispose();
        beh = null;
        beh = new SpravceVypoctu(k);
        oznameno = false;
        Console.WriteLine($"Spuštěno. Log: {beh.CestaLogu}");
        if (k.UkladatVse) Console.WriteLine($"Průběžný export: {beh.CestaCsv}");
    }

    static void Menu()
    {
        Console.WriteLine();
        Console.WriteLine("1  Načíst JSON       2  Spustit      3  Stav pracovníků");
        Console.WriteLine("4  Pauza             5  Pokračovat   6  Restart");
        Console.WriteLine("7  Prvních 10        8  CSV náhledu  9  Personální rezerva");
        Console.WriteLine("s  Zastavit výpočet  ?  Menu         0  Ukončit program");
    }

    static void VypisChybu(Exception e)
    {
        string zprava = e switch
        {
            JsonException j => $"Chybný JSON u {j.Path} na řádku {j.LineNumber + 1}. {j.Message}",
            FileNotFoundException f => $"Soubor nebyl nalezen: {f.FileName}",
            DirectoryNotFoundException => "Složka neexistuje. Zkontroluj cestu.",
            UnauthorizedAccessException => "Chybí oprávnění ke čtení nebo zápisu.",
            _ => e.Message
        };
        Console.WriteLine($"Chyba: {zprava}");
    }

    static void Ukaz(Konfigurace k, SpravceVypoctu beh, bool ulozit)
    {
        var rozpisy = beh.Nahled();
        if (rozpisy.Length == 0)
        {
            Console.WriteLine("Zatím není co zobrazit ani uložit.");
            return;
        }
        if (ulozit)
        {
            string cesta = $"vystupy/{beh.Id}-nahled-{DateTime.Now:HHmmssfff}.csv";
            using (var soubor = Export.Otevri(cesta))
                for (int i = 0; i < rozpisy.Length; i++)
                    Export.Zapis(soubor, k, rozpisy[i], i + 1);
            Console.WriteLine($"Uloženo {rozpisy.Length} rozpisů do {cesta}");
            return;
        }

        for (int i = 0; i < rozpisy.Length; i++)
        {
            Console.WriteLine($"\nRozpis {i + 1}");
            for (int d = 0; d < k.Dni; d++)
            {
                var den = Export.Tym(k, rozpisy[i], d, Smena.Denni);
                var noc = Export.Tym(k, rozpisy[i], d, Smena.Nocni);
                Console.WriteLine($"{k.Zacatek.AddDays(d):dd.MM.} Denní: {den} | Noční: {noc}");
            }
        }
        Console.WriteLine("Náhled obsahuje nejvýše 10 rozpisů.");
    }

    static void Diagnostikuj(Konfigurace k)
    {
        var chyby = Diagnostika.Problemy(k).ToList();
        if (chyby.Count > 0)
        {
            foreach (var chyba in chyby) Console.WriteLine(chyba);
            return;
        }
        Console.WriteLine("Základní kapacita stačí. Vztahy a návaznost směn ověří až výpočet.");
        var dny = Diagnostika.KritickeDny(k).ToList();
        if (dny.Count == 0) Console.WriteLine("Kontrola počtů a kvalifikací neodhalila kritický den.");
        foreach (var den in dny) Console.WriteLine(den);
    }
}