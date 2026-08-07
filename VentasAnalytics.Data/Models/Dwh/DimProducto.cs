namespace VentasAnalytics.Data.Models.Dwh;

public class DimProducto
{
    public int ProductoKey { get; set; }
    public int ProductoOrigenID { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal PrecioReferencia { get; set; }
    public int StockReferencia { get; set; }
}