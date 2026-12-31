// Jednovlaknovy zaklad. Kazdy nalezeny rozpis predavame ke zpracovani hned
public class Planovac
{
    readonly Konfigurace k;
    readonly Rozpis rozpis;
    readonly int[] indexy;

    public Planovac(Konfigurace konfigurace)
    {
        k = konfigurace;
        indexy = Enumerable.Range(0, k.Lekari.Length).ToArray();
        rozpis = new Rozpis(k.Dni, k.Lekari.Length);
    }

    public void Hledej(Action<Rozpis> nalezeno, CancellationToken stop)
    {
        // Pokud uz staticka dostupnost nestaci, neni potreba zkouset predchozi dny
        for (int d = 0; d < k.Dni; d++)
        {
            int denni = k.Potreba(d + 1, false).Pocet;
            int nocni = k.Potreba(d + 1, true).Pocet;
            bool Den(Lekar l) => Pravidla.JeDostupny(l, d, Smena.Denni);
            bool Noc(Lekar l) => Pravidla.JeDostupny(l, d, Smena.Nocni);
            if (k.Lekari.Count(Den) < denni || k.Lekari.Count(Noc) < nocni ||
                k.Lekari.Count(l => Den(l) || Noc(l)) < denni + nocni)
                return;
        }
        Generuj(0, Smena.Denni);

        void Generuj(int den, Smena smena)
        {
            if (stop.IsCancellationRequested) return;
            if (den == k.Dni)
            {
                nalezeno(rozpis);
                return;
            }

            bool noc = smena == Smena.Nocni;
            var potreba = k.Potreba(den + 1, noc);
            var dostupni = indexy.Where(i => Pravidla.MuzeSlouzit(k, rozpis, den, i, smena))
                .OrderByDescending(i => k.Lekari[i].Preferuje == (noc ? "N" : "D"))
                .ThenBy(i => rozpis.Pocty[i]).ToArray();
            foreach (var tym in Tymy(dostupni, potreba.Pocet))
            {
                if (stop.IsCancellationRequested) return;
                if (!Pravidla.PlatnyTym(k, den, tym, potreba)) continue;
                foreach (int i in tym) rozpis.Nastav(den, i, smena);
                if (!noc)
                    Generuj(den, Smena.Nocni);
                else if (Pravidla.SplnitelnaMinima(k, rozpis, den))
                    Generuj(den + 1, Smena.Denni);

                foreach (int i in tym) rozpis.Nastav(den, i, Smena.Volno);
                if (stop.IsCancellationRequested) return;
            }
        }
    }

    // Pozice rostou, proto nevytvorime zaroven dvojici AB i BA
    static IEnumerable<int[]> Tymy(int[] dostupni, int pocet)
    {
        if (pocet > dostupni.Length) yield break;
        int[] pozice = Enumerable.Range(0, pocet).ToArray();
        while (true)
        {
            int[] tym = new int[pocet];
            for (int i = 0; i < pocet; i++) tym[i] = dostupni[pozice[i]];
            yield return tym;

            // Posun posledni pozici s volnym mistem a dopln zbytek hned za ni
            int j = pocet - 1;
            while (j >= 0 && pozice[j] == dostupni.Length - pocet + j) j--;
            if (j < 0) yield break;
            pozice[j]++;
            for (int i = j + 1; i < pocet; i++) pozice[i] = pozice[i - 1] + 1;
        }
    }
}
