List<Lekar> lekari = new()
{
    new Lekar
    {
        Jmeno = "Adam",
        NedostupneDny = new() { 1, 3 }
    },
    new Lekar
    {
        Jmeno = "Barbora",
        NedostupneDny = new() { 6, 7 }
    },
    new Lekar
    {
        Jmeno = "Cyril",
        MuzeDenni = false
    },
    new Lekar
    {
        Jmeno = "David",
        MinSmen = 2
    },
    new Lekar
    {
        Jmeno = "Eva",
        MaxSmen = 3
    }
};

int pocetDni = 1;
int pocetReseni = 0;

Lekar[] denniSmeny = new Lekar[pocetDni];
Lekar[] nocniSmeny = new Lekar[pocetDni];

Console.WriteLine("Stiskni ENTER pro zahajeni generovani");
Console.ReadLine();

Generuj(0);

Console.WriteLine($"Pocet reseni: {pocetReseni}");


void Generuj(int den)
{
    if (den == pocetDni)
    {
        pocetReseni++;
        Console.WriteLine($"\nRozpis {pocetReseni}:");

        for (int i = 0; i < pocetDni; i++)
        {
            Console.WriteLine($"Den {i + 1}: Denni: {denniSmeny[i].Jmeno}, Nocni: {nocniSmeny[i].Jmeno}");
        }

        return;
    }

    foreach (Lekar denni in lekari)
    {
        if (!Pravidla.JeDostupny(denni, den + 1, false))
        {
            continue;
        }

        foreach (Lekar nocni in lekari)
        {
            if (denni == nocni)
            {
                continue;
            }

            if (!Pravidla.JeDostupny(nocni, den + 1, true))
            {
                continue;
            }

            denniSmeny[den] = denni;
            nocniSmeny[den] = nocni;
            Generuj(den + 1);
        }
    }
}
