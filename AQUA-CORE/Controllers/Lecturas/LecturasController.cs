using AQUA_CORE.Models.Lecturas;
using AQUA_CORE.ViewModels.Facturacion;
using AQUA_CORE.Servicio.Lecturas;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;


using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc.Rendering;
using AQUA_CORE.Models;
using AQUA_CORE.Helpers;
using Org.BouncyCastle.Asn1.Ocsp;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout;
using iText.Layout.Borders;
using iText.IO.Image;
using SIAAPI.Reportes;


namespace AQUA_CORE.Controllers.Lecturas
{
    public class LecturasController : Controller
    {
        private readonly IRepositorioLecturas _repositorioLecturas;
        private readonly IRepositorioLecturistas _repositoriolecturistas;
        private readonly IRepositorioRegion _repositorioRegion;
        private readonly IRepositorioRutas repositorioRutas;
        private readonly IRepositorioUsuario _repositoriousuarios;
        private readonly IRepositorioSituacion _repositorioSituacion;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;

        public LecturasController(IRepositorioLecturas repolec, IRepositorioLecturistas repositoriolecturistas, IRepositorioRegion repositorioRegion, IRepositorioRutas repositorioRutas, IRepositorioUsuario repositoriousuarios
             , IRepositorioSituacion repositorioSitacion, IRespositorioDatosEmpresa datosEmpresaService)
        {
            _repositorioLecturas = repolec;
            _repositoriolecturistas = repositoriolecturistas;
            this._repositorioRegion = repositorioRegion;
            this.repositorioRutas = repositorioRutas;
            _repositoriousuarios = repositoriousuarios;
            _repositorioSituacion = repositorioSitacion;
            _datosEmpresaService = datosEmpresaService;
        }

        public async Task<IActionResult> ListarLecturas(int cuenta)
        {
            var lecturas = await _repositorioLecturas.ObtenerPorCuenta(cuenta);

            if (lecturas == null || !lecturas.Any())
                lecturas = new List<lecturas>();

            return View(lecturas);
        }



        public async Task<IActionResult> EliminarLectura(int id)
        {
            var lectura = await _repositorioLecturas.ObtenerDetalleAsync(id);

            if (lectura == null)
                return NotFound();

            await _repositorioLecturas.EliminarAsync(id);

            return RedirectToAction("ListarLecturas", new { id = lectura.Cuenta });
        }

        public async Task<IActionResult> FormularioLecturasMasivas()
        {
            var modelo = new FiltroLecturasMasivasViewModel
            {
                Anio = DateTime.Now.Year // ← Establece el año actual por defecto
            };

            // Meses
            ViewBag.Meses = new SelectList(new[]
            {
        new { Value = "1", Text = "Enero" },
        new { Value = "2", Text = "Febrero" },
        new { Value = "3", Text = "Marzo" },
        new { Value = "4", Text = "Abril" },
        new { Value = "5", Text = "Mayo" },
        new { Value = "6", Text = "Junio" },
        new { Value = "7", Text = "Julio" },
        new { Value = "8", Text = "Agosto" },
        new { Value = "9", Text = "Septiembre" },
        new { Value = "10", Text = "Octubre" },
        new { Value = "11", Text = "Noviembre" },
        new { Value = "12", Text = "Diciembre" }
    }, "Value", "Text");

            // Regiones
            var regiones = await _repositorioRegion.ObtenerListado();
            ViewBag.Regiones = regiones.Select(r => new SelectListItem
            {
                Value = r.idregion.ToString(),
                Text = r.Region
            }).ToList();

            // Rutas vacías inicialmente

            ViewBag.Rutas = new List<SelectListItem>();

            // Lecturistas
            var lecturistas = await _repositoriolecturistas.ObtenerListado();
            ViewBag.Lecturistas = lecturistas.Select(l => new SelectListItem
            {
                Value = l.id.ToString(),
                Text = l.NOMBRE
            }).ToList();

            return View("FormularioLecturasMasivas", modelo);
        }



