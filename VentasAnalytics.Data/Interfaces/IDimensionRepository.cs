using VentasAnalytics.Data.Models.Dwh;

namespace VentasAnalytics.Data.Interfaces;

public interface IDimensionRepository
{
    Task<int> LoadDatesAsync(
        IEnumerable<DimFecha> dates,
        CancellationToken cancellationToken = default);

    Task<int> LoadProductsAsync(
        IEnumerable<DimProducto> products,
        CancellationToken cancellationToken = default);

    Task<int> LoadCustomersAsync(
        IEnumerable<DimCliente> customers,
        CancellationToken cancellationToken = default);

    Task<int> LoadLocationsAsync(
        IEnumerable<DimUbicacion> locations,
        CancellationToken cancellationToken = default);

    Task<int> LoadOrderStatusesAsync(
        IEnumerable<DimEstadoOrden> statuses,
        CancellationToken cancellationToken = default);
}