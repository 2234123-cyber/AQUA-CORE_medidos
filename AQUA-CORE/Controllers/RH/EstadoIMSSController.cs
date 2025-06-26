using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AQUA_CORE.Controllers.GC
{
    public class EstadoIMSSController : Controller
    {
        private readonly IRepositorioestadoimss repositorioimss;

        public EstadoIMSSController(IRepositorioestadoimss repositorio)
        {
            this.repositorioimss = repositorio;
        }

        private void PrepararListasMesesYAnios(string mesSeleccionado = null, int? annoSeleccionado = null)
        {
            var meses = new List<SelectListItem>
            {
                new("Enero", "Enero"),
                new("Febrero", "Febrero"),
                new("Marzo", "Marzo"),
                new("Abril", "Abril"),
                new("Mayo", "Mayo"),
                new("Junio", "Junio"),
                new("Julio", "Julio"),
                new("Agosto", "Agosto"),
                new("Septiembre", "Septiembre"),
                new("Octubre", "Octubre"),
                new("Noviembre", "Noviembre"),
                new("Diciembre", "Diciembre")
            };

            ViewBag.Mes = new SelectList(meses, "Value", "Text", mesSeleccionado ?? "Enero");

            var annoActual = DateTime.Now.Year;
            var años = Enumerable.Range(annoActual - 5, 7)
                                 .Select(a => new SelectListItem { Text = a.ToString(), Value = a.ToString() })
                                 .ToList();

            ViewBag.Anno = new SelectList(años, "Value", "Text", annoSeleccionado ?? annoActual);
        }

        public async Task<IActionResult> Index()
        {
            var estados = await repositorioimss.ObtenerEstadosIMSSAsync();
            return View(estados);
        }

        public async Task<IActionResult> Details(int id)
        {
            var estado = await repositorioimss.ObtenerEstadoIMSSPorIdAsync(id);
            if (estado == null) return NotFound();
            return View(estado);
        }

        [HttpGet]
        public IActionResult Create()
        {
            PrepararListasMesesYAnios();
            return View(new estadoimss());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(estadoimss GC, IFormFile Documento)
        {
            try
            {
                if (Documento != null && Documento.Length > 0)
                {
                    var nombreArchivo = Path.GetFileName(Documento.FileName);
                    var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EstadoIMSS");
                    Directory.CreateDirectory(rutaCarpeta);
                    var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using var stream = new FileStream(rutaCompleta, FileMode.Create);
                    await Documento.CopyToAsync(stream);

                    GC.Documento = nombreArchivo;
                    GC.Ruta = $"/EstadoIMSS/{nombreArchivo}";
                }

                await repositorioimss.CrearEstadoIMSSAsync(GC);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el estado IMSS: {ex.Message}");
                PrepararListasMesesYAnios(GC.Mes, GC.Año);
                return View(GC);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var estado = await repositorioimss.ObtenerEstadoIMSSPorIdAsync(id);
            if (estado == null) return NotFound();

            PrepararListasMesesYAnios(estado.Mes, estado.Año);
            return View(estado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(estadoimss GC, IFormFile Documento)
        {
            try
            {
                if (Documento != null && Documento.Length > 0)
                {
                    var nombreArchivo = Path.GetFileName(Documento.FileName);
                    var rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EstadoIMSS");
                    Directory.CreateDirectory(rutaCarpeta);
                    var rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using var stream = new FileStream(rutaCompleta, FileMode.Create);
                    await Documento.CopyToAsync(stream);

                    GC.Documento = nombreArchivo;
                    GC.Ruta = $"/EstadoIMSS/{nombreArchivo}";
                }

                await repositorioimss.EditarEstadoIMSSAsync(GC);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar: {ex.Message}");
                PrepararListasMesesYAnios(GC.Mes, GC.Año);
                return View(GC);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var estado = await repositorioimss.ObtenerEstadoIMSSPorIdAsync(id);
            if (estado == null) return NotFound();
            return View(estado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection form)
        {
            try
            {
                await repositorioimss.EliminarEstadoIMSSAsync(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar: {ex.Message}");
                return View();
            }
        }
    }
}
