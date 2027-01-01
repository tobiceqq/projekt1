// Autor projektu: Tobiáš Bíreš

using Xunit;
using System.Text.Json;

public class KonfiguraceTests
{
    internal static Konfigurace Nacti(string nazev = "VO1")
    {
        string cesta = Path.Combine(AppContext.BaseDirectory, "config", nazev + ".json");
        return SpravceKonfigurace.Nacti(cesta);
    }

    [Fact]
    public void NacteZakladniUdaje()
    {
        var k = Nacti();
        Assert.Equal(2, k.Dni);
        Assert.Equal("Adam", k.Lekari[0].Jmeno);
        Assert.Equal("Barbora", k.Lekari[1].Jmeno);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(63)]
    public void OdmitneDelkuMimoRozsah(int dni)
    {
        var k = Nacti();
        k.Dni = dni;
        Assert.Throws<InvalidDataException>(() => SpravceKonfigurace.Over(k));
    }

    [Fact]
    public void OdmitneStejnaJmena()
    {
        var k = Nacti();
        k.Lekari[1].Jmeno = k.Lekari[0].Jmeno;
        Assert.Throws<InvalidDataException>(() => SpravceKonfigurace.Over(k));
    }

    [Fact]
    public void MinimumNesmiBytVetsiNezMaximum()
    {
        var k = Nacti();
        k.Lekari[0].MinSmen = 2;
        k.Lekari[0].MaxSmen = 1;
        Assert.Throws<InvalidDataException>(() => SpravceKonfigurace.Over(k));
    }

    [Fact]
    public void ZmenaPlatiJenProVybranouNoc()
    {
        var k = Nacti();
        k.Zmeny = [new Zmena { Dny = [2], Nocni = true, Obsazeni = new() { Pocet = 0 } }];
        Assert.Equal(1, k.Potreba(1, true).Pocet);
        Assert.Equal(1, k.Potreba(2, false).Pocet);
        Assert.Equal(0, k.Potreba(2, true).Pocet);
    }

    [Fact]
    public void ChybejiciSoubor()
    {
        string cesta = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Assert.Throws<FileNotFoundException>(() => SpravceKonfigurace.Nacti(cesta));
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{}")]
    [InlineData("\"Dni\": 2")]
    [InlineData("\"Preklep\": true")]
    public void OdmitneChybnyJson(string text)
    {
        string cesta = Path.GetTempFileName();
        try
        {
            if (!text.StartsWith('{'))
                text = "{" + text + "," + JsonSerializer.Serialize(Nacti())[1..];

            File.WriteAllText(cesta, text);
            Assert.Throws<JsonException>(() => SpravceKonfigurace.Nacti(cesta));
        }
        finally
        {
            File.Delete(cesta);
        }
    }
}