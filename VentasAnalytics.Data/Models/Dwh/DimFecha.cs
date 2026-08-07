namespace VentasAnalytics.Data.Models.Dwh;

public class DimFecha
{
    public int FechaKey { get; set; }
    public DateTime FechaCompleta { get; set; }
    public byte Dia { get; set; }
    public string NombreDia { get; set; } = string.Empty;
    public byte NumeroMes { get; set; }
    public string NombreMes { get; set; } = string.Empty;
    public byte Trimestre { get; set; }
    public short Anio { get; set; }
    public bool EsFinDeSemana { get; set; }
}