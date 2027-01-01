// Autor projektu: Tobiáš Bíreš

using System.Collections.Concurrent;
using System.Diagnostics;

public sealed class SpravceVypoctu : IDisposable
{
    class Pracovnik
    {
        public readonly int Cislo;
        public volatile string Stav = "připraven";
        public long Ulohy;
        public long Reseni;

        public Pracovnik(int cislo) { Cislo = cislo; }

        public string Popis(bool pauza = false)
        {
            string stav = Stav;
            if (pauza && stav != "skončil") stav = "pauza";
            return $"Pracovník {Cislo}: {stav}, převzato {Interlocked.Read(ref Ulohy)}, nalezeno {Interlocked.Read(ref Reseni)}";
        }
    }

    readonly Konfigurace k;
    readonly Planovac planovac;
    readonly Pracovnik[] lide;
    readonly CancellationTokenSource stop = new();
    readonly ManualResetEventSlim brana = new(true);
    readonly BlockingCollection<Rozpis> fronta;
    readonly List<Rozpis> nahled = new();
    readonly object zamek = new();
    readonly Stopwatch cas = new();
    readonly Thread vedouci;
    volatile string? chybaVypoctu;
    readonly Logger log;
    StreamWriter? soubor;
    long pocet;
    volatile bool rucneZastaveno;
    volatile string stav = "Výpočet běží";
    volatile string rozdeleni = "čeká";

    public string Id { get; } = $"{DateTime.Now:yyyyMMdd-HHmmss-fff}-{Guid.NewGuid():N}";
    public string CestaLogu => $"logs/{Id}.log";
    public string CestaCsv => $"vystupy/{Id}.csv";
    public bool Hotovo => !vedouci.IsAlive;
    public long Pocet => Interlocked.Read(ref pocet);
    public string Souhrn => $"{stav} | {cas.Elapsed.TotalSeconds:F3} s | nalezeno: {Pocet}";
    public string StavPracovniku => $"Rozdělení: {rozdeleni}, ve frontě: {fronta.Count}\n" +
        string.Join("\n", lide.Select(p => p.Popis(stav == "Pozastaveno")));

    public SpravceVypoctu(Konfigurace konfigurace)
    {
        SpravceKonfigurace.Over(konfigurace);
        k = konfigurace;
        planovac = new Planovac(k);
        lide = new Pracovnik[k.Pracovnici];
        for (int i = 0; i < lide.Length; i++) lide[i] = new Pracovnik(i + 1);
        fronta = new BlockingCollection<Rozpis>(4 * k.Pracovnici);
        log = new Logger(CestaLogu);
        cas.Start();
        if (k.Rezim == "TIMEOUT") stop.CancelAfter(TimeSpan.FromSeconds(k.Sekundy));
        vedouci = new Thread(Rid);
        vedouci.Start();
    }

    public Rozpis[] Nahled()
    {
        lock (zamek) return nahled.ToArray();
    }

    public void Pauza(bool pozastavit)
    {
        lock (zamek)
        {
            if (stop.IsCancellationRequested || !cas.IsRunning) return;
            if (pozastavit) brana.Reset();
            else brana.Set();
            stav = pozastavit ? "Pozastaveno" : "Výpočet běží";
            Zaloguj(stav);
        }
    }

    public void Zastav()
    {
        if (!stop.IsCancellationRequested) rucneZastaveno = true;
        stop.Cancel();
        vedouci.Join();
    }

    void Chyba(Exception chyba)
    {
        chybaVypoctu = "Chyba výpočtu: " + chyba.Message;
        stav = chybaVypoctu;
        stop.Cancel();
    }

    void Zaloguj(string text)
    {
        try { log.Zapis(text); }
        catch (Exception e) { Chyba(e); }
    }

