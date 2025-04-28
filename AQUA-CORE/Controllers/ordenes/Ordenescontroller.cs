using AQUA_CORE.Models;

using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static AQUA_CORE.Servicios.RepositorioOrdenes;

namespace AQUA_CORE.Controllers.Ordenes
{
    public class OrdenesController : Controller
    {
        private readonly IRepositorioConceptos_ordenesservicio _repositorioConceptos_ordenesservicio;
        private readonly IRepositorioBrigada _repositorioBrigada;
        private readonly IRepositorioFuente _repositorioFuente;
        private readonly IRepositorioUbicacionMedidor _repositorioMedidor;
        private readonly IRepositorioMCalle _repositorioMaterialCalle;
        private readonly IRepositorioBanqueta _repositorioMaterialBanqueta;
        private readonly IRepositorioToma _repositorioMaterialToma;
        private readonly IRepositorioDepartamentos _repositorioDepartamento;
        private readonly IRepositorioMarcaMedidor _repositorioMarcaMedidor;
        private readonly IRepositorioOrdenes _repositorioOrdenes;
        private readonly IRepositorioVehiculos _repositorioVehiculos;
        private readonly IPdfServicioOrdenesTrabajo _pdfServicio;
        private readonly IRepositorioColonias _repositorioColonias;
        private readonly IRespositorioDatosEmpresa _respositorioDatosEmpresa;


        public OrdenesController(IRepositorioBrigada repositorioBrigada,
            IRepositorioConceptos_ordenesservicio repositorioConceptos_ordenesservicio, IRepositorioFuente repositorioFuente,
            IRepositorioUbicacionMedidor repositorioMedidor, IRepositorioMCalle repositorioMaterialCalle,
            IRepositorioBanqueta repositorioMaterialBanqueta, IRepositorioToma repositorioMaterialToma,
            IRepositorioDepartamentos repositorioDepartamento, IRepositorioMarcaMedidor repositorioMarcaMedidor, IRepositorioOrdenes repositorioOrdenes,
            IRepositorioVehiculos repov, IPdfServicioOrdenesTrabajo pdfServicio, IRepositorioColonias repositorioColonias, IRespositorioDatosEmpresa respositorioDatosEmpresa)
        {
            _repositorioBrigada = repositorioBrigada;
            _repositorioConceptos_ordenesservicio = repositorioConceptos_ordenesservicio;
            _repositorioFuente = repositorioFuente;
            _repositorioMedidor = repositorioMedidor;
            _repositorioMaterialCalle = repositorioMaterialCalle;
            _repositorioMaterialBanqueta = repositorioMaterialBanqueta;
            _repositorioMaterialToma = repositorioMaterialToma;
            _repositorioDepartamento = repositorioDepartamento;
            _repositorioMarcaMedidor = repositorioMarcaMedidor;
            _repositorioOrdenes = repositorioOrdenes;
            _repositorioVehiculos = repov;
            _pdfServicio = pdfServicio;
            _repositorioColonias = repositorioColonias;
            _respositorioDatosEmpresa = respositorioDatosEmpresa;
        }

        // Sustituye tu método Index actual por este:
        [HttpGet]
        public async Task<IActionResult> Index(OrdenesFiltroViewModel filtro)
        {
            filtro.Brigadas = await _repositorioBrigada.ObtenerBrigadasSelectListAsync(filtro.id_brigada);
            filtro.Problemas = await _repositorioConceptos_ordenesservicio.ObtenerConceptosSelectListAsync(filtro.idProblema);
            filtro.Departamentos = await _repositorioDepartamento.ObtenerDepartamentosSelectListAsync(filtro.id_departamento);
            filtro.Automoviles = await _repositorioVehiculos.ObtenerVehiculosSelectListAsync(filtro.id_automovil);
            filtro.Estatus = new List<SelectListItem>
    {
        new("Aceptado", "Aceptado"),
        new("Cancelado", "Cancelado"),
        new("Pendiente", "Pendiente")
    };

            var todas = await _repositorioOrdenes.FiltrarOrdenes(filtro);

            int totalRegistros = todas.Count();
            filtro.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / filtro.RegistrosPorPagina);

            filtro.Ordenes = todas
                .Skip((filtro.PaginaActual - 1) * filtro.RegistrosPorPagina)
                .Take(filtro.RegistrosPorPagina);

            return View(filtro);
        }





        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.brigada = brigada;

            var problema = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.problema = problema;

            var fuente = await _repositorioFuente.ObtenerListado();
            ViewBag.fuente = fuente;

            var medidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.medidor = medidor;

