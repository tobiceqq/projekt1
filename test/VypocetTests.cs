// Autor projektu: Tobiáš Bíreš

using Xunit;

public class VypocetTests
{
    static void Pockej(SpravceVypoctu beh)
    {
        bool hotovo = SpinWait.SpinUntil(() => beh.Hotovo, TimeSpan.FromSeconds(60));
        Assert.True(hotovo, beh.Souhrn);
        Assert.DoesNotContain("Chyba", beh.Souhrn);
    }

    [Theory]
    [InlineData("config", 9)]
    [InlineData("VO1", 4)]
    [InlineData("VT2", 4066278)]
    [InlineData("R5X", 0)]
    public void PocetRozpisu(string nazev, long pocet)
    {
        var k = KonfiguraceTests.Nacti(nazev);
        k.UkladatVse = false;
        using var beh = new SpravceVypoctu(k);
        Pockej(beh);
        Assert.Equal(pocet, beh.Pocet);
        Assert.Equal(Math.Min(10L, pocet), (long)beh.Nahled().Length);
        if (pocet == 0) Assert.Contains("Bez řešení", beh.Souhrn);
    }

    [Theory]
    [InlineData("VU3", 10)]
    [InlineData("O4V", 1)]
    public void NeprekrociLimit(string nazev, long limit)
    {
        var k = KonfiguraceTests.Nacti(nazev);
        Assert.Equal("LIMIT", k.Rezim);
        Assert.Equal(limit, k.Limit);
        using var beh = new SpravceVypoctu(k);
        Pockej(beh);
        Assert.Equal(limit, beh.Pocet);
        Assert.Contains("Dosažen limit", beh.Souhrn);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    public void PocetPracovnikuNemeniVysledek(int pracovnici)
    {
        var k = KonfiguraceTests.Nacti();
        k.Pracovnici = pracovnici;
        k.Dni = 5;
        using var beh = new SpravceVypoctu(k);
        Pockej(beh);
        // Kazdy z peti dnu ma dve moznosti.
        Assert.Equal(32L, beh.Pocet);
    }

    [Fact]
    public void CasovyLimitUkonciDlouhyVypocet()
    {
        var k = KonfiguraceTests.Nacti();
        k.Dni = 50;
        k.Rezim = "TIMEOUT";
        k.Sekundy = 1;
        using var beh = new SpravceVypoctu(k);
        Pockej(beh);
        Assert.Contains("Čas vypršel", beh.Souhrn);
    }

    [Fact]
    public void PauzaPokracovaniAZastaveni()
    {
        var k = KonfiguraceTests.Nacti();
        k.Dni = 50;
        using var beh = new SpravceVypoctu(k);
        beh.Pauza(true);
        long pocet = beh.Pocet;
        Assert.Contains("Pozastaveno", beh.Souhrn);
        Assert.False(SpinWait.SpinUntil(() => beh.Pocet != pocet, 100));
        beh.Pauza(false);
        Assert.True(SpinWait.SpinUntil(() => beh.Pocet > pocet, 5000));
        beh.Zastav();
        Assert.True(beh.Hotovo);
        Assert.Contains("Zastaveno", beh.Souhrn);
    }

    [Fact]
    public void UloziCsvALog()
    {
        var k = KonfiguraceTests.Nacti();
        k.UkladatVse = true;
        using var beh = new SpravceVypoctu(k);
        Pockej(beh);
        Assert.True(File.Exists(beh.CestaLogu));
        string[] radky = File.ReadAllLines(beh.CestaCsv);
        Assert.Equal("Rozpis;Datum;Denní;Noční", radky[0]);
        Assert.Equal(9, radky.Length);
        Assert.Contains("2027-02-01", radky[1]);
        Assert.Contains("Adam", radky[1]);
        Assert.Contains("Barbora", radky[1]);
    }
}