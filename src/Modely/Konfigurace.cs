// Autor projektu: Tobiáš Bíreš

public class Konfigurace
{
    public string Autor { get; set; } = "";
    public required string Nemocnice { get; set; }
    public required DateOnly Zacatek { get; set; }
    public required int Dni { get; set; }
    public required Lekar[] Lekari { get; set; }
    public int Pracovnici { get; set; } = 2;
    public string Rezim { get; set; } = "VSE";
    public long Limit { get; set; } = 1;
    public int Sekundy { get; set; } = 30;
    public bool ZakazPoNocni { get; set; }
    public bool UkladatVse { get; set; }
    public Obsazeni Denni { get; set; } = new();
    public Obsazeni Nocni { get; set; } = new();
    public Zmena[] Zmeny { get; set; } = [];

    public Obsazeni Potreba(int den, bool noc)
    {
        foreach (var zmena in Zmeny)
            if (zmena.Nocni == noc && zmena.Dny.Contains(den))
                return zmena.Obsazeni;

        return noc ? Nocni : Denni;
    }
}

public class Obsazeni
{
    public int Pocet { get; set; } = 1;
    public Dictionary<string, int> Kvalifikace { get; set; } = new();
}

public class Zmena
{
    public required int[] Dny { get; set; }
    public required bool Nocni { get; set; }
    public required Obsazeni Obsazeni { get; set; }
}