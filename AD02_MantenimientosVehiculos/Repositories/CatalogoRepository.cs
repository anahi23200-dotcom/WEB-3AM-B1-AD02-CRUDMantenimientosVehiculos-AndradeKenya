using AD02_MantenimientosVehiculos.Models;
using Microsoft.Data.SqlClient;

namespace AD02_MantenimientosVehiculos.Repositories
{
    public class CatalogoRepository : ICatalogoRepository
    {
        private readonly string _connectionString;

        public CatalogoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
        }

        public async Task<List<Vehiculo>> ObtenerVehiculosAsync()
        {
            var lista = new List<Vehiculo>();

            const string sql = @"
                SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                FROM dbo.Vehiculos
                ORDER BY Placa ASC;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);

            await conexion.OpenAsync();
            await using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Vehiculo
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Placa = reader.GetString(reader.GetOrdinal("Placa")),
                    Marca = reader.GetString(reader.GetOrdinal("Marca")),
                    Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
                    Anio = reader.GetInt32(reader.GetOrdinal("Anio")),
                    Kilometraje = reader.GetInt32(reader.GetOrdinal("Kilometraje"))
                });
            }

            return lista;
        }

        public async Task<List<TipoMantenimiento>> ObtenerTiposMantenimientoAsync()
        {
            var lista = new List<TipoMantenimiento>();

            const string sql = @"
                SELECT Id, Nombre, Descripcion
                FROM dbo.TiposMantenimiento
                ORDER BY Nombre ASC;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);

            await conexion.OpenAsync();
            await using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                    Descripcion = reader.GetString(reader.GetOrdinal("Descripcion"))
                });
            }

            return lista;
        }

        public async Task<bool> ExisteVehiculoAsync(int idVehiculo)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.Vehiculos
                WHERE Id = @IdVehiculo;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdVehiculo", idVehiculo);

            await conexion.OpenAsync();
            var total = Convert.ToInt32(await comando.ExecuteScalarAsync());
            return total > 0;
        }

        public async Task<bool> ExisteTipoMantenimientoAsync(int idTipoMantenimiento)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.TiposMantenimiento
                WHERE Id = @IdTipoMantenimiento;";

            await using var conexion = new SqlConnection(_connectionString);
            await using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@IdTipoMantenimiento", idTipoMantenimiento);

            await conexion.OpenAsync();
            var total = Convert.ToInt32(await comando.ExecuteScalarAsync());
            return total > 0;
        }
    }
}