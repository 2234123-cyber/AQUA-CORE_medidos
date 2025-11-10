using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Models.rh;
using AQUA_CORE.Servicios.RH;
using AQUA_CORE.Servicios;
using AQUA_CORE.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
//using static Microsoft.EntityFrameworkCore.DataAnnotationTestBase<TTestStore, TFixture>;

namespace AQUA_CORE.Controllers.RH
{
    public class SocioeconomicoController : Controller
    {
        private readonly IRepositorioSocioeconomico _repo;
        private readonly IPdfServicioStudio _pdfService;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IConfiguration _cfg;

        //public SocioeconomicoController(IRepositorioSocioeconomico repo) => _repo = repo;

        public SocioeconomicoController(IRepositorioSocioeconomico repositorioSocioeconomico, IPdfServicioStudio pdfService, IRespositorioDatosEmpresa datosEmpresaService, IConfiguration cfg)
        {
            this._repo = repositorioSocioeconomico;
            _pdfService = pdfService;
            _datosEmpresaService = datosEmpresaService;
            _cfg = cfg;
        }


        // GET: /Socioeconomico/Index
        [HttpGet("Socioeconomico/Index")]
        public async Task<IActionResult> Index(DateTime? del, DateTime? al, string? q,string? searchString, int page = 1, int pageSize = 10)
        {
            // Opcional: barrido para desactivar vencidos
            await _repo.DesactivarVencidosAsync();

            var listado = await _repo.ObtenerPaginadoAsync(page, pageSize, searchString);
            var count = await _repo.ContarAsync(searchString);

            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.SearchString = searchString;
            ViewBag.Del = del;
            ViewBag.Al = al;
            ViewBag.Q = q;
            return View(listado);
        }


