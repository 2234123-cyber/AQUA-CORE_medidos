using AQUA_CORE.Models.GC;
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
            DateTime hoy = DateTime.Now;
            int annohoy = annoSeleccionado ?? hoy.Year;
            string meshoy = mesSeleccionado ?? hoy.Month.ToString();

            var MesLst = new List<SelectListItem>
    {
        new SelectListItem { Text = "Enero", Value = "1" },
        new SelectListItem { Text = "Febrero", Value = "2" },
        new SelectListItem { Text = "Marzo", Value = "3" },
        new SelectListItem { Text = "Abril", Value = "4" },
        new SelectListItem { Text = "Mayo", Value = "5" },
        new SelectListItem { Text = "Junio", Value = "6" },
        new SelectListItem { Text = "Julio", Value = "7" },
        new SelectListItem { Text = "Agosto", Value = "8" },
        new SelectListItem { Text = "Septiembre", Value = "9" },
        new SelectListItem { Text = "Octubre", Value = "10" },
        new SelectListItem { Text = "Noviembre", Value = "11" },
        new SelectListItem { Text = "Diciembre", Value = "12" }
    };

            ViewBag.Mes = new SelectList(MesLst, "Value", "Text", meshoy);

            var AnnoLst = new List<SelectListItem>();
            for (int i = annohoy - 5; i <= annohoy + 1; i++)
            {
                AnnoLst.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
            }

            ViewBag.Anno = new SelectList(AnnoLst, "Value", "Int", annohoy);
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
            PrepararListasMesesYAnios(); // Prepara listas
            return View(new estadoimss());
        }


        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(estadoimss GC, IFormFile Documento)
        {
            try
            {
                if (Documento != null && Documento.Length > 0)
                {
                    string nombreArchivo = Path.GetFileName(Documento.FileName);
                    string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EstadoIMSS");

                    if (!Directory.Exists(rutaCarpeta))
                    {
                        Directory.CreateDirectory(rutaCarpeta);
                    }

                    string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await Documento.CopyToAsync(stream);
                    }

                    GC.Documento = nombreArchivo;
                    GC.Ruta = $"/EstadoIMSS/{nombreArchivo}";
                }

                await repositorioimss.CrearEstadoIMSSAsync(GC);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el estado IMSS: {ex.Message}");

                // Volver a cargar listas usando el valor de GC
                PrepararListasMesesYAnios(GC.Mes, GC.Año);
                return View(GC);
            }
        }



        // GET: EstadoIMSS/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var estadoimms = await repositorioimss.ObtenerEstadoIMSSPorIdAsync(id);
            if (estadoimms == null)
            {
                return NotFound();
            }
            return View(estadoimms);
        }

        // POST: EstadoIMSS/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(estadoimss GC, IFormFile Documento)
        {


            try
            {
                if (Documento != null && Documento.Length > 0)
                {

                    string nombreArchivo = Path.GetFileName(Documento.FileName);
                    string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "EstadoIMSS");

                    if (!Directory.Exists(rutaCarpeta))
                    {
                        Directory.CreateDirectory(rutaCarpeta);
                    }

                    string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await Documento.CopyToAsync(stream);
                    }

                    GC.Documento = nombreArchivo;
                    GC.Ruta = $"/EstadoIMSS/{nombreArchivo}"; // Ruta relativa
                }


                await repositorioimss.EditarEstadoIMSSAsync(GC);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear la correspondencia: {ex.Message}");


                return View(GC);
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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, IFormCollection collection)
        {
            try
            {
                await repositorioimss.EliminarEstadoIMSSAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el estado de imms: {ex.Message}");
                return View();
            }
        }
    }
}
