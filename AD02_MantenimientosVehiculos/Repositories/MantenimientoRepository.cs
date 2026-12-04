using AD02_MantenimientosVehiculos.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AD02_MantenimientosVehiculos.Repositories
{
    public class MantenimientoRepository : IMantenimientoRepository
    {
        private readonly string _connectionString;

        public MantenimientoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
        }

        public async Task<List<Mantenimiento>> ListarTodosAsync()
        {
            var lista = new List<Mantenimiento>();

            const string sql = @"
                SELECT 
                    m.Id,
                    m.IdVehiculo,
                    v.Placa AS PlacaVehiculo,
                    m.IdTipoMantenimiento,
                    tm.Nombre AS NombreTipoMantenimiento,
                    m.Fecha,
                    m.Hora,
                    m.Kilometraje,
                    m.Estado,
                    m.Observaciones
                FROM dbo.Mantenimientos m
                INNER JOIN dbo.Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN dbo.TiposMantenimiento tm ON m.IdTipoMantenimiento = tm.Id
                ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);

            await conexion.OpenAsync();
            await using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(MapearMantenimiento(reader));
            }

            return lista;
        }

        public async Task<Mantenimiento?> ObtenerPorIdAsync(int id)
        {
            const string sql = @"
                SELECT 
                    m.Id,
                    m.IdVehiculo,
                    v.Placa AS PlacaVehiculo,
                    m.IdTipoMantenimiento,
                    tm.Nombre AS NombreTipoMantenimiento,
                    m.Fecha,
                    m.Hora,
                    m.Kilometraje,
                    m.Estado,
                    m.Observaciones
                FROM dbo.Mantenimientos m
                INNER JOIN dbo.Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN dbo.TiposMantenimiento tm ON m.IdTipoMantenimiento = tm.Id
                WHERE m.Id = @Id;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await conexion.OpenAsync();
            await using var reader = await comando.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapearMantenimiento(reader);
            }

            return null;
        }

        public async Task<int> CrearAsync(Mantenimiento mantenimiento)
        {
            const string sql = @"
                INSERT INTO dbo.Mantenimientos
                    (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                VALUES
                    (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = mantenimiento.IdVehiculo;
            comando.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = mantenimiento.IdTipoMantenimiento;
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = mantenimiento.Fecha.Date;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = mantenimiento.Hora;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = mantenimiento.Kilometraje;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 40).Value = mantenimiento.Estado;
            comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value =
                string.IsNullOrWhiteSpace(mantenimiento.Observaciones)
                    ? DBNull.Value
                    : mantenimiento.Observaciones.Trim();

            await conexion.OpenAsync();
            var resultado = await comando.ExecuteScalarAsync();
            return resultado != null && resultado != DBNull.Value ? Convert.ToInt32(resultado) : 0;
        }

        public async Task<bool> ActualizarAsync(Mantenimiento mantenimiento)
        {
            const string sql = @"
                UPDATE dbo.Mantenimientos
                SET
                    IdVehiculo = @IdVehiculo,
                    IdTipoMantenimiento = @IdTipoMantenimiento,
                    Fecha = @Fecha,
                    Hora = @Hora,
                    Kilometraje = @Kilometraje,
                    Estado = @Estado,
                    Observaciones = @Observaciones
                WHERE Id = @Id;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = mantenimiento.Id;
            comando.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = mantenimiento.IdVehiculo;
            comando.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = mantenimiento.IdTipoMantenimiento;
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = mantenimiento.Fecha.Date;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = mantenimiento.Hora;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = mantenimiento.Kilometraje;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 40).Value = mantenimiento.Estado;
            comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value =
                string.IsNullOrWhiteSpace(mantenimiento.Observaciones)
                    ? DBNull.Value
                    : mantenimiento.Observaciones.Trim();

            await conexion.OpenAsync();
            var filasAfectadas = await comando.ExecuteNonQueryAsync();
            return filasAfectadas > 0;
        }

        public async Task<bool> CambiarEstadoAsync(int id, string nuevoEstado)
        {
            const string sql = @"
                UPDATE dbo.Mantenimientos
                SET Estado = @Estado
                WHERE Id = @Id;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 40).Value = nuevoEstado;

            await conexion.OpenAsync();
            var filasAfectadas = await comando.ExecuteNonQueryAsync();
            return filasAfectadas > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            const string sql = @"
                DELETE FROM dbo.Mantenimientos
                WHERE Id = @Id;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await conexion.OpenAsync();
            var filasAfectadas = await comando.ExecuteNonQueryAsync();
            return filasAfectadas > 0;
        }

        private static Mantenimiento MapearMantenimiento(SqlDataReader reader)
        {
            var ordObservaciones = reader.GetOrdinal("Observaciones");

            return new Mantenimiento
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                IdVehiculo = reader.GetInt32(reader.GetOrdinal("IdVehiculo")),
                PlacaVehiculo = reader.GetString(reader.GetOrdinal("PlacaVehiculo")),
                IdTipoMantenimiento = reader.GetInt32(reader.GetOrdinal("IdTipoMantenimiento")),
                NombreTipoMantenimiento = reader.GetString(reader.GetOrdinal("NombreTipoMantenimiento")),
                Fecha = reader.GetDateTime(reader.GetOrdinal("Fecha")),
                Hora = reader.GetTimeSpan(reader.GetOrdinal("Hora")),
                Kilometraje = reader.GetInt32(reader.GetOrdinal("Kilometraje")),
                Estado = reader.GetString(reader.GetOrdinal("Estado")),
                Observaciones = reader.IsDBNull(ordObservaciones) ? null : reader.GetString(ordObservaciones)
            };
        }
    }
}