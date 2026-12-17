public class Lekar
{
    public string Jmeno { get; set; } = "";
    public int MinSmen { get; set; } = 0;
    public int MaxSmen { get; set; } = int.MaxValue;
    public bool MuzeDenni { get; set; } = true;
    public bool MuzeNocni { get; set; } = true;
    public List<int> NedostupneDny { get; set; } = new();
}