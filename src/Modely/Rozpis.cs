// Autor projektu: Tobiáš Bíreš

// Jeden pracovni rozpis patri jednomu prohledavani
// Index dne i lekare v poli zacina nulou
public class Rozpis
{
    public Smena[,] Sluzby { get; }
    public int[] Pocty { get; }

    public Rozpis(int dni, int lekaru)
    {
        Sluzby = new Smena[dni, lekaru];
        Pocty = new int[lekaru];
    }

    public void Nastav(int den, int lekar, Smena smena)
    {
        if (Sluzby[den, lekar] != Smena.Volno) Pocty[lekar]--;
        Sluzby[den, lekar] = smena;
        if (smena != Smena.Volno) Pocty[lekar]++;
    }

    public Rozpis Kopie()
    {
        var kopie = new Rozpis(Sluzby.GetLength(0), Pocty.Length);
        Array.Copy(Sluzby, kopie.Sluzby, Sluzby.Length);
        Pocty.CopyTo(kopie.Pocty, 0);
        return kopie;
    }
}