        [HttpGet]
        public async Task<IActionResult> EditarLecturasMasivas(
            FiltroLecturasMasivasViewModel modelo,
            int page = 1)   // Por defecto, página 1
        {
            const int pageSize = 50;

            // 1) Obtén todas las lecturas según el filtro
            var todasLecturas = await _repositorioLecturas
                .ObtenerLecturasPorPeriodoAsync(
                    modelo.Mes,
                    modelo.Anio,
                    modelo.Region,
                    modelo.Ruta);

            // 2) Cuenta cuántas lecturas hay en total
            int totalCount = todasLecturas.Count();

            // 3) Usa Skip/Take para quedarte solo con la “página” solicitada
            var lecturasPagina = todasLecturas
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // 4) Obtén las listas de situaciones de manera asíncrona
            var situacionesPadron = await _repositorioSituacion.ObtenerListado("Padrón");
            var situacionesHidrometro = await _repositorioSituacion.ObtenerListado("Hidrómetro");
            var situacionesMedicion = await _repositorioSituacion.ObtenerListado("Medición");

            // 5) Llena el ViewModel con todos los datos
            var modelo2 = new LecturasMasivasInputViewModel
            {
                Filtro = modelo,

                // Paginación:
                TotalItems = totalCount,
                Page = page,
                PageSize = pageSize,
                Lecturas = lecturasPagina,

                // Listas para dropdowns:
                SituacionesPadron = situacionesPadron.ToList(),
                SituacionesHidrometro = situacionesHidrometro.ToList(),
                SituacionesMedicion = situacionesMedicion.ToList()
            };

            return View(modelo2);
        }


        [HttpPost]
        public async Task<IActionResult> EditarLecturasMasivas(LecturasMasivasInputViewModel modelo)
        {
            foreach (var lectura in modelo.Lecturas)
            {
                lectura.IdLecturista = modelo.Filtro.IdLecturista;
                await _repositorioLecturas.ActualizadeMasivaAsync(lectura);
            }




            TempData["Mensaje"] = "Cambios guardados correctamente.";
            return RedirectToAction("EditarLecturasMasivas", new
            {
                modelo.Filtro.Mes,
                modelo.Filtro.Anio,
                modelo.Filtro.Region,
                modelo.Filtro.Ruta,
                modelo.Filtro.IdLecturista,
                page = modelo.Page
            });
        }


        [HttpPost]
        public async Task<IActionResult> FormularioLecturasMasivas(FiltroLecturasMasivasViewModel modelo)
        {

            _repositorioLecturas.GenerarLecturasMasivasAsync(modelo);
            return RedirectToAction("EditarLecturasMasivas", modelo); // Mostrará un formulario con dropdowns para región, ruta, mes, año
        }



