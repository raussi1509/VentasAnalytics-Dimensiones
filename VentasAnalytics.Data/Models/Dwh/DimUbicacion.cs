namespace VentasAnalytics.Data.Models.Dwh;

public class DimUbicacion
{
    public int UbicacionKey { get; set; }
    public int CiudadOrigenID { get; set; }
    public string Ciudad { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
}