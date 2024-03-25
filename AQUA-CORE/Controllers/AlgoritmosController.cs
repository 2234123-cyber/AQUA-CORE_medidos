using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers
{
    public class AlgoritmosController : Controller
    {

        private readonly IRepositorioAlgoritmos repositorioalgoritmos;
        private const string MIMETYPE_PDF = "application/pdf";


        public AlgoritmosController(IRepositorioAlgoritmos repoitorioAlgoritmos)
        {

            this.repositorioalgoritmos = repoitorioAlgoritmos;
        }

        public async Task<IActionResult> Index(string sortOrder, string currentFilter, string searchString, int page = 1, int pageSize = 10)
        {
            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente. Se obtiene una lista y se trabaja esa lista para poder pasarla a la vista con paginado
            var listadoRegion = await repositorioalgoritmos.ObtenerListado();

            var ElementosPag = listadoRegion.Skip((page - 1) * pageSize).Take(pageSize);


            //Paginación
            // DROPDOWNLIST FOR UPDATING PAGE SIZE
            int count = listadoRegion.OrderBy(e => e.clave).Count(); // Total number of elements


            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(ElementosPag);

        }

        public async Task<IActionResult> Crear()
        {

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Crear(Algoritmos modeloAlgoritmos)
        {
            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmos);
            }

            //Hacemos uso de la instacia de la interfaz, declarada en el constructor del controller y hacemos invocación al método correspondiente
            /*await*/
            repositorioalgoritmos.CrearAsync(modeloAlgoritmos);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Editar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ruta = await repositorioalgoritmos.ObtenerDetalleAsync(id);

            if (ruta == null)
            {
                return NotFound();
            }

            return View(ruta);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, Algoritmos modeloAlgoritmo)
        {
            if (id != modeloAlgoritmo.clave)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modeloAlgoritmo);
            }

            await repositorioalgoritmos.ModificarAsync(modeloAlgoritmo);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detalles(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaDetalle = await repositorioalgoritmos.ObtenerDetalleAsync(id);

            if (rutaDetalle == null)
            {
                return NotFound();
            }

            return View(rutaDetalle);
        }

        public async Task<IActionResult> Eliminar(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            await repositorioalgoritmos.EliminarAsync(id);

            return RedirectToAction("Index");
        }




        public async Task<IActionResult> GenerarInformePDF()
        {
            try
            {
                var pdfBytes = await repositorioalgoritmos.GenerarInformePDF();
                if (pdfBytes != null)
                {
                    return File(pdfBytes, MIMETYPE_PDF, "Informe_Algoritmos.pdf");
                }
                else
                {
                    // Manejar caso en el que no se pudo generar el PDF
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al generar informe PDF: {ex.Message}");
                return Problem("Error al generar informe PDF");
            }
        }


    }

}
    