        public async Task<IActionResult> TomaLectura()
        {
            // Cargar las regiones en la vista inicial
            ViewBag.Regiones = await _repositorioRegion.ObtenerListado();

            // Inicializar Rutas como lista vacía solo si no se selecciona una región
            ViewBag.Rutas = new List<Rutas>();

            // También podrías agregar un valor para indicar que no se ha seleccionado aún ninguna región
            ViewBag.SelectedRegion = null;
            ViewBag.SelectedRuta = null;

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> TomaLectura(string IDRegion, int IDRuta)
        {
            // Cargar las regiones siempre
            ViewBag.Regiones = await _repositorioRegion.ObtenerListado();

            // Obtener las rutas de la región seleccionada


            // Obtener usuarios para la región y ruta seleccionadas
            var usuarios = await _repositoriousuarios.ObtenerUsuariosPorRegionYRutaAsync(IDRegion, IDRuta);
            ViewBag.Resultado = usuarios;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCuenta(int cuenta)
        {
            var lecturas = await _repositorioLecturas.ObtenerPorCuenta(cuenta);

            if (lecturas == null || !lecturas.Any())
                lecturas = new List<lecturas>();

            return View(lecturas);
        }




        [HttpPost]
        public async Task<IActionResult> GenerarPDFLecturas(int IDRegion, int IDRuta)
        {
            if (IDRegion <= 0 || IDRuta <= 0)
            {
                return BadRequest("Parámetros inválidos.");
            }

            var usuarios = await _repositorioLecturas.ObtenerUsuariosPorRegionYRutaAsync(IDRegion, IDRuta);

            if (usuarios == null || !usuarios.Any())
            {
                return NotFound("No hay usuarios para la región y ruta seleccionadas.");
            }

            using (var ms = new MemoryStream())
            {
                var writer = new PdfWriter(ms);
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf, PageSize.LETTER.Rotate());
                document.SetMargins(40, 40, 40, 40);

                // Fuente y colores
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                PdfFont bold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                if (datosEmpresa?.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    return NotFound("No se encontró el logo de la empresa.");
                }

                // Crear imagen del logo y colocarla arriba a la izquierda
                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData)
                    .ScaleToFit(100, 70)
                    .SetFixedPosition(1, 40, 500); // ↤ Ajusta la posición Y si necesitas moverlo más arriba o abajo

                document.Add(imagen);

                // Colores de reporte desde configuración
                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                DeviceRgb ColordeReporte = new DeviceRgb(color.Red, color.Green, color.Blue);

                // Título del reporte
                var title = new Paragraph("REPORTE DE USUARIOS POR REGIÓN Y RUTA")
                    .SetFont(bold)
                    .SetFontSize(20)
                    .SetFontColor(ColordeReporte)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginTop(20);
                document.Add(title);

                var subtitle = new Paragraph($"Región: {IDRegion}    |    Ruta: {IDRuta}    |    Fecha: {DateTime.Now:dd/MM/yyyy}")
                    .SetFont(font)
                    .SetFontSize(11)
                    .SetFontColor(ColorConstants.DARK_GRAY)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(15);
                document.Add(subtitle);

                document.Add(new LineSeparator(new SolidLine(1f)).SetMarginBottom(10));

                // Tabla de datos
                var table = new Table(UnitValue.CreatePercentArray(new float[] { 2, 3.5f, 3.5f, 1.2f, 1.2f, 2, 2, 2 }))
                    .UseAllAvailableWidth();

                string[] encabezados = new[]
                {
            "Cuenta", "Nombre", "Domicilio", "MZ", "Lote", "Lect. Ant", "Lect. Act", "Situación"
        };

                foreach (var encabezado in encabezados)
                {
                    table.AddHeaderCell(new Cell()
                        .Add(new Paragraph(encabezado).SetFont(bold).SetFontSize(8).SetFontColor(ColorConstants.WHITE))
                        .SetBackgroundColor(ColordeReporte)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetPadding(3));
                }

                foreach (var usuario in usuarios)
                {
                    table.AddCell(new Cell().Add(new Paragraph(usuario.Cuenta.ToString()).SetFont(font).SetFontSize(8)).SetPadding(2));
                    table.AddCell(new Cell().Add(new Paragraph(usuario.Nombre ?? "").SetFont(font).SetFontSize(8)).SetPadding(2));
                    table.AddCell(new Cell().Add(new Paragraph(usuario.Direccion?.ToString() ?? "N/A").SetFont(font).SetFontSize(8)).SetPadding(2));
                    table.AddCell(new Cell().Add(new Paragraph(usuario.Manzana.ToString() ?? "N/A").SetFont(font).SetFontSize(8)).SetTextAlignment(TextAlignment.CENTER).SetPadding(2));
                    table.AddCell(new Cell().Add(new Paragraph(usuario.Lote.ToString() ?? "N/A").SetFont(font).SetFontSize(8)).SetTextAlignment(TextAlignment.CENTER).SetPadding(2));
                    table.AddCell(new Cell().Add(new Paragraph(usuario.UltimaLectura.ToString())).SetFont(font).SetFontSize(8).SetPadding(2)); // Lectura anterior
                    table.AddCell(new Cell().Add(new Paragraph("")).SetFont(font).SetFontSize(8).SetPadding(2)); // Lectura actual
                    table.AddCell(new Cell().Add(new Paragraph("")).SetFont(font).SetFontSize(8).SetPadding(2)); // Situación
                }

                document.Add(table);
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph($"Total de usuarios encontrados: {usuarios.Count()}")
                    .SetFont(bold)
                    .SetFontSize(13)
                    .SetFontColor(ColordeReporte)
                    .SetTextAlignment(TextAlignment.RIGHT));

                document.Close();
                return File(ms.ToArray(), "application/pdf", "Reporte_Usuarios.pdf");
            }
        }


    }


}
