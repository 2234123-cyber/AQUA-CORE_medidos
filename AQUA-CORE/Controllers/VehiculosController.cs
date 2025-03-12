using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;

namespace AQUA_CORE.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly IRepositorioVehiculos _repositorioVehiculos;

        // Inyección de dependencias
        public VehiculosController(IRepositorioVehiculos repositorioVehiculos)
        {
            _repositorioVehiculos = repositorioVehiculos;
        }

        // Mostrar todos los vehículos
        public async Task<IActionResult> Index()
        {
            var vehiculos = await _repositorioVehiculos.ObtenerListado();
            if (vehiculos == null || !vehiculos.Any())
            {
                // Si no hay vehículos o la lista está vacía, mostrar mensaje de error o redirigir
                return View("Error");  // O cualquier otra acción que desees hacer
            }

            Console.WriteLine($"Número de vehículos encontrados: {vehiculos.Count()}");  // Depuración

            return View(vehiculos);
        }

        // Detalles de un vehículo por su ID
        public async Task<IActionResult> Detalles(int id)
        {
            var vehiculo = await _repositorioVehiculos.ObtenerPorIdAsync(id);
            if (vehiculo == null)
            {
                return NotFound();
            }
            return View(vehiculo);
        }

        // Crear un nuevo vehículo
        // Mostrar la vista para crear un nuevo vehículo
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Vehiculos vehiculo)
        {
            try
            {
                // Creamos el vehículo sin verificar ModelState
                await _repositorioVehiculos.CrearAsync(vehiculo);
                return RedirectToAction(nameof(Index)); // Redirige al listado de vehículos si la creación fue exitosa
            }
            catch (Exception ex)
            {
                return View("Error", new { errorMessage = ex.Message });
            }
        }

        // Editar un vehículo existente
        public async Task<IActionResult> Editar(int id)
        {
            var vehiculo = await _repositorioVehiculos.ObtenerPorIdAsync(id);
            if (vehiculo == null)
            {
                return NotFound();
            }
            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Vehiculos vehiculo)
        {
            if (id != vehiculo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _repositorioVehiculos.ActualizarAsync(vehiculo);
                return RedirectToAction(nameof(Index));
            }
            return View(vehiculo);
        }

        // Eliminar un vehículo por su ID
        public async Task<IActionResult> Eliminar(int id)
        {
            var vehiculo = await _repositorioVehiculos.ObtenerPorIdAsync(id);
            if (vehiculo == null)
            {
                return NotFound();
            }
            return View(vehiculo);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            await _repositorioVehiculos.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
