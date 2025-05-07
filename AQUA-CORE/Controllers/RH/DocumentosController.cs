using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace AQUA_CORE.Controllers.RH
{
    public class DocumentosController : Controller
    {
        private readonly IRepositorioDocumentos _repositorioDocumentos;
        private readonly IRepositorioEmpleado _repositorioEmpleado;

        public DocumentosController(IRepositorioDocumentos repositorioDocumentos, IRepositorioEmpleado repositorioEmpleado)
        {
            _repositorioDocumentos = repositorioDocumentos;
            _repositorioEmpleado = repositorioEmpleado;
        }

        [HttpGet("RH/Documentos/Documentos")]
        public async Task<IActionResult> Documentos(int? page, int id_empleado)
        {
            var documentos = await _repositorioDocumentos.ObtenerListado(id_empleado);

            int pageSize = 10; // Número de elementos por página
            int pageNumber = page ?? 1; // Número de página actual, por defecto la primera

            var pagedDocumentos = documentos
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.id_empleado = id_empleado;
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(documentos.Count() / (double)pageSize);

            return View(pagedDocumentos);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int id_empleado)
        {
            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(id_empleado);
            ViewBag.id_empleado = id_empleado;
            ViewBag.nombre_empleado = empleado.nombre_completo;
            if (empleado == null)
            {
                return NotFound();
            }
            Documento documento = new Documento
            {
                id_empleado = id_empleado,
            };

            return View(documento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Documento documento, IFormFile archivo)
        {
            try
            {
                if (documento.fecha_subida == null)
                {
                    documento.fecha_subida = DateTime.Now;
                }
                if (archivo != null && archivo.Length > 0)
                {
                    string carpeta = "DocumentosAdd";
                    string nombreArchivo = Path.GetFileName(archivo.FileName);
                    string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", carpeta);

                    if (!Directory.Exists(rutaCarpeta))
                    {
                        Directory.CreateDirectory(rutaCarpeta);
                    }

                    string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await archivo.CopyToAsync(stream);
                    }

                    documento.archivo = nombreArchivo;
                    documento.ruta = $"/{carpeta}/{nombreArchivo}"; // ruta relativa para poder acce

                }
                await _repositorioDocumentos.CrearAsync(documento);
                return Redirect(Url.Action("Detalles", "RH", new { id = documento.id_empleado }) + "#documento");

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al crear el curso: {ex.Message}");
                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(documento.id_empleado);
                ViewBag.id_empleado = documento.id_empleado;
                ViewBag.nombre_empleado = empleado?.nombre_completo;
                return View(documento);
            }
        }

        [HttpGet("RH/Documentos/Descargar/{id}")]
        public async Task<IActionResult> Descargar(int id)
        {
            var document = await _repositorioDocumentos.ObtenerPorIdAsync(id); // Ajusta esto según tu repositorio

            if (document == null || string.IsNullOrEmpty(document.ruta))
            {
                return NotFound("Archivo no encontrado");
            }

            var rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "DocumentosAdd", document.archivo);

            if (!System.IO.File.Exists(rutaFisica))
            {
                return NotFound("El archivo no existe físicamente.");
            }

            var bytes = await System.IO.File.ReadAllBytesAsync(rutaFisica);

            // Detectar el tipo de contenido MIME según la extensión
            var tipoContenido = ObtenerTipoMime(document.archivo);
            var nombreDescarga = document.archivo;

            return File(bytes, tipoContenido, nombreDescarga);
        }

        // Método auxiliar para obtener el tipo MIME
        private string ObtenerTipoMime(string nombreArchivo)
        {
            var extension = Path.GetExtension(nombreArchivo).ToLowerInvariant();

            return extension switch
            {
                ".pdf" => "application/pdf",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                ".svg" => "image/svg+xml",
                ".txt" => "text/plain",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream", // Tipo genérico para archivos desconocidos
            };
        }


        [HttpGet("~/Documentos/SubirArchivos/{id}")]
        public async Task<IActionResult> SubirArchivos(int id)
        {
            var document = await _repositorioDocumentos.ObtenerPorIdAsync(id);

            if (document == null)
                return NotFound();

            ViewBag.TituloCurso = document.tipo;
            return View(document); // Puedes usar un modelo simple si solo necesitas el ID
        }
        [HttpPost("~/Documentos/SubirArchivos/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirArchivos(int id, IFormFile archivo)
        {
            var document = await _repositorioDocumentos.ObtenerPorIdAsync(id);

            if (document == null)
                return NotFound();

            if (archivo != null && archivo.Length > 0)
            {
                string carpeta = "DocumentosAdd";
                string nombreArchivo = $"Documento_{id}_{Path.GetFileName(archivo.FileName)}";
                string rutaCarpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", carpeta);

                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }

                string rutaCompleta = Path.Combine(rutaCarpeta, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }
                document.archivo = nombreArchivo;
                document.ruta = $"/{carpeta}/{nombreArchivo}";

                await _repositorioDocumentos.ModificarAsync(document);
            }

            return Redirect(Url.Action("Detalles", "RH", new { id = document.id_empleado }) + "#documentos");
        }

        [HttpPost("~/Documentos/EliminarArchivoConfirmado")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarArchivoConfirmado(int id)
        {
            var document = await _repositorioDocumentos.ObtenerPorIdAsync(id);
            if (document == null)
                return NotFound();

            if (!string.IsNullOrEmpty(document.archivo))
            {
                string nombreArchivo = Path.GetFileName(document.archivo); // asegurarse de que no venga con ruta

                var rutaArchivo = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Documentos" +
                    "Add", nombreArchivo);

                if (System.IO.File.Exists(rutaArchivo))
                {
                    System.IO.File.Delete(rutaArchivo);
                }

                document.archivo = null;
                document.ruta = null;

                await _repositorioDocumentos.ModificarAsync(document);
            }

            return Redirect(Url.Action("Detalles", "RH", new { id = document.id_empleado }) + "#documento");
        }

        [HttpGet("~/Documentos/Details/{id_documento}")]
        public async Task<IActionResult> Details(int id_documento)
        {
            var document = await _repositorioDocumentos.ObtenerDetalleAsync(id_documento);

            if (document == null)
            {
                return NotFound();
            }

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(document.id_empleado);
            if (empleado == null)
            {
                ViewBag.empleado = "Empleado no encontrado";
            }
            else
            {
                ViewBag.empleado = empleado.nombre_completo;
            }

            return View(document); 
        }

        [HttpGet("~/Documentos/Edit/{id_documento}")]
        public async Task<IActionResult> Edit(int id_documento)
        {
            var documento = await _repositorioDocumentos.ObtenerDetalleAsync(id_documento);
            if (documento == null)
                return NotFound();

            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(documento.id_empleado);
            ViewBag.empleado = empleado?.nombre_completo ?? "Empleado no encontrado";

            // Solo pasamos lo necesario para editar el tipo
            var model = new Documento
            {
                id_documento = documento.id_documento,
                tipo = documento.tipo,
                id_empleado = documento.id_empleado
            };

            return View(model);
        }

        [HttpPost("~/Documentos/Edit/{id_documento}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Documento documento)
        {
            try
            {
                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(documento.id_empleado);
                ViewBag.empleado = empleado?.nombre_completo ?? "Empleado no encontrado";

                    await _repositorioDocumentos.ModificarAsync(documento);

                return Redirect(Url.Action("Detalles", "RH", new { id = documento.id_empleado }) + "#documentos");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al editar el documento: {ex.Message}");

                var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(documento.id_empleado);
                ViewBag.empleado = empleado?.nombre_completo ?? "Empleado no encontrado";

                return View(documento);
            }
        }


        [HttpGet("~/Documentos/Delete/{id_documento}")]
        public async Task<IActionResult> Delete(int id_documento)
        {
            var document = await _repositorioDocumentos.ObtenerDetalleAsync(id_documento);
            if (document == null)
            {
                return NotFound();
            }
            return Redirect(Url.Action("Detalles", "RH", new { id = document.id_empleado }) + "#documento");
        }

        [HttpPost("~/Documentos/Delete/{id_documento}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id_documento, IFormCollection collection)
        {
            try
            {
                var document = await _repositorioDocumentos.ObtenerDetalleAsync(id_documento);
                if (document == null)
                {
                    return NotFound();
                }

                await _repositorioDocumentos.EliminarAsync(id_documento);
                return Redirect(Url.Action("Detalles", "RH", new { id = document.id_empleado }) + "#documento");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al eliminar el documento: {ex.Message}");
                return View();
            }
        }
    }
}
