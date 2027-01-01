// Autor projektu: Tobiáš Bíreš

public class Logger : IDisposable
{
    readonly StreamWriter soubor;
    readonly object zamek = new();

    public Logger(string cesta)
    {
        Directory.CreateDirectory("logs");
        soubor = new StreamWriter(cesta) { AutoFlush = true };
    }

    public void Zapis(string zprava)
    {
        lock (zamek)
            soubor.WriteLine($"{DateTime.Now:O} | PID {Environment.ProcessId} | vlákno {Environment.CurrentManagedThreadId} | {zprava}");
    }

    public void Dispose() => soubor.Dispose();
}