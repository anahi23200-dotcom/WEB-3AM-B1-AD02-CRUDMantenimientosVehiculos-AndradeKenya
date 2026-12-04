using AD02_MantenimientosVehiculos.Models;
using AD02_MantenimientosVehiculos.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AD02_MantenimientosVehiculos.Controllers
{
    public class MantenimientosController : Controller
    {
        private static readonly string[] EstadosDisponibles =
        {
            "Pendiente",
            "En proceso",
            "Completado",
            "Cancelado"
        };

        private readonly IMantenimientoService _mantenimientoService;

        public MantenimientosController(IMantenimientoService mantenimientoService)
        {
            _mantenimientoService = mantenimientoService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lista = await _mantenimientoService.ListarAsync();
            ViewBag.Estados = EstadosDisponibles;
            return View(lista);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCatalogosAsync();
            var modelo = new Mantenimiento
            {
                Fecha = DateTime.Today,
                Hora = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, 0),
                Estado = "Pendiente"
            };
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Mantenimiento modelo)
        {
            var resultado = await _mantenimientoService.CrearAsync(modelo);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarCatalogosAsync(modelo.IdVehiculo, modelo.IdTipoMantenimiento);
                return View(modelo);
            }

            TempData["MensajeExito"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var mantenimiento = await _mantenimientoService.ObtenerPorIdAsync(id);
            if (mantenimiento == null)
            {
                TempData["MensajeError"] = "No se encontró el mantenimiento solicitado.";
                return RedirectToAction(nameof(Index));
            }

            await CargarCatalogosAsync(mantenimiento.IdVehiculo, mantenimiento.IdTipoMantenimiento);
            return View(mantenimiento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Mantenimiento modelo)
        {
            if (id != modelo.Id)
            {
                TempData["MensajeError"] = "El identificador del mantenimiento no coincide.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _mantenimientoService.ActualizarAsync(modelo);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                await CargarCatalogosAsync(modelo.IdVehiculo, modelo.IdTipoMantenimiento);
                return View(modelo);
            }

            TempData["MensajeExito"] = string.IsNullOrWhiteSpace(resultado.Mensaje)
              ? "Mantenimiento actualizado correctamente."
              : resultado.Mensaje;
              return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
        {
            var resultado = await _mantenimientoService.CambiarEstadoAsync(id, nuevoEstado);
            if (resultado.Exito)
            {
                TempData["MensajeExito"] = resultado.Mensaje;
            }
            else
            {
                TempData["MensajeError"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _mantenimientoService.EliminarAsync(id);
            if (resultado.Exito)
            {
                TempData["MensajeExito"] = resultado.Mensaje;
            }
            else
            {
                TempData["MensajeError"] = resultado.Mensaje;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCatalogosAsync(int? idVehiculoSeleccionado = null, int? idTipoSeleccionado = null)
        {
            var vehiculos = await _mantenimientoService.ObtenerVehiculosAsync();
            var tipos = await _mantenimientoService.ObtenerTiposMantenimientoAsync();

            ViewBag.Vehiculos = new SelectList(vehiculos, "Id", "Placa", idVehiculoSeleccionado);
            ViewBag.TiposMantenimiento = new SelectList(tipos, "Id", "Nombre", idTipoSeleccionado);
            ViewBag.Estados = new SelectList(EstadosDisponibles);
        }
    }
}