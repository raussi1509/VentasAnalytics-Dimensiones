using System.Diagnostics;
using System.Globalization;
using VentasAnalytics.Data.Interfaces;
using VentasAnalytics.Data.Models.Api;
using VentasAnalytics.Data.Models.Csv;
using VentasAnalytics.Data.Models.Db;
using VentasAnalytics.Data.Models.Dwh;

namespace VentasAnalytics.Load;

public sealed class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ISalesRepository _salesRepository;
    private readonly IProductApiRepository _productApiRepository;
    private readonly ICustomerCsvRepository _customerCsvRepository;
    private readonly ITemporaryFileRepository _temporaryFileRepository;
    private readonly IDimensionRepository _dimensionRepository;
    private readonly IHostApplicationLifetime _applicationLifetime;

    public Worker(
        ILogger<Worker> logger,
        ISalesRepository salesRepository,
        IProductApiRepository productApiRepository,
        ICustomerCsvRepository customerCsvRepository,
        ITemporaryFileRepository temporaryFileRepository,
        IDimensionRepository dimensionRepository,
        IHostApplicationLifetime applicationLifetime)
    {
        _logger = logger;
        _salesRepository = salesRepository;
        _productApiRepository = productApiRepository;
        _customerCsvRepository = customerCsvRepository;
        _temporaryFileRepository = temporaryFileRepository;
        _dimensionRepository = dimensionRepository;
        _applicationLifetime = applicationLifetime;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var totalStopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation(
                "Iniciando proceso de extracción y carga de dimensiones.");

            var sales =
                await ExtractSalesAsync(stoppingToken);

            var products =
                await ExtractProductsFromApiAsync(stoppingToken);

            var customers =
                await ExtractCustomersFromCsvAsync(stoppingToken);

            await LoadDimensionsAsync(
                sales,
                products,
                customers,
                stoppingToken);

            totalStopwatch.Stop();

            _logger.LogInformation(
                "La extracción y la carga de dimensiones finalizaron correctamente.");

            _logger.LogInformation(
                "Tiempo total del proceso: {ElapsedMilliseconds} ms",
                totalStopwatch.ElapsedMilliseconds);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            totalStopwatch.Stop();

            _logger.LogWarning(
                "El proceso de extracción y carga fue cancelado.");
        }
        catch (Exception exception)
        {
            totalStopwatch.Stop();

            _logger.LogError(
                exception,
                "Ocurrió un error durante la extracción o la carga de dimensiones.");
        }
        finally
        {
            _logger.LogInformation(
                "El proceso finalizará en 10 segundos.");

            await Task.Delay(
                TimeSpan.FromSeconds(10),
                CancellationToken.None);

            _applicationLifetime.StopApplication();
        }
    }

    private async Task<IReadOnlyCollection<Sale>>
        ExtractSalesAsync(
            CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Iniciando la extracción de ventas con ADO.NET.");

        var sales =
            await _salesRepository.GetSalesAsync(
                cancellationToken);

        await _temporaryFileRepository.SaveJsonAsync(
            "ventas-db.json",
            sales,
            cancellationToken);

        stopwatch.Stop();

        _logger.LogInformation(
            "Las ventas fueron guardadas en Temp/ventas-db.json.");

        _logger.LogInformation(
            "Ventas extraídas: {RecordCount}",
            sales.Count);

        _logger.LogInformation(
            "Tiempo de extracción de ventas: {ElapsedMilliseconds} ms",
            stopwatch.ElapsedMilliseconds);

        return sales;
    }

    private async Task<IReadOnlyCollection<ProductApi>>
        ExtractProductsFromApiAsync(
            CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Iniciando la extracción de productos desde la API REST.");

        var products =
            await _productApiRepository.GetProductsAsync(
                cancellationToken);

        await _temporaryFileRepository.SaveJsonAsync(
            "productos-api.json",
            products,
            cancellationToken);

        stopwatch.Stop();

        _logger.LogInformation(
            "Los productos fueron guardados en Temp/productos-api.json.");

        _logger.LogInformation(
            "Productos extraídos desde la API: {RecordCount}",
            products.Count);

        _logger.LogInformation(
            "Tiempo de extracción desde la API: {ElapsedMilliseconds} ms",
            stopwatch.ElapsedMilliseconds);

        return products;
    }

    private async Task<IReadOnlyCollection<CustomerCsv>>
        ExtractCustomersFromCsvAsync(
            CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Iniciando la extracción de clientes desde el archivo CSV.");

        var customers =
            await _customerCsvRepository.GetCustomersAsync(
                cancellationToken);

        await _temporaryFileRepository.SaveJsonAsync(
            "clientes-csv.json",
            customers,
            cancellationToken);

        stopwatch.Stop();

        _logger.LogInformation(
            "Los clientes fueron guardados en Temp/clientes-csv.json.");

        _logger.LogInformation(
            "Clientes extraídos desde CSV: {RecordCount}",
            customers.Count);

        _logger.LogInformation(
            "Tiempo de extracción desde CSV: {ElapsedMilliseconds} ms",
            stopwatch.ElapsedMilliseconds);

        return customers;
    }

    private async Task LoadDimensionsAsync(
        IReadOnlyCollection<Sale> sales,
        IReadOnlyCollection<ProductApi> products,
        IReadOnlyCollection<CustomerCsv> customers,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        var culture =
            CultureInfo.GetCultureInfo("es-DO");

        _logger.LogInformation(
            "Iniciando la transformación de los datos dimensionales.");

        var dates = sales
            .Select(sale => sale.OrderDate.Date)
            .Distinct()
            .OrderBy(date => date)
            .Select(date => new DimFecha
            {
                FechaKey =
                    (date.Year * 10000) +
                    (date.Month * 100) +
                    date.Day,

                FechaCompleta = date,

                Dia = (byte)date.Day,

                NombreDia =
                    culture.DateTimeFormat
                        .GetDayName(date.DayOfWeek),

                NumeroMes = (byte)date.Month,

                NombreMes =
                    culture.DateTimeFormat
                        .GetMonthName(date.Month),

                Trimestre =
                    (byte)(((date.Month - 1) / 3) + 1),

                Anio = (short)date.Year,

                EsFinDeSemana =
                    date.DayOfWeek is
                        DayOfWeek.Saturday or
                        DayOfWeek.Sunday
            })
            .ToList();

        var statuses = sales
            .Where(sale => sale.StatusId > 0)
            .GroupBy(sale => sale.StatusId)
            .Select(group =>
            {
                var sale = group.First();

                return new DimEstadoOrden
                {
                    EstadoOrigenID = sale.StatusId,

                    NombreEstado = NormalizeRequiredText(
                        sale.StatusName,
                        "No especificado")
                };
            })
            .OrderBy(status => status.EstadoOrigenID)
            .ToList();

        var locations = sales
            .Where(sale => sale.CityId > 0)
            .GroupBy(sale => sale.CityId)
            .Select(group =>
            {
                var sale = group.First();

                return new DimUbicacion
                {
                    CiudadOrigenID = sale.CityId,

                    Ciudad = NormalizeRequiredText(
                        sale.CityName,
                        "No especificada"),

                    Region = "No especificada",

                    Pais = NormalizeRequiredText(
                        sale.CountryName,
                        "No especificado")
                };
            })
            .OrderBy(location => location.CiudadOrigenID)
            .ToList();

        var dimensionProducts = products
            .Where(product => product.ProductId > 0)
            .GroupBy(product => product.ProductId)
            .Select(group =>
            {
                var product = group.First();

                return new DimProducto
                {
                    ProductoOrigenID = product.ProductId,

                    NombreProducto = NormalizeRequiredText(
                        product.ProductName,
                        "Producto no especificado"),

                    Categoria = NormalizeRequiredText(
                        product.CategoryName,
                        "Sin categoría"),

                    PrecioReferencia = product.Price,

                    StockReferencia = product.Stock
                };
            })
            .OrderBy(product => product.ProductoOrigenID)
            .ToList();

        var dimensionCustomers = customers
            .Where(customer => customer.CustomerID > 0)
            .GroupBy(customer => customer.CustomerID)
            .Select(group =>
            {
                var customer = group.First();

                var firstName = NormalizeRequiredText(
                    customer.FirstName,
                    "No especificado");

                var lastName = NormalizeRequiredText(
                    customer.LastName,
                    "No especificado");

                return new DimCliente
                {
                    ClienteOrigenID = customer.CustomerID,

                    Nombre = firstName,

                    Apellido = lastName,

                    NombreCompleto =
                        $"{firstName} {lastName}".Trim(),

                    Email =
                        NormalizeOptionalText(customer.Email),

                    Telefono =
                        NormalizeOptionalText(customer.Phone),

                    TipoCliente = "No especificado",

                    SegmentoCliente = "No especificado"
                };
            })
            .OrderBy(customer => customer.ClienteOrigenID)
            .ToList();

        _logger.LogInformation(
            "Transformación completada. Fechas: {Dates}, Estados: {Statuses}, " +
            "Ubicaciones: {Locations}, Productos: {Products}, Clientes: {Customers}.",
            dates.Count,
            statuses.Count,
            locations.Count,
            dimensionProducts.Count,
            dimensionCustomers.Count);

        var loadedDates =
            await _dimensionRepository.LoadDatesAsync(
                dates,
                cancellationToken);

        _logger.LogInformation(
            "DimFecha procesada: {RecordCount} registros.",
            loadedDates);

        var loadedStatuses =
            await _dimensionRepository.LoadOrderStatusesAsync(
                statuses,
                cancellationToken);

        _logger.LogInformation(
            "DimEstadoOrden procesada: {RecordCount} registros.",
            loadedStatuses);

        var loadedLocations =
            await _dimensionRepository.LoadLocationsAsync(
                locations,
                cancellationToken);

        _logger.LogInformation(
            "DimUbicacion procesada: {RecordCount} registros.",
            loadedLocations);

        var loadedProducts =
            await _dimensionRepository.LoadProductsAsync(
                dimensionProducts,
                cancellationToken);

        _logger.LogInformation(
            "DimProducto procesada: {RecordCount} registros.",
            loadedProducts);

        var loadedCustomers =
            await _dimensionRepository.LoadCustomersAsync(
                dimensionCustomers,
                cancellationToken);

        _logger.LogInformation(
            "DimCliente procesada: {RecordCount} registros.",
            loadedCustomers);

        stopwatch.Stop();

        _logger.LogInformation(
            "Carga de todas las dimensiones finalizada en " +
            "{ElapsedMilliseconds} ms.",
            stopwatch.ElapsedMilliseconds);
    }

    private static string NormalizeRequiredText(
        string? value,
        string defaultValue)
    {
        return string.IsNullOrWhiteSpace(value)
            ? defaultValue
            : value.Trim();
    }

    private static string? NormalizeOptionalText(
        string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
