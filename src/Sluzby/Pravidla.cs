// Autor projektu: Tobiáš Bíreš

public static class Pravidla
{
    // V JSON je prvni den 1, v celem vypoctu je prvni index 0
    public static bool JeDostupny(Lekar lekar, int den, Smena smena)
    {
        int cislo = den + 1;
        if (lekar.NedostupneDny.Contains(cislo)) return false;
        if (smena == Smena.Denni) return lekar.MuzeDenni && !lekar.BezDenni.Contains(cislo);
        if (smena == Smena.Nocni) return lekar.MuzeNocni && !lekar.BezNocni.Contains(cislo);
        return false;
    }

    public static bool MuzeSlouzit(Konfigurace k, Rozpis rozpis, int den, int i, Smena smena)
    {
        Lekar lekar = k.Lekari[i];
        if (!JeDostupny(lekar, den, smena) || rozpis.Sluzby[den, i] != Smena.Volno ||
            rozpis.Pocty[i] >= lekar.MaxSmen)
            return false;

        if (k.ZakazPoNocni && den > 0 && smena == Smena.Denni &&
            rozpis.Sluzby[den - 1, i] == Smena.Nocni)
            return false;

        // Pocitame zpet od vcerejska. Volno prerusi radu sluzeb.
        int dny = 0;
        for (int d = den - 1; d >= 0 && rozpis.Sluzby[d, i] != Smena.Volno; d--) dny++;
        if (dny >= lekar.MaxDniZaSebou) return false;
        if (smena == Smena.Denni) return true;

        int noci = 0;
        for (int d = den - 1; d >= 0 && rozpis.Sluzby[d, i] == Smena.Nocni; d--) noci++;
        return noci < lekar.MaxNociZaSebou;
    }

    public static bool PlatnyTym(Konfigurace k, int den, int[] tym, Obsazeni potreba)
    {
        if (tym.Length != potreba.Pocet) return false;
        foreach (var (obor, minimum) in potreba.Kvalifikace)
            if (tym.Count(i => k.Lekari[i].Kvalifikace.Contains(obor)) < minimum)
                return false;

        foreach (int i in tym)
        {
            var lekar = k.Lekari[i];
            if (lekar.NesmiS.Length == 0 && lekar.VyzadujeJednohoZ.Length == 0) continue;
            bool zakazPlati = lekar.DnyZakazuDvojic.Length == 0 || lekar.DnyZakazuDvojic.Contains(den + 1);
            bool maDoprovod = lekar.VyzadujeJednohoZ.Length == 0;
            foreach (int j in tym)
            {
                string jmeno = k.Lekari[j].Jmeno;
                if (zakazPlati && lekar.NesmiS.Contains(jmeno)) return false;
                if (lekar.VyzadujeJednohoZ.Contains(jmeno)) maDoprovod = true;
            }
            if (!maDoprovod) return false;
        }
        return true;
    }

    // Kontrolujeme i to, zda ve zbyvajicich dnech jeste lze splnit minima
    public static bool SplnitelnaMinima(Konfigurace k, Rozpis rozpis, int den)
    {
        int zacatek = den / 7 * 7;
        int konec = Math.Min(zacatek + 7, k.Dni);
        for (int i = 0; i < k.Lekari.Length; i++)
        {
            Lekar lekar = k.Lekari[i];
            if (rozpis.Pocty[i] + k.Dni - den - 1 < lekar.MinSmen) return false;
            if (lekar.MinDennichTydne == 0) continue;

            int denni = 0;
            for (int d = zacatek; d <= den; d++)
                if (rozpis.Sluzby[d, i] == Smena.Denni) denni++;
            if (denni + konec - den - 1 < lekar.MinDennichTydne) return false;
        }
        return true;
    }
}