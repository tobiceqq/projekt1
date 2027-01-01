// Autor projektu: Tobiáš Bíreš

public static class Diagnostika
{
    static List<string> Dostupni(Konfigurace k, int den, Smena smena, string? obor = null)
    {
        var jmena = new List<string>();
        foreach (var lekar in k.Lekari)
        {
            if (lekar.MaxSmen == 0 || !Pravidla.JeDostupny(lekar, den, smena)) continue;
            if (obor != null && !lekar.Kvalifikace.Contains(obor)) continue;
            jmena.Add(lekar.Jmeno);
        }
        return jmena;
    }

    // Stejnou kontrolu pouzijeme pro nedostatek lidi i pro dny bez rezervy.
    static List<string> Zkontroluj(Konfigurace k, bool rezerva)
    {
        var zpravy = new List<string>();
        int celkem = 0;
        for (int d = 0; d < k.Dni; d++)
        {
            string datum = k.Zacatek.AddDays(d).ToString("dd.MM.yyyy");
            var nutni = new HashSet<string>();
            var vsichni = new HashSet<string>();
            int mist = 0;
            foreach (var smena in new[] { Smena.Denni, Smena.Nocni })
            {
                var potreba = k.Potreba(d + 1, smena == Smena.Nocni);
                if (potreba.Pocet == 0) continue;
                mist += potreba.Pocet;
                var lide = Dostupni(k, d, smena);
                vsichni.UnionWith(lide);
                if (lide.Count == potreba.Pocet) nutni.UnionWith(lide);
                if (!rezerva && lide.Count < potreba.Pocet)
                    zpravy.Add($"{datum} {smena} – chybí {potreba.Pocet - lide.Count} lidí. Zkontroluj dostupnost.");

                foreach (var (obor, minimum) in potreba.Kvalifikace)
                {
                    var odbornici = Dostupni(k, d, smena, obor);
                    if (odbornici.Count == minimum) nutni.UnionWith(odbornici);
                    if (!rezerva && odbornici.Count < minimum)
                        zpravy.Add($"{datum} {smena} – doplň kvalifikaci {obor}, chybí: {minimum - odbornici.Count}.");
                }
            }

            celkem += mist;
            if (vsichni.Count == mist) nutni.UnionWith(vsichni);
            if (rezerva && nutni.Count > 0)
                zpravy.Add($"{datum} bez náhrady: {string.Join(", ", nutni)}");
            if (!rezerva && vsichni.Count < mist)
                zpravy.Add($"{datum} – potřeba: {mist}, k dispozici: {vsichni.Count}. Zajisti posilu, chybí: {mist - vsichni.Count}.");
        }
        if (rezerva) return zpravy;
        if (k.Lekari.Sum(l => (long)l.MinSmen) > celkem)
            zpravy.Add("Součet minim je vyšší než počet míst. Sniž minimální počty směn.");
        if (k.Lekari.Sum(l => Math.Min(l.MaxSmen, k.Dni)) < celkem)
            zpravy.Add("Součet kapacit nestačí. Přidej lékaře nebo uprav maxima směn.");
        return zpravy;
    }

    public static IEnumerable<string> Problemy(Konfigurace k) => Zkontroluj(k, false);
    public static IEnumerable<string> KritickeDny(Konfigurace k) => Zkontroluj(k, true);
}