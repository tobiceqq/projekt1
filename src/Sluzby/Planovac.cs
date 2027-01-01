// Autor projektu: Tobiáš Bíreš

public class Planovac
{
    readonly Konfigurace k;

    public Planovac(Konfigurace konfigurace) { k = konfigurace; }

    public void Hledej(Action<Rozpis> nalezeno, CancellationToken stop)
    {
        if (Diagnostika.Problemy(k).Any()) return;
        using var brana = new ManualResetEventSlim(true);
        var rozpis = new Rozpis(k.Dni, k.Lekari.Length);
        Projdi(rozpis, 0, k.Dni, nalezeno, brana, stop);
    }

    internal void Projdi(Rozpis rozpis, int od, int konec, Action<Rozpis> nalezeno,
        ManualResetEventSlim brana, CancellationToken stop)
    {
        // Kazdy den zkusime vsechny denni tymy a k nim vsechny nocni.
        brana.Wait(stop);
        if (od == konec)
        {
            nalezeno(rozpis);
            return;
        }

        foreach (int[] denni in Tymy(rozpis, od, Smena.Denni, brana, stop))
        {
            foreach (int i in denni) rozpis.Nastav(od, i, Smena.Denni);
            foreach (int[] nocni in Tymy(rozpis, od, Smena.Nocni, brana, stop))
            {
                foreach (int i in nocni) rozpis.Nastav(od, i, Smena.Nocni);
                if (Pravidla.SplnitelnaMinima(k, rozpis, od))
                    Projdi(rozpis, od + 1, konec, nalezeno, brana, stop);
                foreach (int i in nocni) rozpis.Nastav(od, i, Smena.Volno);
            }
            foreach (int i in denni) rozpis.Nastav(od, i, Smena.Volno);
        }
    }

    IEnumerable<int[]> Tymy(Rozpis rozpis, int den, Smena smena,
        ManualResetEventSlim brana, CancellationToken stop)
    {
        bool noc = smena == Smena.Nocni;
        var potreba = k.Potreba(den + 1, noc);
        var dostupni = new List<int>();
        for (int i = 0; i < k.Lekari.Length; i++)
            if (Pravidla.MuzeSlouzit(k, rozpis, den, i, smena)) dostupni.Add(i);

        // Preference meni jen poradi zkousenych tymu.
        string typ = noc ? "N" : "D";
        var poradi = dostupni.OrderByDescending(i => k.Lekari[i].Preferuje == typ)
                             .ThenBy(i => rozpis.Pocty[i]).ToArray();

        int[] tym = new int[potreba.Pocet];
        foreach (var skupina in Kombinace(poradi, tym, 0, 0))
        {
            brana.Wait(stop);
            if (Pravidla.PlatnyTym(k, den, skupina, potreba)) yield return skupina;
        }
    }

    // Dalsiho lekare vybirame az za predchozim. AB a BA jsou stejny tym.
    static IEnumerable<int[]> Kombinace(int[] lide, int[] tym, int od, int pozice)
    {
        if (pozice == tym.Length)
        {
            yield return tym;
            yield break;
        }
        int chybi = tym.Length - pozice;
        for (int i = od; i <= lide.Length - chybi; i++)
        {
            tym[pozice] = lide[i];
            foreach (var hotovy in Kombinace(lide, tym, i + 1, pozice + 1))
                yield return hotovy;
        }
    }
}