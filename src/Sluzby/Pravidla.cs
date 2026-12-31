public static class Pravidla
{
    // V JSON je prvni den 1, v celem vypoctu je prvni index 0
    public static bool JeDostupny(Lekar l, int den, Smena smena)
    {
        int cislo = den + 1;
        if (l.NedostupneDny.Contains(cislo)) return false;
        return smena switch
        {
            Smena.Denni => l.MuzeDenni && !l.BezDenni.Contains(cislo),
            Smena.Nocni => l.MuzeNocni && !l.BezNocni.Contains(cislo),
            _ => false
        };
    }

    public static bool MuzeSlouzit(Konfigurace k, Rozpis r, int den, int i, Smena smena)
    {
        Lekar l = k.Lekari[i];
        if (!JeDostupny(l, den, smena) || r.Sluzby[den, i] != Smena.Volno ||
            r.Pocty[i] >= l.MaxSmen)
            return false;

        if (k.ZakazPoNocni && den > 0 && smena == Smena.Denni &&
            r.Sluzby[den - 1, i] == Smena.Nocni)
            return false;

        int dny = 0;
        int noci = 0;
        for (int d = den - 1; d >= 0 && r.Sluzby[d, i] != Smena.Volno; d--)
        {
            if (r.Sluzby[d, i] == Smena.Nocni && noci == dny)
                noci++;
            dny++;
        }
        return dny < l.MaxDniZaSebou && (smena != Smena.Nocni || noci < l.MaxNociZaSebou);
    }

    public static bool PlatnyTym(Konfigurace k, int den, int[] tym, Obsazeni potreba)
    {
        if (tym.Length != potreba.Pocet) return false;
        foreach (var (obor, minimum) in potreba.Kvalifikace)
            if (tym.Count(i => k.Lekari[i].Kvalifikace.Contains(obor)) < minimum)
                return false;

        foreach (int i in tym)
        {
            var l = k.Lekari[i];
            if (l.VyzadujeJednohoZ.Length > 0 &&
                !tym.Any(j => l.VyzadujeJednohoZ.Contains(k.Lekari[j].Jmeno)))
                return false;

            if (l.NesmiS.Length > 0 &&
                (l.DnyZakazuDvojic.Length == 0 || l.DnyZakazuDvojic.Contains(den + 1)) &&
                tym.Any(j => l.NesmiS.Contains(k.Lekari[j].Jmeno)))
                return false;
        }
        return true;
    }

    // Kontrolujeme i to, zda ve zbyvajicich dnech jeste lze splnit minima
    public static bool SplnitelnaMinima(Konfigurace k, Rozpis r, int den)
    {
        int zacatek = den / 7 * 7;
        int konec = Math.Min(zacatek + 7, k.Dni);
        for (int i = 0; i < k.Lekari.Length; i++)
        {
            Lekar l = k.Lekari[i];
            if (r.Pocty[i] + k.Dni - den - 1 < l.MinSmen) return false;
            if (l.MinDennichTydne == 0) continue;

            int denni = 0;
            for (int d = zacatek; d <= den; d++)
                if (r.Sluzby[d, i] == Smena.Denni) denni++;
            if (denni + konec - den - 1 < l.MinDennichTydne) return false;
        }
        return true;
    }
}