            var calle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.calle = calle;

            var bannqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.banqueta = bannqueta;

            var toma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.toma = toma;

            var departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.departamento = departamento;

            var marcamedidor = await _repositorioMarcaMedidor.ObtenerListado();
            ViewBag.marcamedidor = marcamedidor;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Ordenestrabajo orden)
        {

            orden.Status = "Activo";

            var brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.brigada = brigada;

            var problema = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.problema = problema;

            var fuente = await _repositorioFuente.ObtenerListado();
            ViewBag.fuente = fuente;

            var medidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.medidor = medidor;

            var calle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.calle = calle;

            var bannqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.banqueta = bannqueta;

            var toma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.toma = toma;

            var departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.departamento = departamento;

            var marcamedidor = await _repositorioMarcaMedidor.ObtenerListado();
            ViewBag.marcamedidor = marcamedidor;
            ViewBag.IDAutomovil = await _repositorioVehiculos.ObtenerVehiculosSelectListAsync();

            orden.Esfactibilidad = false;
            orden.FechaEjecucion = null ;

                await _repositorioOrdenes.CrearAsync(orden); // Aquí se debería usar el repositorio adecuado para crear la orden
                return RedirectToAction("Index");

        

            return View(orden);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id); // Cambiado al repositorio adecuado

            if (orden == null)
            {
                return NotFound();
            }

            ViewBag.brigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.problema = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.fuente = await _repositorioFuente.ObtenerListado();
            ViewBag.medidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.calle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.banqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.toma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.departamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.marcamedidor = await _repositorioMarcaMedidor.ObtenerListado();

            return View(orden);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Ordenestrabajo orden)
        {

            // Si el modelo no es válido, volvemos a cargar las listas para el formulario
            ViewBag.IDBrigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.IDConcepto = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.IDFuente = await _repositorioFuente.ObtenerListado();
            ViewBag.IDMedidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.IDMaterialCalle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.IDMaterialBanqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.IDMaterialToma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.IDDepartamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.IDMarcaMedidor = await _repositorioMarcaMedidor.ObtenerListado();

            orden.Esfactibilidad = false;
            orden.FechaEjecucion = DateTime.Now;
            orden.Status = "Activo";


            await _repositorioOrdenes.ModificarAsync(orden); // Cambiado al repositorio adecuado
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> EditarResultado(int id)
        {
            var ordendetrabajo = await _repositorioOrdenes.ObtenerDetalleAsync(id);


            ViewBag.IDBrigada = await _repositorioBrigada.ObtenerBrigadasSelectListAsync(ordendetrabajo.id_brigada);
            ViewBag.IDAutomovil = await _repositorioVehiculos.ObtenerVehiculosSelectListAsync(ordendetrabajo.id_automovil);
            ViewBag.IDConcepto = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.IDFuente = await _repositorioFuente.ObtenerListado();
            ViewBag.IDMedidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.IDMaterialCalle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.IDMaterialBanqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.IDMaterialToma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.IDDepartamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.IDMarcaMedidor = await _repositorioMarcaMedidor.ObtenerListado();


            return View(ordendetrabajo);
        }

        [HttpPost]
        public async Task<IActionResult> EditarResultado(Ordenestrabajo orden)
        {
           
            ViewBag.IDBrigada = await _repositorioBrigada.ObtenerListado();
            ViewBag.IDConcepto = await _repositorioConceptos_ordenesservicio.ObtenerListado();
            ViewBag.IDFuente = await _repositorioFuente.ObtenerListado();
            ViewBag.IDMedidor = await _repositorioMedidor.ObtenerListado();
            ViewBag.IDMaterialCalle = await _repositorioMaterialCalle.ObtenerListado();
            ViewBag.IDMaterialBanqueta = await _repositorioMaterialBanqueta.ObtenerListado();
            ViewBag.IDMaterialToma = await _repositorioMaterialToma.ObtenerListado();
            ViewBag.IDDepartamento = await _repositorioDepartamento.ObtenerListado();
            ViewBag.IDMarcaMedidor = await _repositorioMarcaMedidor.ObtenerListado();

            await _repositorioOrdenes.EditarResultado(orden); // Cambiado al repositorio adecuado
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id);
            // Cambiado al repositorio adecuado

            var brigada = await _repositorioBrigada.ObtenerDetalleAsyncint((int) orden.id_brigada);

            var problema = await _repositorioConceptos_ordenesservicio.ObtenerDetalleAsync((int)orden.idProblema);
           
            var fuente = await _repositorioFuente.ObtenerDetalleAsync((int)orden.id_fuente);

            var  medidor = await _repositorioMedidor.ObtenerDetalleAsyncint((int)orden.id_ubmedidor);


            var calle = await _repositorioMaterialCalle.ObtenerDetalleAsync((int)orden.id_materialcalle);

            var banqueta = await _repositorioMaterialBanqueta.ObtenerDetalleAsync((int)orden.id_materialbanqueta);

            var toma = await _repositorioMaterialToma.ObtenerDetalleAsync((int)orden.id_materialtoma);

            var Vehiculo = await _repositorioVehiculos.ObtenerPorIdAsync((int)orden.id_automovil);

            var departamento = await _repositorioDepartamento.ObtenerDetalleAsync((int)orden.id_departamento);

            var marcamedidor = await _repositorioMarcaMedidor.ObtenerDetalleAsync((int)orden.id_marcamedidor);

            // Si el modelo no es válido, volvemos a cargar las listas para el formulario
            ViewBag.brigada = brigada != null ? brigada.NOMBRE : "";

            ViewBag.Vehiculo = Vehiculo != null ? Vehiculo.descripcion : "";

            ViewBag.problema = problema.Descripcion;
            ViewBag.fuente = fuente.NOMBRE;
            ViewBag.medidor = medidor.Descripcion;
            ViewBag.calle = calle.material;
            ViewBag.banqueta = banqueta.material;
            ViewBag.toma = toma.material;
            ViewBag.departamento = departamento.NombreDepartamento;
            ViewBag.marcamedidor = marcamedidor.descripcion;



            return View(orden);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id); // Cambiado al repositorio adecuado

            if (orden == null)
            {
                return NotFound();
            }

            return View(orden);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerDetalleAsync(id); // Cambiado al repositorio adecuado

            if (orden == null)
            {
                return NotFound();
            }

            await _repositorioOrdenes.EliminarAsync(id); // Cambiado al repositorio adecuado
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioOrdenes.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioOrdenes.Activar(id);
            return RedirectToAction(nameof(Index));
        }


        //ACCIONES PARA VISTAS DE GENERAR REPORTES
        public async Task<IActionResult> TipoQueja(string tipo)
        {
            // Obtener el listado de departamentos de manera asincrónica
            var departamento = await _repositorioDepartamento.ObtenerListado();
            var direccion = await _respositorioDatosEmpresa.ObtenerDatosAsync();

            // Pasar el listado de departamentos a la vista a través de ViewBag
            ViewBag.departamento = departamento;
            ViewBag.Siglas_Empresa = direccion;

            // Pasar el tipo de queja a la vista
            ViewBag.TipoQueja = tipo;

            return View();
        }



        // Acción para "CALIDAD DE LAS ÓRDENES"
        public async Task<IActionResult> EstadisticasCalidad(string tipo)
        {
            var departamento = await _repositorioDepartamento.ObtenerListado();

            ViewBag.departamento = departamento;


            ViewBag.Tipo = tipo;
            return View();
        }

        // Acción para "LISTADO DE ÓRDENES"
        public async Task<IActionResult> ListadoOrdenes(string orden)
        {
            // Obtener el listado de departamentos de manera asincrónica
            var brigadas = await _repositorioBrigada.ObtenerListado();
            var zona = await _repositorioColonias.ObtenerListado();

            // Pasar el listado de departamentos a la vista a través de ViewBag
            ViewBag.brigada = brigadas;
            ViewBag.zona = zona;

            // Pasar el tipo de queja a la vista
            ViewBag.orden = orden;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GenerarPdfOrdenes(DateTime fechaInicio, DateTime fechaFinal, string filtro, string valorFiltro)
        {
            try
            {
                var ordenesFiltradas = new List<vordenestrabajo>();
                string valorFiltroMostrar = "";

                if (filtro == "brigada" && !string.IsNullOrEmpty(valorFiltro))
                {
                    int brigadaId = Convert.ToInt32(valorFiltro);
                    ordenesFiltradas = _repositorioOrdenes.ObtenerOrdenesPorBrigada(fechaInicio, fechaFinal, brigadaId).ToList();

                    var brigadas = await _repositorioBrigada.ObtenerListado();
                    valorFiltroMostrar = brigadas.FirstOrDefault(b => b.id == brigadaId)?.NOMBRE ?? valorFiltro;
                }
                else if (filtro == "zona" && !string.IsNullOrEmpty(valorFiltro))
                {
                    ordenesFiltradas = _repositorioOrdenes.ObtenerOrdenesPorZona(fechaInicio, fechaFinal, valorFiltro).ToList();

                    var zonas = await _repositorioColonias.ObtenerListado();
                    valorFiltroMostrar = zonas.FirstOrDefault(z => z.IDColonia.ToString() == valorFiltro)?.NomAsentamiento ?? valorFiltro;
                }
                else
                {
                    ordenesFiltradas = _repositorioOrdenes.ObtenerOrdenesPorRangoFecha(fechaInicio, fechaFinal).ToList();
                }

                if (!ordenesFiltradas.Any())
                {
                    return BadRequest("No hay órdenes disponibles para generar el PDF.");
                }

                // Enviar también filtro, valorFiltroMostrar y fechas al PDF
                var pdfBytes = await _pdfServicio.CreatePdfAsyncItext7(ordenesFiltradas, filtro, valorFiltroMostrar, fechaInicio, fechaFinal);

                string nombreArchivo = $"Ordenes_{filtro}_{fechaInicio:yyyy-MM-dd}_a_{fechaFinal:yyyy-MM-dd}.pdf";

                return File(pdfBytes, "application/pdf", nombreArchivo);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al generar el PDF: {ex.Message}");
                return BadRequest("Ocurrió un error al generar el PDF.");
            }
        }




        public async Task<IActionResult> GenerarReportePDFOrdenTrabajo(int id)
        {
            var orden = await _repositorioOrdenes.ObtenerOrdenPorIdAsync(id);

            if (orden == null)
                return NotFound("No se encontró la orden de trabajo.");

            var listaUnica = new List<vordenestrabajo> { orden };

            byte[] pdfBytes = await _pdfServicio.CreatePdfOrdenCompra(listaUnica);

            if (pdfBytes == null || pdfBytes.Length == 0)
                return NotFound("No se pudo generar el reporte PDF.");

            return File(pdfBytes, "application/pdf", $"OrdenTrabajo_{orden.id}.pdf");
        }


             
        // Acción para generar el PDF


        [HttpPost]
        public async Task<IActionResult> GenerarReporte(DateTime fechaInicio, DateTime fechaFinal, int? id_departamento)
        {
            // Obtener los datos filtrados del repositorio
            var datosEstadisticas = await _repositorioOrdenes.ObtenerEstadisticasTipoQuejaAsync(fechaInicio, fechaFinal, id_departamento);

            // Si no hay datos, mostramos un mensaje
            if (datosEstadisticas == null || !datosEstadisticas.Any())
            {
                return Content("No se encontraron registros para los filtros aplicados.");
            }
            string nombreDepartamento = "Todos";
            if (id_departamento.HasValue)
            {
                var departamento = (await _repositorioDepartamento.ObtenerListado())
                                    .FirstOrDefault(d => d.idDepartamento == id_departamento.Value);
                if (departamento != null)
                    nombreDepartamento = departamento.NombreDepartamento;
            }
            var filtro = $"Departamento: {nombreDepartamento} - Desde: {fechaInicio:dd/MM/yyyy} Hasta: {fechaFinal:dd/MM/yyyy}";

            // Generar el PDF
            byte[] pdfBytes = await _pdfServicio.GenerarEstadisticasPdfAsync(datosEstadisticas,filtro);

            // Retornar el PDF como un archivo descargable
            //return File(pdfBytes, "application/pdf", "Reporte_Estadisticas.pdf");
            return File(pdfBytes, "application/pdf", $"Reporte_Estadisticas{DateTime.Now:yyyyMMddHHmmss}.pdf");

        }


        [HttpPost]
        public async Task<IActionResult> GenerarReporteRangosAtraso(DateTime fechaInicio, DateTime fechaFinal, int? id_departamento)
        {
            var datos = await _repositorioOrdenes.ObtenerEstadisticasRangosAtrasoAsync(fechaInicio, fechaFinal, id_departamento);

            string nombreDepartamento = "Todos";
            if (id_departamento.HasValue)
            {
                var departamento = (await _repositorioDepartamento.ObtenerListado())
                                    .FirstOrDefault(d => d.idDepartamento == id_departamento.Value);
                if (departamento != null)
                    nombreDepartamento = departamento.NombreDepartamento;
            }

            var filtro = $"Departamento: {nombreDepartamento} - Desde: {fechaInicio:dd/MM/yyyy} Hasta: {fechaFinal:dd/MM/yyyy}";

            byte[] pdf = await _pdfServicio.GenerarEstadisticasRangoPdfAsync(datos, filtro);

            return File(pdf, "application/pdf", $"Estadisticas_RangosAtraso_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }





    }
}
