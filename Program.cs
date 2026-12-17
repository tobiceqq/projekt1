List<Lekar> lekari = new()
{
    new Lekar { Jmeno = "Adam" },
    new Lekar { Jmeno = "Barbora" }
};

Console.WriteLine("Seznam lekaru:");
foreach (Lekar lekar in lekari)
{
    Console.WriteLine(lekar.Jmeno);
}