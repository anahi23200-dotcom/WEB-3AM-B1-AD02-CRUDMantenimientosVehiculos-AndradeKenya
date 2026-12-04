using AD02_MantenimientosVehiculos.Models;

namespace AD02_MantenimientosVehiculos.Repositories
{
    public interface ICatalogoRepository
    {
        Task<List<Vehiculo>> ObtenerVehiculosAsync();
        Task<List<TipoMantenimiento>> ObtenerTiposMantenimientoAsync();
        Task<bool> ExisteVehiculoAsync(int idVehiculo);
        Task<bool> ExisteTipoMantenimientoAsync(int idTipoMantenimiento);
    }
}