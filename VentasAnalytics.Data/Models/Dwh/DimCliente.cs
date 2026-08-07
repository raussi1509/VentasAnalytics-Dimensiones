namespace VentasAnalytics.Data.Models.Dwh;

public class DimCliente
{
    public int ClienteKey { get; set; }
    public int ClienteOrigenID { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string TipoCliente { get; set; } = string.Empty;
    public string SegmentoCliente { get; set; } = string.Empty;
}