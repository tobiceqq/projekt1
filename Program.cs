List<Lekar> lekari = new()
{
    new Lekar { Jmeno = "Adam" },
    new Lekar { Jmeno = "Barbora" }
};

Console.WriteLine("Mozne kombinace smen:");
foreach (Lekar denni in lekari)
{
    foreach (Lekar nocni in lekari)
    {
        if (denni == nocni)
        {
            continue;
        }
        Console.WriteLine($"Denni: {denni.Jmeno}, Nocni: {nocni.Jmeno}");
    }
}