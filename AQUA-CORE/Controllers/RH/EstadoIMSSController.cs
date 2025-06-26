using AQUA_CORE.Models.GC;
using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.GC
{
    public class EstadoIMSSController : Controller
    {
        private readonly IRepositorioestadoimss repositorioimss;

        public EstadoIMSSController(IRepositorioestadoimss repositorio)
        {
            this.repositorioimss = repositorio;
        }

        // GET: EstadoIMSS
        public async Task<IActionResult> Index()
        {
            var estados = await repositorioimss.ObtenerEstadosIMSSAsync();
            return View(estados);
        }

        // GET: EstadoIMSS/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var estado = await repositorioimss.ObtenerEstadoIMSSPorIdAsync(id);
            if (estado == null)
                return NotFound();

            return View(estado);
        }

        // GET: EstadoIMSS/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new estadoimss());
        }

        // POST: EstadoIMSS/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(estadoimss estado, List<IFormFile> archivos)
        {
            try
            {
                string rutaBase = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Documentos", "EstadoIMSS");

                if (!Directory.Exists(rutaBase))
                    Directory.CreateDirectory(rutaBase);

                List<string> nombresArchivos = new();

                foreach (var archivo in archivos)
                {
                    if (archivo.Length > 0)
                    {
                        string nombreArchivo = Path.GetFileName(archivo.FileName);
                        string rutaCompleta = Path.Combine(rutaBase, nombreArchivo);

                        using var stream = new FileStream(rutaCompleta, FileMode.Create);
                        await archivo.CopyToAsync(stream);

                        nombresArchivos.Add(nombreArchivo);
                    }
                }

                estado.Documento = string.Join(";", nombresArchivos);
                estado.Ruta = "/Documentos/EstadoIMSS/" + string.Join(";/Documentos/EstadoIMSS/", nombresArchivos);

                await repositorioimss.CrearEstadoIMSSAsync(estado);

                TempData["Success"] = "El documento fue registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al guardar el documento: " + ex.Message;
                return View(estado);
            }
        }

        // GET: EstadoIMSS/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var estado = await repositorioimss.ObtenerEstadoIMSSPorIdAsync(id);
            if (estado == null)
                return NotFound();

            return View(estado);
        }

        // POST: EstadoIMSS/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, estadoimss estado, List<IFormFile> archivos)
        {
            if (id != estado.ID)
                return BadRequest();

            try
            {
                string rutaBase = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Documentos", "EstadoIMSS");
                if (!Directory.Exists(rutaBase))
                    Directory.CreateDirectory(rutaBase);

                List<string> nuevosArchivos = new();

                foreach (var archivo in archivos)
                {
                    if (archivo.Length > 0)
                    {
                        string nombreArchivo = Path.GetFileName(archivo.FileName);
                        string rutaCompleta = Path.Combine(rutaBase, nombreArchivo);

                        using var stream = new FileStream(rutaCompleta, FileMode.Create);
                        await archivo.CopyToAsync(stream);

                        nuevosArchivos.Add(nombreArchivo);
                    }
                }

                if (nuevosArchivos.Any())
                {
                    estado.Documento = string.IsNullOrEmpty(estado.Documento)
                        ? string.Join(";", nuevosArchivos)
                        : $"{estado.Documento};{string.Join(";", nuevosArchivos)}";

                    estado.Ruta = string.IsNullOrEmpty(estado.Ruta)
                        ? "/Documentos/EstadoIMSS/" + string.Join(";/Documentos/EstadoIMSS/", nuevosArchivos)
                        : $"{estado.Ruta};/Documentos/EstadoIMSS/{string.Join(";/Documentos/EstadoIMSS/", nuevosArchivos)}";
                }

                await repositorioimss.EditarEstadoIMSSAsync(estado);
                TempData["Success"] = "El documento fue actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al editar: " + ex.Message;
                return View(estado);
            }
        }

        // GET: EstadoIMSS/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var estado = await repositorioimss.ObtenerEstadoIMSSPorIdAsync(id);
            if (estado == null)
                return NotFound();

            return View(estado);
        }

        // POST: EstadoIMSS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await repositorioimss.EliminarEstadoIMSSAsync(id);
            TempData["Success"] = "El documento fue eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
