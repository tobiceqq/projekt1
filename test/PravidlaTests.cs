// Autor projektu: Tobiáš Bíreš

using Xunit;

public class PravidlaTests
{
    readonly Konfigurace k = KonfiguraceTests.Nacti();
    readonly Rozpis rozpis = new(2, 2);

    [Fact]
    public void PrvniDenMaVPoliIndexNula()
    {
        var lekar = new Lekar { Jmeno = "Adam", NedostupneDny = [1], BezNocni = [2] };
        Assert.False(Pravidla.JeDostupny(lekar, 0, Smena.Denni));
        Assert.False(Pravidla.JeDostupny(lekar, 0, Smena.Nocni));
        Assert.True(Pravidla.JeDostupny(lekar, 1, Smena.Denni));
        Assert.False(Pravidla.JeDostupny(lekar, 1, Smena.Nocni));
    }

    [Fact]
    public void PouzeNocni()
    {
        var lekar = new Lekar { Jmeno = "Cyril", MuzeDenni = false };
        Assert.False(Pravidla.JeDostupny(lekar, 0, Smena.Denni));
        Assert.True(Pravidla.JeDostupny(lekar, 0, Smena.Nocni));
    }

    [Fact]
    public void DveSmenyVeStejnyDenNejdou()
    {
        rozpis.Nastav(0, 0, Smena.Denni);
        Assert.False(Pravidla.MuzeSlouzit(k, rozpis, 0, 0, Smena.Nocni));
        Assert.True(Pravidla.MuzeSlouzit(k, rozpis, 0, 1, Smena.Nocni));
    }

    [Fact]
    public void PoNocniNesmiNaDenni()
    {
        rozpis.Nastav(0, 0, Smena.Nocni);
        k.ZakazPoNocni = true;
        Assert.False(Pravidla.MuzeSlouzit(k, rozpis, 1, 0, Smena.Denni));
        k.ZakazPoNocni = false;
        Assert.True(Pravidla.MuzeSlouzit(k, rozpis, 1, 0, Smena.Denni));
    }

    [Fact]
    public void PoOdebraniSmenySeUvolniLimit()
    {
        k.Lekari[0].MaxSmen = 1;
        rozpis.Nastav(0, 0, Smena.Denni);
        Assert.False(Pravidla.MuzeSlouzit(k, rozpis, 1, 0, Smena.Denni));
        rozpis.Nastav(0, 0, Smena.Volno);
        Assert.True(Pravidla.MuzeSlouzit(k, rozpis, 1, 0, Smena.Denni));
    }

    [Fact]
    public void VolnoPrerusiRaduSmen()
    {
        k.Dni = 3;
        k.Lekari[0].MaxDniZaSebou = 1;
        var r = new Rozpis(3, 2);
        r.Nastav(0, 0, Smena.Denni);
        Assert.False(Pravidla.MuzeSlouzit(k, r, 1, 0, Smena.Nocni));
        Assert.True(Pravidla.MuzeSlouzit(k, r, 2, 0, Smena.Nocni));
    }

    [Fact]
    public void LimitNociNezakazujeDenni()
    {
        k.Lekari[0].MaxNociZaSebou = 1;
        rozpis.Nastav(0, 0, Smena.Nocni);
        Assert.False(Pravidla.MuzeSlouzit(k, rozpis, 1, 0, Smena.Nocni));
        Assert.True(Pravidla.MuzeSlouzit(k, rozpis, 1, 0, Smena.Denni));
    }

    [Fact]
    public void MinimumUzNejdeSplnit()
    {
        k.Lekari[0].MinSmen = 2;
        Assert.False(Pravidla.SplnitelnaMinima(k, rozpis, 0));
        rozpis.Nastav(0, 0, Smena.Nocni);
        Assert.True(Pravidla.SplnitelnaMinima(k, rozpis, 0));
    }

    [Fact]
    public void DenniZPrvnihoTydneNeplatiVeDruhem()
    {
        k.Dni = 14;
        k.Lekari[0].MinDennichTydne = 1;
        var r = new Rozpis(14, 2);
        r.Nastav(0, 0, Smena.Denni);
        Assert.True(Pravidla.SplnitelnaMinima(k, r, 6));
        Assert.False(Pravidla.SplnitelnaMinima(k, r, 13));
    }

    [Fact]
    public void TymPotrebujeChirurga()
    {
        var potreba = new Obsazeni { Pocet = 2 };
        potreba.Kvalifikace.Add("Chirurgie", 1);
        Assert.False(Pravidla.PlatnyTym(k, 0, [0, 1], potreba));
        k.Lekari[1].Kvalifikace = ["Chirurgie"];
        Assert.True(Pravidla.PlatnyTym(k, 0, [0, 1], potreba));
    }

    [Fact]
    public void ZakazDvojicePlatiJenPrvniDen()
    {
        k.Lekari[0].NesmiS = ["Barbora"];
        k.Lekari[0].DnyZakazuDvojic = [1];
        var potreba = new Obsazeni { Pocet = 2 };
        Assert.False(Pravidla.PlatnyTym(k, 0, [0, 1], potreba));
        Assert.True(Pravidla.PlatnyTym(k, 1, [0, 1], potreba));
    }

    [Fact]
    public void AdamPotrebujeBarboru()
    {
        k.Lekari[0].VyzadujeJednohoZ = ["Barbora"];
        Assert.False(Pravidla.PlatnyTym(k, 0, [0], new Obsazeni()));
        Assert.True(Pravidla.PlatnyTym(k, 0, [0, 1], new Obsazeni { Pocet = 2 }));
    }
}