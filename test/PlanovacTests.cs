// Autor projektu: Tobiáš Bíreš

using Xunit;

public class PlanovacTests
{
    [Fact]
    public void VO1MaCtyriRuzneRozpisy()
    {
        var k = KonfiguraceTests.Nacti();
        var vysledky = new List<Rozpis>();
        // Planovac pri navratu z rekurze meni rozpis, proto si ulozim kopii.
        new Planovac(k).Hledej(r => vysledky.Add(r.Kopie()), CancellationToken.None);

        Assert.Equal(4, vysledky.Count);
        var dvojice = new HashSet<(Smena, Smena)>();
        foreach (var r in vysledky)
        {
            for (int den = 0; den < 2; den++)
            {
                Assert.Contains(Smena.Denni, new[] { r.Sluzby[den, 0], r.Sluzby[den, 1] });
                Assert.Contains(Smena.Nocni, new[] { r.Sluzby[den, 0], r.Sluzby[den, 1] });
            }
            // Staci sledovat Adama, Barbora ma vzdy opacnou smenu.
            dvojice.Add((r.Sluzby[0, 0], r.Sluzby[1, 0]));
        }
        Assert.Equal(4, dvojice.Count);
    }

    [Fact]
    public void PoZakazuDenniPoNocniZbydouDvaRozpisy()
    {
        var k = KonfiguraceTests.Nacti();
        k.ZakazPoNocni = true;
        int pocet = 0;
        new Planovac(k).Hledej(r => pocet++, CancellationToken.None);
        Assert.Equal(2, pocet);
    }

    [Fact]
    public void PoradiLekaruVeStejnemTymuNehrajeRoli()
    {
        var k = KonfiguraceTests.Nacti();
        k.Dni = 1;
        k.Denni.Pocet = 2;
        k.Nocni.Pocet = 0;
        int pocet = 0;
        new Planovac(k).Hledej(r => pocet++, CancellationToken.None);
        Assert.Equal(1, pocet);
    }

    [Fact]
    public void JedenLekarNeobsadiObeSmeny()
    {
        var k = KonfiguraceTests.Nacti();
        k.Lekari = [k.Lekari[0]];
        Assert.NotEmpty(Diagnostika.Problemy(k));
        int pocet = 0;
        new Planovac(k).Hledej(r => pocet++, CancellationToken.None);
        Assert.Equal(0, pocet);
    }
}