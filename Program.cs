List<Lekar> lekari = new()
{
    new Lekar { Jmeno = "Adam" },
    new Lekar { Jmeno = "Barbora" }
};

int pocetDni = 2;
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
        Console.WriteLine();
    }
}
