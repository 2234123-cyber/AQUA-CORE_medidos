using AQUA_CORE.Models.GC;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace AQUA_CORE.Controllers.GC
{
    public class EventoController : Controller
    {
        private readonly IRepositorioGC repositorio;

        public EventoController(IRepositorioGC repositorio)
        {
            this.repositorio = repositorio;
        }

        // GET: Evento
        public async Task<IActionResult> Index()
        {
            var eventos = await repositorio.ObtenerEventosAsync();
            return View(eventos);
        }

        // GET: Evento/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var evento = await repositorio.ObtenerEventoPorIdAsync(id);
            if (evento == null)
            {
                return NotFound();
            }
            return View(evento);
        }

        // GET: Evento/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Evento { FechaRegistro = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evento evento, List<IFormFile> archivos)
        {
            try
            {
                // Carpeta física donde se guardarán los archivos
                string rutaBase = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Documentos", "Eventos");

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

                evento.Documento = string.Join(";", nombresArchivos);
                evento.Ruta = "/Documentos/Eventos/" + string.Join(";/Documentos/Eventos/", nombresArchivos);
                evento.FechaRegistro = DateTime.Now;
                evento.Creadopor ??= "Sistema";

                await repositorio.CrearEventoAsync(evento);

                TempData["Success"] = "El evento se registró correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al guardar el evento: " + ex.Message;
                return View(evento);
            }
        }




        // GET: Evento/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var evento = await repositorio.ObtenerEventoPorIdAsync(id);
            if (evento == null)
            {
                return NotFound();
            }
            return View(evento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Evento evento, List<IFormFile> archivos)
        {
            if (id != evento.IDEv)
                return BadRequest();

            try
            {
                string rutaBase = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Documentos", "Eventos");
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
                    evento.Documento = string.IsNullOrEmpty(evento.Documento)
                        ? string.Join(";", nuevosArchivos)
                        : $"{evento.Documento};{string.Join(";", nuevosArchivos)}";

                    evento.Ruta = string.IsNullOrEmpty(evento.Ruta)
                        ? "/Documentos/Eventos/" + string.Join(";/Documentos/Eventos/", nuevosArchivos)
                        : $"{evento.Ruta};/Documentos/Eventos/{string.Join(";/Documentos/Eventos/", nuevosArchivos)}";
                }

                await repositorio.EditarEventoAsync(evento);
                TempData["Success"] = "El evento fue actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al editar el evento: " + ex.Message;
                return View(evento);
            }
        }


        // GET: Evento/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var evento = await repositorio.ObtenerEventoPorIdAsync(id);
            if (evento == null)
            {
                return NotFound();
            }
            return View(evento);
        }

        // POST: Evento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await repositorio.EliminarEventoAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
