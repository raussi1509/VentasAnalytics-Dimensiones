using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using VentasAnalytics.Data.Interfaces;
using VentasAnalytics.Data.Models.Dwh;

namespace VentasAnalytics.Data.Repositories.Dwh;

public class DimensionRepository : IDimensionRepository
{
    private readonly string _connectionString;

    public DimensionRepository(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("VentasDW")
            ?? throw new InvalidOperationException(
                "No se encontró la conexión 'VentasDW' en appsettings.json.");
    }

    public Task<int> LoadDatesAsync(
        IEnumerable<DimFecha> dates,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dim.DimFecha
            SET
                FechaCompleta = @FechaCompleta,
                Dia = @Dia,
                NombreDia = @NombreDia,
                NumeroMes = @NumeroMes,
                NombreMes = @NombreMes,
                Trimestre = @Trimestre,
                Anio = @Anio,
                EsFinDeSemana = @EsFinDeSemana
            WHERE FechaKey = @FechaKey;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dim.DimFecha
                (
                    FechaKey,
                    FechaCompleta,
                    Dia,
                    NombreDia,
                    NumeroMes,
                    NombreMes,
                    Trimestre,
                    Anio,
                    EsFinDeSemana
                )
                VALUES
                (
                    @FechaKey,
                    @FechaCompleta,
                    @Dia,
                    @NombreDia,
                    @NumeroMes,
                    @NombreMes,
                    @Trimestre,
                    @Anio,
                    @EsFinDeSemana
                );
            END;
            """;

        return ExecuteLoadAsync(
            dates,
            sql,
            (parameters, date) =>
            {
                parameters.Add("@FechaKey", SqlDbType.Int).Value =
                    date.FechaKey;

                parameters.Add("@FechaCompleta", SqlDbType.Date).Value =
                    date.FechaCompleta.Date;

                parameters.Add("@Dia", SqlDbType.TinyInt).Value =
                    date.Dia;

                parameters.Add("@NombreDia", SqlDbType.VarChar, 20).Value =
                    date.NombreDia;

                parameters.Add("@NumeroMes", SqlDbType.TinyInt).Value =
                    date.NumeroMes;

                parameters.Add("@NombreMes", SqlDbType.VarChar, 20).Value =
                    date.NombreMes;

                parameters.Add("@Trimestre", SqlDbType.TinyInt).Value =
                    date.Trimestre;

                parameters.Add("@Anio", SqlDbType.SmallInt).Value =
                    date.Anio;

                parameters.Add("@EsFinDeSemana", SqlDbType.Bit).Value =
                    date.EsFinDeSemana;
            },
            cancellationToken);
    }

    public Task<int> LoadProductsAsync(
        IEnumerable<DimProducto> products,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dim.DimProducto
            SET
                NombreProducto = @NombreProducto,
                Categoria = @Categoria,
                PrecioReferencia = @PrecioReferencia,
                StockReferencia = @StockReferencia
            WHERE ProductoOrigenID = @ProductoOrigenID;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dim.DimProducto
                (
                    ProductoOrigenID,
                    NombreProducto,
                    Categoria,
                    PrecioReferencia,
                    StockReferencia
                )
                VALUES
                (
                    @ProductoOrigenID,
                    @NombreProducto,
                    @Categoria,
                    @PrecioReferencia,
                    @StockReferencia
                );
            END;
            """;

        return ExecuteLoadAsync(
            products,
            sql,
            (parameters, product) =>
            {
                parameters.Add("@ProductoOrigenID", SqlDbType.Int).Value =
                    product.ProductoOrigenID;

                parameters.Add("@NombreProducto", SqlDbType.VarChar, 150).Value =
                    product.NombreProducto;

                parameters.Add("@Categoria", SqlDbType.VarChar, 100).Value =
                    product.Categoria;

                parameters.Add("@PrecioReferencia", SqlDbType.Decimal).Value =
                    product.PrecioReferencia;

                parameters.Add("@StockReferencia", SqlDbType.Int).Value =
                    product.StockReferencia;
            },
            cancellationToken);
    }

