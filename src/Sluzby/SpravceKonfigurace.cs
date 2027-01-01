// Autor projektu: Tobiáš Bíreš

using System.Text.Json;
using System.Text.Json.Serialization;

public static class SpravceKonfigurace
{
    public static Konfigurace Nacti(string cesta)
    {
        var nastaveni = new JsonSerializerOptions
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            RespectNullableAnnotations = true,
            AllowDuplicateProperties = false
        };
        var k = JsonSerializer.Deserialize<Konfigurace>(File.ReadAllText(cesta), nastaveni)
            ?? throw new InvalidDataException("Chybí konfigurace.");
        Over(k);
        return k;
    }

    static void OverDny(int[] dny, int pocetDni)
    {
        if (dny.Any(d => d < 1 || d > pocetDni))
            throw new InvalidDataException($"Čísla dnů musí být v rozsahu 1 až {pocetDni}.");
    }

    static void OverObsazeni(Obsazeni o)
    {
        if (o.Pocet is < 0 or > 100 || o.Kvalifikace.Any(p =>
            string.IsNullOrWhiteSpace(p.Key) || p.Value < 1 || p.Value > o.Pocet))
            throw new InvalidDataException("Chybné obsazení (0–100) nebo minimum kvalifikace.");
    }

    public static void Over(Konfigurace k)
    {
        if (string.IsNullOrWhiteSpace(k.Nemocnice) || k.Dni is < 1 or > 62 ||
            k.Zacatek.DayNumber + k.Dni - 1 > DateOnly.MaxValue.DayNumber)
            throw new InvalidDataException("Zkontroluj nemocnici, začátek a délku období (1–62 dní).");
        if (k.Pracovnici is < 1 or > 64 || k.Rezim is not ("VSE" or "LIMIT" or "TIMEOUT")
            || k.Limit < 1 || k.Sekundy is < 1 or > 86400)
            throw new InvalidDataException("Ověř režim, pracovníky (1–64), limit a sekundy (1–86400).");

        OverObsazeni(k.Denni);
        OverObsazeni(k.Nocni);
        var zmeneno = new HashSet<(int, bool)>();
        foreach (var z in k.Zmeny)
        {
            if (z == null || z.Dny.Length == 0)
                throw new InvalidDataException("Změna musí mít dny.");
            OverDny(z.Dny, k.Dni);
            OverObsazeni(z.Obsazeni);
            foreach (int d in z.Dny)
                if (!zmeneno.Add((d, z.Nocni)))
                    throw new InvalidDataException($"Překrývající se změny ve dni {d}.");
        }

        if (k.Lekari.Length is < 1 or > 100)
            throw new InvalidDataException("Zadej 1 až 100 lékařů.");
        var jmena = new HashSet<string>();
        foreach (var l in k.Lekari)
        {
            if (l == null || string.IsNullOrWhiteSpace(l.Jmeno) || l.Jmeno != l.Jmeno.Trim()
                || l.Jmeno.Any(char.IsControl) || !jmena.Add(l.Jmeno))
                throw new InvalidDataException("Jména musí být platná a jedinečná.");
        }
        foreach (var l in k.Lekari)
        {
            OverDny(l.NedostupneDny, k.Dni);
            OverDny(l.BezDenni, k.Dni);
            OverDny(l.BezNocni, k.Dni);
            OverDny(l.DnyZakazuDvojic, k.Dni);
            if (l.MinSmen < 0 || l.MaxSmen < l.MinSmen || l.MaxDniZaSebou < 1 ||
                l.MaxNociZaSebou < 1 || l.MinDennichTydne is < 0 or > 7 ||
                l.Preferuje is not ("" or "D" or "N") || l.Kvalifikace.Any(string.IsNullOrWhiteSpace))
                throw new InvalidDataException($"Chybné limity, preference nebo kvalifikace u {l.Jmeno}.");
            foreach (var j in l.NesmiS.Concat(l.VyzadujeJednohoZ))
                if (!jmena.Contains(j) || j == l.Jmeno)
                    throw new InvalidDataException($"Neplatný vztah u {l.Jmeno} na '{j}'.");
        }
    }
}