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
        // GET: Evento/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Evento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Evento evento, List<IFormFile> archivos)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Hay errores en el formulario.";
                return View(evento);
            }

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

            TempData["Success"] = "Evento creado correctamente.";
            return RedirectToAction(nameof(Index));
        }





        // GET: Evento/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var evento = await repositorio.ObtenerEventoPorIdAsync(id);
            if (evento == null)
            {
                return NotFound();
            }
            return View(evento);
        }

        // POST: Evento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Evento evento)
        {
            if (id != evento.IDEv)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(evento);

            await repositorio.EditarEventoAsync(evento);
            return RedirectToAction(nameof(Index));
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
