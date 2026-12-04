using AD02_MantenimientosVehiculos.Models;

namespace AD02_MantenimientosVehiculos.Services
{
    public record ResultadoServicio(bool Exito, string Mensaje, int? IdGenerado = null);

    public interface IMantenimientoService
    {
        Task<List<Mantenimiento>> ListarAsync();
        Task<Mantenimiento?> ObtenerPorIdAsync(int id);
        Task<ResultadoServicio> CrearAsync(Mantenimiento mantenimiento);
        Task<ResultadoServicio> ActualizarAsync(Mantenimiento mantenimiento);
        Task<ResultadoServicio> CambiarEstadoAsync(int id, string nuevoEstado);
        Task<ResultadoServicio> EliminarAsync(int id);
        Task<List<Vehiculo>> ObtenerVehiculosAsync();
        Task<List<TipoMantenimiento>> ObtenerTiposMantenimientoAsync();
    }
}