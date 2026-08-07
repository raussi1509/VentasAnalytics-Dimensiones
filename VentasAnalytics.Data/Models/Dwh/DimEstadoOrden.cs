namespace VentasAnalytics.Data.Models.Dwh;

public class DimEstadoOrden
{
    public int EstadoKey { get; set; }
    public int EstadoOrigenID { get; set; }
    public string NombreEstado { get; set; } = string.Empty;
}