    public Task<int> LoadCustomersAsync(
        IEnumerable<DimCliente> customers,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dim.DimCliente
            SET
                Nombre = @Nombre,
                Apellido = @Apellido,
                NombreCompleto = @NombreCompleto,
                Email = @Email,
                Telefono = @Telefono,
                TipoCliente = @TipoCliente,
                SegmentoCliente = @SegmentoCliente
            WHERE ClienteOrigenID = @ClienteOrigenID;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dim.DimCliente
                (
                    ClienteOrigenID,
                    Nombre,
                    Apellido,
                    NombreCompleto,
                    Email,
                    Telefono,
                    TipoCliente,
                    SegmentoCliente
                )
                VALUES
                (
                    @ClienteOrigenID,
                    @Nombre,
                    @Apellido,
                    @NombreCompleto,
                    @Email,
                    @Telefono,
                    @TipoCliente,
                    @SegmentoCliente
                );
            END;
            """;

        return ExecuteLoadAsync(
            customers,
            sql,
            (parameters, customer) =>
            {
                parameters.Add("@ClienteOrigenID", SqlDbType.Int).Value =
                    customer.ClienteOrigenID;

                parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value =
                    customer.Nombre;

                parameters.Add("@Apellido", SqlDbType.VarChar, 100).Value =
                    customer.Apellido;

                parameters.Add("@NombreCompleto", SqlDbType.VarChar, 200).Value =
                    customer.NombreCompleto;

                parameters.Add("@Email", SqlDbType.VarChar, 150).Value =
                    (object?)customer.Email ?? DBNull.Value;

                parameters.Add("@Telefono", SqlDbType.VarChar, 50).Value =
                    (object?)customer.Telefono ?? DBNull.Value;

                parameters.Add("@TipoCliente", SqlDbType.VarChar, 50).Value =
                    customer.TipoCliente;

                parameters.Add("@SegmentoCliente", SqlDbType.VarChar, 50).Value =
                    customer.SegmentoCliente;
            },
            cancellationToken);
    }

    public Task<int> LoadLocationsAsync(
        IEnumerable<DimUbicacion> locations,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dim.DimUbicacion
            SET
                Ciudad = @Ciudad,
                Region = @Region,
                Pais = @Pais
            WHERE CiudadOrigenID = @CiudadOrigenID;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dim.DimUbicacion
                (
                    CiudadOrigenID,
                    Ciudad,
                    Region,
                    Pais
                )
                VALUES
                (
                    @CiudadOrigenID,
                    @Ciudad,
                    @Region,
                    @Pais
                );
            END;
            """;

        return ExecuteLoadAsync(
            locations,
            sql,
            (parameters, location) =>
            {
                parameters.Add("@CiudadOrigenID", SqlDbType.Int).Value =
                    location.CiudadOrigenID;

                parameters.Add("@Ciudad", SqlDbType.VarChar, 100).Value =
                    location.Ciudad;

                parameters.Add("@Region", SqlDbType.VarChar, 100).Value =
                    location.Region;

                parameters.Add("@Pais", SqlDbType.VarChar, 100).Value =
                    location.Pais;
            },
            cancellationToken);
    }

    public Task<int> LoadOrderStatusesAsync(
        IEnumerable<DimEstadoOrden> statuses,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dim.DimEstadoOrden
            SET NombreEstado = @NombreEstado
            WHERE EstadoOrigenID = @EstadoOrigenID;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dim.DimEstadoOrden
                (
                    EstadoOrigenID,
                    NombreEstado
                )
                VALUES
                (
                    @EstadoOrigenID,
                    @NombreEstado
                );
            END;
            """;

        return ExecuteLoadAsync(
            statuses,
            sql,
            (parameters, status) =>
            {
                parameters.Add("@EstadoOrigenID", SqlDbType.Int).Value =
                    status.EstadoOrigenID;

                parameters.Add("@NombreEstado", SqlDbType.VarChar, 50).Value =
                    status.NombreEstado;
            },
            cancellationToken);
    }

    private async Task<int> ExecuteLoadAsync<T>(
        IEnumerable<T> records,
        string sql,
        Action<SqlParameterCollection, T> addParameters,
        CancellationToken cancellationToken)
    {
        await using var connection =
            new SqlConnection(_connectionString);

        await connection.OpenAsync(cancellationToken);

        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(
                cancellationToken);

        try
        {
            await using var command =
                new SqlCommand(sql, connection, transaction);

            var processedRecords = 0;

            foreach (var record in records)
            {
                cancellationToken.ThrowIfCancellationRequested();

                command.Parameters.Clear();

                addParameters(command.Parameters, record);

                await command.ExecuteNonQueryAsync(cancellationToken);

                processedRecords++;
            }

            await transaction.CommitAsync(cancellationToken);

            return processedRecords;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}