// Autor projektu: Tobiáš Bíreš

using System.Text;

public static class Export
{
    public static string Tym(Konfigurace k, Rozpis r, int den, Smena smena)
    {
        var jmena = new List<string>();
        for (int i = 0; i < k.Lekari.Length; i++)
            if (r.Sluzby[den, i] == smena) jmena.Add(k.Lekari[i].Jmeno);
        return string.Join(", ", jmena);
    }

    public static StreamWriter Otevri(string cesta)
    {
        Directory.CreateDirectory("vystupy");
        var soubor = new StreamWriter(cesta, false, new UTF8Encoding(true));
        try
        {
            soubor.WriteLine("Rozpis;Datum;Denní;Noční");
            return soubor;
        }
        catch
        {
            soubor.Dispose();
            throw;
        }
    }

    static string Pole(string text)
    {
        // Tabulkovy procesor nesmi cist jmeno jako vzorec.
        if (text.Length > 0 && "=+-@".Contains(text[0])) text = "'" + text;
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    public static void Zapis(TextWriter soubor, Konfigurace k, Rozpis r, long cislo)
    {
        for (int d = 0; d < k.Dni; d++)
        {
            string den = Pole(Tym(k, r, d, Smena.Denni));
            string noc = Pole(Tym(k, r, d, Smena.Nocni));
            soubor.WriteLine($"{cislo};{k.Zacatek.AddDays(d):yyyy-MM-dd};{den};{noc}");
        }
    }
}