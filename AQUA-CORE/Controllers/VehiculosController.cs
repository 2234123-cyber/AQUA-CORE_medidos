using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AQUA_CORE.Models;
using AQUA_CORE.Servicios;

namespace AQUA_CORE.Controllers
{
    public class VehiculosController : Controller
    {
        private readonly IRepositorioVehiculos IRepositorioVehiculos;

        // Inyección de dependencias
        public VehiculosController(IRepositorioVehiculos repositorioVehiculos)
        {
            IRepositorioVehiculos = repositorioVehiculos;
        }

        // Mostrar todos los vehículos
        public async Task<IActionResult> Index()
        {
             var vehiculos = await IRepositorioVehiculos.ObtenerListado();
            

            Console.WriteLine($"Número de vehículos encontrados: {vehiculos.Count()}");  // Depuración

            return View(vehiculos);
        }

        // Detalles de un vehículo por su ID
        public async Task<IActionResult> Detalles(int id)
        {
            var vehiculo = await IRepositorioVehiculos.ObtenerPorIdAsync(id);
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
                await IRepositorioVehiculos.CrearAsync(vehiculo);
                return RedirectToAction(nameof(Index)); // Redirige al listado de vehículos si la creación fue exitosa
            }
            catch (Exception ex)
            {
                return View("Error", new { errorMessage = ex.Message });
            }
        }

        // Editar un vehículo existente
     

        // Acción GET: Muestra el formulario de edición con los datos del vehículo
        public async Task<IActionResult> Editar(int id)
        {
            var vehiculo = await IRepositorioVehiculos.ObtenerPorIdAsync(id); // Obtener vehículo por Id
            if (vehiculo == null)
            {
                return NotFound(); // Si no se encuentra, retorna un 404
            }
            return View(vehiculo); // Pasa el modelo con los datos a la vista
        }

        // Acción POST: Guarda los cambios después de la edición
        [HttpPost]
        public async Task<IActionResult> Editar(int id, Vehiculos vehiculo)
        {
            if (id != vehiculo.Id)
            {
                return NotFound(); // Verifica que el ID coincida
            }

            try
            {
                // Llamada al repositorio para actualizar el vehículo
                await IRepositorioVehiculos.ActualizarAsync(vehiculo);

                // Redirige al listado de vehículos después de una actualización exitosa
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // En caso de error, muestra un mensaje en la vista
                return View("Error", new { errorMessage = ex.Message });
            }
        }



        // Eliminar un vehículo por su ID
        public async Task<IActionResult> Eliminar(int id)
        {
            var vehiculo = await IRepositorioVehiculos.ObtenerPorIdAsync(id);
            if (vehiculo == null)
            {
                return NotFound(); // Si no se encuentra el vehículo, retorna un error 404
            }

            // Directamente redirige a la acción de eliminación confirmada
            await IRepositorioVehiculos.EliminarAsync(id);

            return RedirectToAction(nameof(Index)); // Redirige al listado de vehículos después de la eliminación
        }


    }
}
