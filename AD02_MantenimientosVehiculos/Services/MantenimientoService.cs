using AD02_MantenimientosVehiculos.Models;
using AD02_MantenimientosVehiculos.Repositories;

namespace AD02_MantenimientosVehiculos.Services
{
    public class MantenimientoService : IMantenimientoService
    {
        private static readonly HashSet<string> EstadosPermitidos = new(StringComparer.OrdinalIgnoreCase)
        {
            "Pendiente",
            "En proceso",
            "Completado",
            "Cancelado"
        };

        private readonly IMantenimientoRepository _mantenimientoRepository;
        private readonly ICatalogoRepository _catalogoRepository;

        public MantenimientoService(
            IMantenimientoRepository mantenimientoRepository,
            ICatalogoRepository catalogoRepository)
        {
            _mantenimientoRepository = mantenimientoRepository;
            _catalogoRepository = catalogoRepository;
        }

        public async Task<List<Mantenimiento>> ListarAsync()
        {
            return await _mantenimientoRepository.ListarTodosAsync();
        }

        public async Task<Mantenimiento?> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return await _mantenimientoRepository.ObtenerPorIdAsync(id);
        }

        public async Task<ResultadoServicio> CrearAsync(Mantenimiento mantenimiento)
        {
            var errorValidacion = await ValidarMantenimientoAsync(mantenimiento);
            if (errorValidacion != null)
            {
                return new ResultadoServicio(false, errorValidacion);
            }

            mantenimiento.Estado = mantenimiento.Estado.Trim();
            mantenimiento.Observaciones = string.IsNullOrWhiteSpace(mantenimiento.Observaciones)
                ? null
                : mantenimiento.Observaciones.Trim();

            var nuevoId = await _mantenimientoRepository.CrearAsync(mantenimiento);
            if (nuevoId <= 0)
            {
                return new ResultadoServicio(false, "No fue posible registrar el mantenimiento en la base de datos.");
            }

            return new ResultadoServicio(true, "Mantenimiento registrado correctamente.", nuevoId);
        }

        public async Task<ResultadoServicio> ActualizarAsync(Mantenimiento mantenimiento)
        {
            if (mantenimiento.Id <= 0)
            {
                return new ResultadoServicio(false, "El identificador del mantenimiento no es válido.");
            }

            var existente = await _mantenimientoRepository.ObtenerPorIdAsync(mantenimiento.Id);
            if (existente == null)
            {
                return new ResultadoServicio(false, "El mantenimiento que intenta actualizar no existe.");
            }

            var errorValidacion = await ValidarMantenimientoAsync(mantenimiento);
            if (errorValidacion != null)
            {
                return new ResultadoServicio(false, errorValidacion);
            }

            mantenimiento.Estado = mantenimiento.Estado.Trim();
            mantenimiento.Observaciones = string.IsNullOrWhiteSpace(mantenimiento.Observaciones)
                ? null
                : mantenimiento.Observaciones.Trim();

            var actualizado = await _mantenimientoRepository.ActualizarAsync(mantenimiento);
            if (!actualizado)
            {
                return new ResultadoServicio(false, "No se pudieron guardar los cambios del mantenimiento.");
            }

            return new ResultadoServicio(true, "Mantenimiento actualizado correctamente.", mantenimiento.Id);
        }

        public async Task<ResultadoServicio> CambiarEstadoAsync(int id, string nuevoEstado)
        {
            if (id <= 0)
            {
                return new ResultadoServicio(false, "El identificador del mantenimiento no es válido.");
            }

            if (string.IsNullOrWhiteSpace(nuevoEstado) || !EstadosPermitidos.Contains(nuevoEstado.Trim()))
            {
                return new ResultadoServicio(false, "Debe seleccionar un estado válido para el mantenimiento.");
            }

            var existente = await _mantenimientoRepository.ObtenerPorIdAsync(id);
            if (existente == null)
            {
                return new ResultadoServicio(false, "El mantenimiento seleccionado no existe.");
            }

            var cambiado = await _mantenimientoRepository.CambiarEstadoAsync(id, nuevoEstado.Trim());
            if (!cambiado)
            {
                return new ResultadoServicio(false, "No fue posible actualizar el estado del mantenimiento.");
            }

            return new ResultadoServicio(true, "Estado del mantenimiento actualizado correctamente.", id);
        }

        public async Task<ResultadoServicio> EliminarAsync(int id)
        {
            if (id <= 0)
            {
                return new ResultadoServicio(false, "El identificador del mantenimiento no es válido.");
            }

            var eliminado = await _mantenimientoRepository.EliminarAsync(id);
            if (!eliminado)
            {
                return new ResultadoServicio(false, "No se encontró el mantenimiento para eliminar o no pudo eliminarse.");
            }

            return new ResultadoServicio(true, "Mantenimiento eliminado correctamente.", id);
        }

        public async Task<List<Vehiculo>> ObtenerVehiculosAsync()
        {
            return await _catalogoRepository.ObtenerVehiculosAsync();
        }

        public async Task<List<TipoMantenimiento>> ObtenerTiposMantenimientoAsync()
        {
            return await _catalogoRepository.ObtenerTiposMantenimientoAsync();
        }

        private async Task<string?> ValidarMantenimientoAsync(Mantenimiento mantenimiento)
        {
            if (mantenimiento == null)
            {
                return "Los datos del mantenimiento son obligatorios.";
            }

            if (mantenimiento.IdVehiculo <= 0)
            {
                return "Debe seleccionar un vehículo.";
            }

            if (mantenimiento.IdTipoMantenimiento <= 0)
            {
                return "Debe seleccionar un tipo de mantenimiento.";
            }

            if (mantenimiento.Fecha == default || mantenimiento.Fecha.Year < 1950 || mantenimiento.Fecha.Year > 2100)
            {
                return "Debe ingresar una fecha válida.";
            }

            if (mantenimiento.Hora < TimeSpan.Zero || mantenimiento.Hora >= TimeSpan.FromHours(24))
            {
                return "Debe ingresar una hora válida.";
            }

            if (mantenimiento.Kilometraje < 0)
            {
                return "El kilometraje no puede ser negativo.";
            }

            if (string.IsNullOrWhiteSpace(mantenimiento.Estado) || !EstadosPermitidos.Contains(mantenimiento.Estado.Trim()))
            {
                return "Debe seleccionar un estado válido.";
            }

            var existeVehiculo = await _catalogoRepository.ExisteVehiculoAsync(mantenimiento.IdVehiculo);
            if (!existeVehiculo)
            {
                return "El vehículo seleccionado no existe en la base de datos.";
            }

            var existeTipo = await _catalogoRepository.ExisteTipoMantenimientoAsync(mantenimiento.IdTipoMantenimiento);
            if (!existeTipo)
            {
                return "El tipo de mantenimiento seleccionado no existe en la base de datos.";
            }

            return null;
        }
    }
}