    void Rozdel()
    {
        rozdeleni = "generuje první den";
        Zaloguj("Zahájeno rozdělování");
        var prazdny = new Rozpis(k.Dni, k.Lekari.Length);
        // Do fronty davame kopii, protoze rekurze puvodni rozpis prepise.
        try
        {
            planovac.Projdi(prazdny, 0, 1, r => fronta.Add(r.Kopie(), stop.Token), brana, stop.Token);
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        catch (Exception e) { Chyba(e); }
        finally
        {
            fronta.CompleteAdding();
            rozdeleni = "ukončeno";
            Zaloguj("Konec rozdělování");
        }
    }

    void Pracuj(Pracovnik p)
    {
        Zaloguj($"Start pracovníka {p.Cislo}");
        p.Stav = "čeká na úlohu";
        try
        {
            foreach (var rozpis in fronta.GetConsumingEnumerable(stop.Token))
            {
                brana.Wait(stop.Token);
                Interlocked.Increment(ref p.Ulohy);
                p.Stav = "počítá";
                planovac.Projdi(rozpis, 1, k.Dni, r => Prijmi(r, p), brana, stop.Token);
                p.Stav = "čeká na úlohu";
            }
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        catch (Exception e) { Chyba(e); }
        finally
        {
            p.Stav = "skončil";
            Zaloguj(p.Popis());
        }
    }

    void Prijmi(Rozpis r, Pracovnik p)
    {
        // Kontrola limitu a prideleni cisla rozpisu musi probehnout spolecne.
        while (!stop.IsCancellationRequested)
        {
            brana.Wait(stop.Token);
            lock (zamek)
            {
                if (!brana.IsSet) continue;
                if (stop.IsCancellationRequested) return;
                if (pocet == long.MaxValue) throw new OverflowException("Přetečení počítadla.");
                long cislo = Interlocked.Increment(ref pocet);
                Interlocked.Increment(ref p.Reseni);
                if (cislo <= 10) nahled.Add(r.Kopie());
                if (soubor != null) Export.Zapis(soubor, k, r, cislo);
                if (k.Rezim == "LIMIT" && cislo == k.Limit) stop.Cancel();
                return;
            }
        }
    }

    void Rid()
    {
        var vlakna = new List<Thread>();
        string? problem = null;
        try
        {
            Zaloguj($"{k.Nemocnice} | {k.Zacatek:yyyy-MM-dd} | dní: {k.Dni} | pracovníků: {k.Pracovnici} | {k.Rezim} | limit {k.Limit} | sekund {k.Sekundy}");
            if (k.UkladatVse) soubor = Export.Otevri(CestaCsv);
            problem = Diagnostika.Problemy(k).FirstOrDefault();
            if (problem != null)
            {
                rozdeleni = "není potřeba";
                foreach (var p in lide) p.Stav = "nespuštěn";
                return;
            }

            foreach (var p in lide)
            {
                var vlakno = new Thread(() => Pracuj(p));
                vlakno.Start();
                vlakna.Add(vlakno);
            }
            var rozdelovac = new Thread(Rozdel);
            rozdelovac.Start();
            vlakna.Add(rozdelovac);
        }
        catch (Exception e) { Chyba(e); }
        finally
        {
            // Soubor zavreme, az kdyz do nej zadny pracovnik nezapisuje.
            foreach (var vlakno in vlakna)
                while (!vlakno.Join(1000)) Zaloguj(Souhrn + "\n" + StavPracovniku);

            try { soubor?.Dispose(); }
            catch (Exception e) { Chyba(e); }
            lock (zamek)
            {
                cas.Stop();
                stav = Vysledek(problem);
                Zaloguj(Souhrn);
            }
        }
    }

    string Vysledek(string? problem)
    {
        if (chybaVypoctu != null) return chybaVypoctu;
        if (problem != null) return "Bez řešení. " + problem;
        if (k.Rezim == "LIMIT" && pocet == k.Limit) return "Dosažen limit rozpisů";
        if (rucneZastaveno) return "Zastaveno";
        if (stop.IsCancellationRequested) return "Čas vypršel";
        if (pocet == 0) return "Bez řešení";
        return "Prohledány všechny možnosti";
    }

    public void Dispose()
    {
        Zastav();
        log.Dispose();
        fronta.Dispose();
        brana.Dispose();
        stop.Dispose();
    }
}