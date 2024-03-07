using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class SectoresController : Controller
    {
        private readonly IRepositorioSectores repositoriosectores;

        public SectoresController(IRepositorioSectores repositoriosectores)
        {
            //connectionString = configuration.GetConnectionString("ConexionMySql");
            this.repositoriosectores = repositoriosectores;
        }


        //Funcion del controller
        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoSectores = await repositoriosectores.ObtenerListado();

            var ElementosPag = listadoSectores.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoSectores.OrderBy(e => e.claveSec).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {


            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Sectores modeloSectores)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloSectores);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            //await --> opcional sino retirar
            await repositoriosectores.CrearAsync(modeloSectores);

            return RedirectToAction("Index");
        }

    }
}