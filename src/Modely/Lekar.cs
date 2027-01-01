// Autor projektu: Tobiáš Bíreš

public class Lekar
{
    public required string Jmeno { get; set; }
    public int MinSmen { get; set; }
    public int MaxSmen { get; set; } = int.MaxValue;
    public int MaxDniZaSebou { get; set; } = int.MaxValue;
    public int MaxNociZaSebou { get; set; } = int.MaxValue;
    public int MinDennichTydne { get; set; }
    public bool MuzeDenni { get; set; } = true;
    public bool MuzeNocni { get; set; } = true;
    public int[] NedostupneDny { get; set; } = [];
    public int[] BezDenni { get; set; } = [];
    public int[] BezNocni { get; set; } = [];
    public string[] Kvalifikace { get; set; } = [];
    public string[] VyzadujeJednohoZ { get; set; } = [];
    public string[] NesmiS { get; set; } = [];
    public int[] DnyZakazuDvojic { get; set; } = [];
    public string Preferuje { get; set; } = "";
}