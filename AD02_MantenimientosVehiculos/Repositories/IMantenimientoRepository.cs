using AD02_MantenimientosVehiculos.Models;

namespace AD02_MantenimientosVehiculos.Repositories
{
    public interface IMantenimientoRepository
    {
        Task<List<Mantenimiento>> ListarTodosAsync();
        Task<Mantenimiento?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(Mantenimiento mantenimiento);
        Task<bool> ActualizarAsync(Mantenimiento mantenimiento);
        Task<bool> CambiarEstadoAsync(int id, string nuevoEstado);
        Task<bool> EliminarAsync(int id);
    }
}