        // GET
        public IActionResult Crear()
        {
            // No seteamos fecha_levantamiento: la pone el trigger/DEFAULT de MySQL
            var vm = new SocioEstudioCreateVM();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(SocioEstudioCreateVM vm)
        {
            // 0) Nulos básicos
            if (vm?.Estudio == null)
            {
                ModelState.AddModelError(string.Empty, "Formulario vacío.");
                return View(vm);
            }

            // 1) Validaciones mínimas (solo lo que sí necesitas para pasar el FK)
            if (vm.Estudio.cuenta <= 0)
                ModelState.AddModelError("Estudio.cuenta", "La cuenta es obligatoria.");

            // IMPORTANTE: NO exigir nombre_solicitante aquí.
            // El trigger lo autocompleta desde vusuario y, si no hay, pone '(SIN NOMBRE)'.

            if (!ModelState.IsValid)
                return View(vm);

            // 2) Normalizaciones ligeras (solo si traes valores desde UI; si no, omite)
            vm.Estudio.EstadoCivil = NormalizarEstadoCivil(vm.Estudio.EstadoCivil);
            vm.Estudio.TenenciaVivienda = NormalizarTenencia(vm.Estudio.TenenciaVivienda);
            vm.Estudio.Discapacidad = NormalizarDiscapacidad(vm.Estudio.Discapacidad);
            vm.Estudio.CabezaFamilia = (vm.Estudio.CabezaFamilia == "Sí" || vm.Estudio.CabezaFamilia == "Si") ? "Sí" : "No";

            // 3) (Opcional UX) Prefill SOLO para mostrar en la vista en caso de redisplay.
            // NO confíes en esto para "cumplir" con NOT NULL: el trigger ya lo hace.
            // Si quieres, puedes comentar todo este bloque.
            if (vm.Estudio.cuenta > 0)
            {
                var vu = await _repo.ObtenerVUsuarioPorCuentaAsync(vm.Estudio.cuenta);
                if (vu != null)
                {
                    // Solo prellenamos para que el usuario lo vea; si no lo manda, el trigger lo completa.
                    vm.Estudio.idusuario_padron = vm.Estudio.idusuario_padron == 0 ? vu.IDUsuario : vm.Estudio.idusuario_padron;
                    vm.Estudio.nombre_solicitante = string.IsNullOrWhiteSpace(vm.Estudio.nombre_solicitante) ? (vu.Nombre ?? "") : vm.Estudio.nombre_solicitante;

                    vm.Estudio.Calle = string.IsNullOrWhiteSpace(vm.Estudio.Calle) ? (vu.Calle ?? "") : vm.Estudio.Calle;
                    vm.Estudio.NumExt = string.IsNullOrWhiteSpace(vm.Estudio.NumExt) ? (vu.NumExt ?? "") : vm.Estudio.NumExt;
                    vm.Estudio.NumInt = string.IsNullOrWhiteSpace(vm.Estudio.NumInt) ? (vu.Numint ?? "") : vm.Estudio.NumInt;
                    vm.Estudio.Colonia = string.IsNullOrWhiteSpace(vm.Estudio.Colonia) ? (vu.NombreAsentamiento ?? "") : vm.Estudio.Colonia;
                    vm.Estudio.CP = string.IsNullOrWhiteSpace(vm.Estudio.CP) ? (vu.CP ?? "") : vm.Estudio.CP;
                    vm.Estudio.Comunidad = string.IsNullOrWhiteSpace(vm.Estudio.Comunidad) ? (vu.Comunidad ?? "") : vm.Estudio.Comunidad;
                    vm.Estudio.Municipio = string.IsNullOrWhiteSpace(vm.Estudio.Municipio) ? (vu.Municipio ?? "") : vm.Estudio.Municipio;
                    vm.Estudio.Estado = string.IsNullOrWhiteSpace(vm.Estudio.Estado) ? (vu.Estado ?? "") : vm.Estudio.Estado;
                    vm.Estudio.Telefono = string.IsNullOrWhiteSpace(vm.Estudio.Telefono) ? (vu.Telefono ?? "") : vm.Estudio.Telefono;
                    vm.Estudio.Celular = string.IsNullOrWhiteSpace(vm.Estudio.Celular) ? (vu.Telefono2 ?? "") : vm.Estudio.Celular;
                }
            }

            // 4) Guardar (los triggers completan lo faltante y garantizan NOT NULL de nombre_solicitante)
            try
            {
                // Recomendación: en el repo, inserta primero socio_estudio con los campos que tengas;
                // NO mandes fecha_levantamiento ni folio_interno: el trigger/DEFAULT los llena.
                var id = await _repo.CrearCompletoAsync(vm);

                //TempData["Ok"] = "Estudio guardado correctamente.";
                //return RedirectToAction(nameof(Index), new { id });
                // OK + redirige a Detalle con el id recién creado
                TempData["Ok"] = "Estudio guardado correctamente.";
                return RedirectToAction(nameof(Editar), new { id });
            }
            catch (Exception ex)
            {
                var detalle = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError(string.Empty, $"No se pudo guardar el estudio: {detalle}");
                return View(vm);
            }
        }




        // Helpers de normalización
        private static string? NormalizarEstadoCivil(string? v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            v = v.Trim().ToLowerInvariant();
            return v switch
            {
                "soltero" or "soltero(a)" => "Soltero",
                "casado" or "casado(a)" => "Casado",
                "unión libre" or "union libre" => "Union libre",
                "separado" or "separado(a)" => "Separado",
                "divorciado" or "divorciado(a)" => "Divorciado",
                "viudo" or "viudo(a)" => "Viudo",
                _ => null
            };
        }
        private static string? NormalizarTenencia(string? v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            v = v.Trim().ToLowerInvariant();
            return v switch
            {
                "propia" or "propia escriturada" => "Propia escriturada",
                "rentada" or "alquilada" => "Alquilada",
                "prestada" => "Prestada",
                "familiar" or "vive con familiar" => "Vive con familiar",
                "propia pagando" => "Propia pagando",
                "propia irregular" => "Propia irregular",
                _ => null
            };
        }
        private static string NormalizarDiscapacidad(string? v)
        {
            if (string.IsNullOrWhiteSpace(v)) return "Ninguna";
            v = v.Trim().ToLowerInvariant();
            return v switch
            {
                "visual" => "Visual",
                "física" or "fisica" => "Fisica",
                "lenguaje" => "Lenguaje",
                "intelectual" => "Intelectual",
                "auditiva" => "Auditiva",
                "motriz" => "Motriz",
                _ => "Ninguna" // si viene "Otra" la mandamos a 'Ninguna' para no romper el ENUM
            };
        }




        [HttpGet]
        public async Task<IActionResult> UsuarioPorCuenta(string? q, int? cuenta)
        {
            // Compatibilidad: si pasas 'cuenta' funciona igual que antes
            if (cuenta.HasValue)
            {
                var u = await _repo.ObtenerVUsuarioPorCuentaAsync(cuenta.Value);
                if (u == null) return Json(new { });

                var payload = new Dictionary<string, object?>
                {
                    ["cuenta"] = u.cuenta,
                    ["Nombre"] = u.Nombre ?? "",
                    ["Calle"] = u.Calle ?? "",
                    ["NumExt"] = u.NumExt ?? "",
                    ["Numint"] = u.Numint ?? "",
                    ["NombreAsentamiento"] = u.NombreAsentamiento ?? "",
                    ["CP"] = u.CP ?? "",
                    ["Comunidad"] = u.Comunidad ?? "",
                    ["Municipio"] = u.Municipio ?? "",
                    ["Estado"] = u.Estado ?? "",
                    ["Telefono"] = u.Telefono ?? "",
                    ["Telefono2"] = u.Telefono2 ?? ""
                };
                return Json(payload);
            }

            // Nuevo: si envías q
            q = (q ?? "").Trim();
            if (string.IsNullOrEmpty(q)) return Json(new { });

            // Si q es numérico → tratar como cuenta
            if (int.TryParse(q, out var c))
            {
                var u = await _repo.ObtenerVUsuarioPorCuentaAsync(c);
                if (u == null) return Json(new { });
                var payload = new Dictionary<string, object?>
                {
                    ["cuenta"] = u.cuenta,
                    ["Nombre"] = u.Nombre ?? "",
                    ["Calle"] = u.Calle ?? "",
                    ["NumExt"] = u.NumExt ?? "",
                    ["Numint"] = u.Numint ?? "",
                    ["NombreAsentamiento"] = u.NombreAsentamiento ?? "",
                    ["CP"] = u.CP ?? "",
                    ["Comunidad"] = u.Comunidad ?? "",
                    ["Municipio"] = u.Municipio ?? "",
                    ["Estado"] = u.Estado ?? "",
                    ["Telefono"] = u.Telefono ?? "",
                    ["Telefono2"] = u.Telefono2 ?? ""
                };
                return Json(payload); // ← OBJETO (como antes)
            }

            // Si q es texto → buscar por NOMBRE y devolver LISTA para sugerencias
            var lista = await _repo.BuscarVUsuarioPorNombreAsync(q);
            var res = lista.Select(u => new
            {
                cuenta = u.cuenta,
                Nombre = u.Nombre ?? "",
                NombreAsentamiento = u.NombreAsentamiento ?? "",
                Comunidad = u.Comunidad ?? "",
                Municipio = u.Municipio ?? ""
            }).ToList();

            return Json(res); // ← LISTA
        }




        // (Opcional) Detalles / Editar / Eliminar stubs

        [HttpGet]
        public async Task<IActionResult> Detalles(long id)
        {
            var vm = await _repo.ObtenerDetalleCompletoAsync(id);
            if (vm is null || vm.Estudio is null) return NotFound();

            // Forzar carga (por si el repo no las trajo)
            vm.Integrantes = await _repo.ObtenerIntegrantesAsync(vm.Estudio.id_estudio);
            vm.SaludFamilia = await _repo.ObtenerSaludFamiliarAsync(vm.Estudio.id_estudio);

            // Garantizar no-nulos del resto
            vm.Vivienda ??= new SocioVivienda { id_estudio = vm.Estudio.id_estudio };
            vm.Gastos ??= new SocioGastos { id_estudio = vm.Estudio.id_estudio };
            vm.Salud ??= new SocioSalud { id_estudio = vm.Estudio.id_estudio };
            vm.Apoyos = vm.Apoyos ?? await _repo.ObtenerApoyosAsync(vm.Estudio.id_estudio) ?? new SocioApoyos { id_estudio = vm.Estudio.id_estudio };
            vm.Verificacion = vm.Verificacion
                  ?? await _repo.ObtenerVerificacionAsync(vm.Estudio.id_estudio)
                  ?? new SocioVerificacion { id_estudio = vm.Estudio.id_estudio };


            return View(vm); // Vista tipada a SocioEstudioCreateVM
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(long id, string? searchString, int page = 1, int pageSize = 10)
        {
            try
            {
                int rows = await _repo.EliminarAsync(id);
                TempData["Ok"] = rows > 0 ? "Estudio eliminado." : "No se encontró el registro.";
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                TempData["Err"] = $"No se pudo eliminar: {msg}";
            }

            // Volver al Index (puedes mantener filtros/paginación)
            return RedirectToAction(nameof(Index), new { searchString, page, pageSize });
        }

        //[HttpGet]
        //public async Task<IActionResult> Editar(long id)
        //{
        //    // Este método YA devuelve el VM completo
        //    var vm = await _repo.ObtenerDetalleCompletoAsync(id);
        //    if (vm is null || vm.Estudio is null) return NotFound();

        //    if (!vm.Estudio.activo || vm.Estudio.fecha_vencimiento <= DateTime.Today)
        //    {
        //        TempData["Warn"] = "El estudio ya está vencido. Debe reaplicarse.";
        //        return RedirectToAction(nameof(Detalles), new { id });
        //    }

        //    var estId = vm.Estudio.id_estudio;
        //    vm.Integrantes = await _repo.ObtenerIntegrantesAsync(estId);
        //    vm.SaludFamilia = await _repo.ObtenerSaludFamiliarAsync(estId);

        //    // 👇 clave para que asp-for use el modelo y NO valores viejos del ModelState
        //    ModelState.Clear();

        //    return View(vm); // Vista tipada a SocioEstudioCreateVM
        //}

        [HttpGet]
        public async Task<IActionResult> Editar(long id)
        {
            var vm = await _repo.ObtenerDetalleCompletoAsync(id);
            if (vm is null || vm.Estudio is null) return NotFound();

            // Bloquear edición si está vencido (activo=false o fecha_vencimiento <= hoy)
            var fv = vm.Estudio.fecha_vencimiento; // DateTime?
            var vencido = (vm.Estudio.activo == false) ||
                          (fv.HasValue && DateTime.Today >= fv.Value);

            if (vencido)
            {
                TempData["Warn"] = "El estudio ya está vencido. Debe reaplicarse.";
                return RedirectToAction(nameof(Detalles), new { id });
            }

            var estId = vm.Estudio.id_estudio;
            vm.Integrantes = await _repo.ObtenerIntegrantesAsync(estId);
            vm.SaludFamilia = await _repo.ObtenerSaludFamiliarAsync(estId);
            vm.Apoyos = vm.Apoyos ?? await _repo.ObtenerApoyosAsync(vm.Estudio.id_estudio) ?? new SocioApoyos { id_estudio = vm.Estudio.id_estudio };
            vm.Verificacion = vm.Verificacion
                  ?? await _repo.ObtenerVerificacionAsync(estId)
                  ?? new SocioVerificacion { id_estudio = estId };

            ModelState.Clear(); // asegura que la vista muestre los valores del VM
            return View(vm);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(long id, SocioEstudioCreateVM vm)
        {
            // 0) Nulos básicos
            if (vm?.Estudio == null)
            {
                ModelState.AddModelError(string.Empty, "Formulario vacío.");
                // evita null-ref y devuelve algo razonable a la vista
                return View(vm ?? new SocioEstudioCreateVM { Estudio = new Socioeconomico { id_estudio = id } });
            }

            // 1) Consistencia de id
            if (id != vm.Estudio.id_estudio)
                return BadRequest("El id del estudio no coincide.");

            // 2) Validaciones mínimas
            if (vm.Estudio.cuenta <= 0)
                ModelState.AddModelError("Estudio.cuenta", "La cuenta es obligatoria.");

            if (!ModelState.IsValid)
                return View(vm);

            // 3) Normalizaciones ligeras para la UI (el repo también normaliza)
            vm.Estudio.EstadoCivil = NormalizarEstadoCivil(vm.Estudio.EstadoCivil);
            vm.Estudio.TenenciaVivienda = NormalizarTenencia(vm.Estudio.TenenciaVivienda);
            vm.Estudio.Discapacidad = NormalizarDiscapacidad(vm.Estudio.Discapacidad);
            vm.Estudio.CabezaFamilia = (vm.Estudio.CabezaFamilia == "Sí" || vm.Estudio.CabezaFamilia == "Si") ? "Sí" : "No";

            // 4) Guardar en una sola transacción (mixto: upsert 1:1, replace 1:N)
            try
            {
                await _repo.EditarCompletoAsync(id, vm);
                TempData["Ok"] = "Estudio actualizado correctamente.";
                return RedirectToAction(nameof(Detalles), new { id });
            }
            catch (Exception ex)
            {
                var detalle = ex.InnerException?.Message ?? ex.Message;
                ModelState.AddModelError(string.Empty, $"No se pudo actualizar: {detalle}");
                return View(vm);
            }
        }

        [HttpGet("Imprimir/{id:long}")]
        public async Task<IActionResult> Imprimir(long id, [FromServices] IPdfServicioStudio pdfService)
        {
            var vm = await _repo.ObtenerDetalleCompletoAsync(id);
            if (vm == null || vm.Estudio == null)
                return NotFound($"No se encontró el estudio {id}.");

            // Forzar carga (por si el repo no las trajo)
            vm.Integrantes = await _repo.ObtenerIntegrantesAsync(vm.Estudio.id_estudio);
            vm.SaludFamilia = await _repo.ObtenerSaludFamiliarAsync(vm.Estudio.id_estudio);

            vm.Vivienda ??= new SocioVivienda { id_estudio = vm.Estudio.id_estudio };
            vm.Gastos ??= new SocioGastos { id_estudio = vm.Estudio.id_estudio };
            vm.Salud ??= new SocioSalud { id_estudio = vm.Estudio.id_estudio };

            var bytes = await pdfService.CreatePdfEstudioAsync(vm);
            var fileName = $"EstudioSocioeconomico_{vm.Estudio.cuenta}_{vm.Estudio.id_estudio}.pdf";
            return File(bytes, "application/pdf", fileName);
        }



        [HttpGet]
        public async Task<IActionResult> ExportarExcelEstudios(DateTime? del, DateTime? al, string? q)
        {
            // 1) Normaliza fechas
            DateTime? from = del.HasValue ? del.Value.Date : (DateTime?)null;
            DateTime? to = al.HasValue ? al.Value.Date.AddDays(1).AddTicks(-1) : (DateTime?)null;


            // Si el usuario las pasó invertidas, corrígelas
            if (from.HasValue && to.HasValue && from > to)
                (from, to) = (to, from);

            // 2) Datos de empresa para el encabezado del Excel
            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

            // 3) Consulta consolidada (Estudios + Integrantes + SaludFam)
            var data = await _repo.ListarEstudiosParaExcelAsync(from, to, q);
            if (data == null || (data.Estudios?.Count ?? 0) == 0)
                return NotFound("No hay estudios que cumplan con el rango/criterio.");

            // 4) Genera Excel
            var stream = await _repo.GenerarExcelEstudiosAsync(
                data,
                datosEmpresa?.NombreEmpresa ?? "Organización",
                from,
                to
            // , q  // si tu firma del generador también acepta el texto de búsqueda, pásalo aquí
            );
            stream.Position = 0;

            // 5) Nombre del archivo
            var nombre = $"Estudios_{(from?.ToString("yyyyMMdd") ?? "ini")}_{(to?.ToString("yyyyMMdd") ?? "fin")}.xlsx";

            return File(stream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                nombre);
        }




        [HttpGet]
        public async Task<IActionResult> Reaplicar(long id)
        {
            var vmOld = await _repo.ObtenerDetalleCompletoAsync(id);
            if (vmOld is null) return NotFound();

            var nuevo = new SocioEstudioCreateVM
            {
                Estudio = new Socioeconomico
                {
                    // NO copies id_estudio
                    cuenta = vmOld.Estudio.cuenta,
                    nombre_solicitante = vmOld.Estudio.nombre_solicitante,
                    ApPaterno = vmOld.Estudio.ApPaterno,
                    ApMaterno = vmOld.Estudio.ApMaterno,
                    FechaNacimiento = vmOld.Estudio.FechaNacimiento,
                    Edad = vmOld.Estudio.Edad,
                    Telefono = vmOld.Estudio.Telefono,
                    Celular = vmOld.Estudio.Celular,
                    Calle = vmOld.Estudio.Calle,
                    NumExt = vmOld.Estudio.NumExt,
                    NumInt = vmOld.Estudio.NumInt,
                    Colonia = vmOld.Estudio.Colonia,
                    CP = vmOld.Estudio.CP,
                    Comunidad = vmOld.Estudio.Comunidad,
                    Municipio = vmOld.Estudio.Municipio,
                    Estado = vmOld.Estudio.Estado,
                    EstadoCivil = vmOld.Estudio.EstadoCivil,
                    Discapacidad = vmOld.Estudio.Discapacidad,
                    CabezaFamilia = vmOld.Estudio.CabezaFamilia,
                    TenenciaVivienda = vmOld.Estudio.TenenciaVivienda,
                    fecha_levantamiento = DateTime.Today   // nueva fecha
                                                           // fecha_vencimiento/activo se calculan en el INSERT
                },
                Vivienda = vmOld.Vivienda ?? new SocioVivienda(),
                Gastos = vmOld.Gastos ?? new SocioGastos(),
                Salud = vmOld.Salud ?? new SocioSalud(),
                Integrantes = (vmOld.Integrantes ?? new List<SocioIntegrante>())
                    .Select(x => new SocioIntegrante
                    {
                        // NO copies id_integrante ni id_estudio
                        nombre = x.nombre,
                        edad = x.edad,
                        parentesco = x.parentesco,
                        escolaridad = x.escolaridad,
                        ocupacion = x.ocupacion,
                        ingreso_mensual = x.ingreso_mensual
                    }).ToList(),
                SaludFamilia = (vmOld.SaludFamilia ?? new List<SocioSaludFamiliar>())
                    .Select(x => new SocioSaludFamiliar
                    {
                        // NO copies id_salud_fam ni id_estudio
                        nombre_completo = x.nombre_completo,
                        enfermedad = x.enfermedad,
                        parentesco = x.parentesco
                    }).ToList()
            };

            // por si tu vista Crear reutiliza ModelState, límpialo
            ModelState.Clear();

            ViewData["Title"] = "Reaplicar Estudio Socioeconómico";
            return View("Crear", nuevo);
        }





        // =========================
        // ARCHIVOS
        // =========================

        [HttpGet("/SocioEstudios/{idEstudio:long}/Archivos")]
        public async Task<IActionResult> ListarArchivos(long idEstudio)
        {
            var items = await _repo.ListarArchivosAsync(idEstudio);
            return Json(items);
        }

        [HttpPost("/SocioEstudios/{idEstudio:long}/Archivos")]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(10_485_760)] // 10 MB
        public async Task<IActionResult> SubirArchivo(long idEstudio, IFormFile? file, string? categoria)
        {
            if (file == null || file.Length == 0) return BadRequest("Archivo vacío.");
            using var stream = file.OpenReadStream();

            var id = await _repo.AgregarArchivoAsync(
                idEstudio,
                new ArchivoCreate { Categoria = categoria, NombreOriginal = file.FileName },
                stream,
                file.FileName,
                file.ContentType,
                userId: null // TODO: inyecta el usuario si aplica
            );

            return Ok(new { id });
        }

        [HttpDelete("/SocioEstudios/Archivos/{idArchivo:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarArchivo(long idArchivo)
        {
            var rows = await _repo.EliminarArchivoAsync(idArchivo, userId: null);
            if (rows == 0) return NotFound();
            return Ok();
        }


        // =========================
        // FIRMAS
        // =========================

        // ÚNICO endpoint para roles de firma (corrige propiedades proyectadas)
        [HttpGet("/SocioEstudios/RolesFirma")]
        public async Task<IActionResult> ListarRolesFirma()
        {
            var roles = await _repo.ListarRolesFirmaAsync();
            return Json(roles.Select(r => new {
                r.id_firma_rol,
                r.nombre,
                r.default_nombre_firmante
            }));
        }

        [HttpGet("/SocioEstudios/{idEstudio:long}/Firmas")]
        public async Task<IActionResult> ListarFirmas(long idEstudio)
        {
            var firmas = await _repo.ListarFirmasAsync(idEstudio);
            return Json(firmas);
        }

        // Subir firma como archivo (PNG/JPG)
        [HttpPost("/SocioEstudios/{idEstudio:long}/Firmas/File")]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(10_485_760)]
        public async Task<IActionResult> SubirFirmaArchivo(long idEstudio, int idRol, string? nombreFirmante, IFormFile? file)
        {
            if (file == null || file.Length == 0) return BadRequest("Archivo vacío.");
            using var stream = file.OpenReadStream();

            var id = await _repo.GuardarFirmaAsync(
                idEstudio,
                new FirmaCreate { IdFirmaRol = idRol, NombreFirmante = nombreFirmante },
                stream,
                file.FileName,
                file.ContentType,
                userId: null
            );
            return Ok(new { id });
        }

        // Subir firma desde canvas (dataURL base64 → PNG)
        [HttpPost("/SocioEstudios/{idEstudio:long}/Firmas/Canvas")]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(10_485_760)]
        public async Task<IActionResult> SubirFirmaCanvas(long idEstudio, int idRol, string? nombreFirmante, [FromForm] string dataUrlPng)
        {
            if (string.IsNullOrWhiteSpace(dataUrlPng) || !dataUrlPng.StartsWith("data:image/png;base64,", StringComparison.Ordinal))
                return BadRequest("Formato de imagen inválido.");

            var base64 = dataUrlPng.Substring("data:image/png;base64,".Length);
            var bytes = Convert.FromBase64String(base64);
            using var stream = new MemoryStream(bytes);

            var id = await _repo.GuardarFirmaAsync(
                idEstudio,
                new FirmaCreate { IdFirmaRol = idRol, NombreFirmante = nombreFirmante },
                stream,
                fileName: $"firma-{Guid.NewGuid():N}.png",
                contentType: "image/png",
                userId: null
            );
            return Ok(new { id });
        }

        [HttpDelete("/SocioEstudios/Firmas/{idFirma:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarFirma(long idFirma)
        {
            var rows = await _repo.EliminarFirmaAsync(idFirma, userId: null);
            if (rows == 0) return NotFound();
            return Ok();
        }


    }
}
