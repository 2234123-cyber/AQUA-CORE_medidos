using Microsoft.AspNetCore.Mvc;
using AQUA_CORE.Servicios.RH;
using System.IO;
using System.Threading.Tasks;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using AQUA_CORE.Servicios;

namespace AQUA_CORE.Controllers.RH
{
    [Route("RH/Curriculo")]
    public class CurriculoController : Controller
    {
        private readonly IRespositorioDatosEmpresa _repositorioempresa;
        private readonly IRepositorioEmpleado _repositorioEmpleado;
        private readonly IRepositorioExperiencia _repositorioExperiencia;
        private readonly IRepositorioEstudios _repositorioEstudios;
        private readonly IRepositorioCursos _repositorioCursos;
        private readonly IRepositorioReferencias _repositorioReferencias;
        private readonly IRepositorioDocumentos _repositorioDocumentos;
        private readonly IRepositorioGestionPuestos _repositoriogpuestos;


        public CurriculoController(
            IRespositorioDatosEmpresa repositorioempresa,
            IRepositorioEmpleado repositorioempleado,
            IRepositorioExperiencia repositorioExperiencia,
            IRepositorioEstudios repositorioEstudio,
            IRepositorioCursos repositorioCurso,
            IRepositorioReferencias repositorioReferencia,
            IRepositorioDocumentos repositorioDocumentos,
            IRepositorioGestionPuestos repositoriogpuestos)
        {
            _repositorioempresa = repositorioempresa;
            _repositorioEmpleado = repositorioempleado;
            _repositorioExperiencia = repositorioExperiencia;
            _repositorioEstudios = repositorioEstudio;
            _repositorioCursos = repositorioCurso;
            _repositorioReferencias = repositorioReferencia;
            _repositorioDocumentos = repositorioDocumentos;
            _repositoriogpuestos = repositoriogpuestos;
        }

        [HttpGet("GenerarPDF")]
        public async Task<IActionResult> GenerarPDF(int id_empleado)
        {
            var empleado = await _repositorioEmpleado.ObtenerEmpleadoPorId(id_empleado);
            var experiencias = await _repositorioExperiencia.ObtenerListado(id_empleado);
            var estudios = await _repositorioEstudios.ObtenerListado(id_empleado);
            var cursos = await _repositorioCursos.ObtenerListado(id_empleado);
            var referencias = await _repositorioReferencias.ObtenerListado(id_empleado);
            var documentos = await _repositorioDocumentos.ObtenerListado(id_empleado);
            var gestionpuesto = await _repositoriogpuestos.VObtenerListadoEmp(id_empleado); ;

            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            var fontNormal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            var fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            document.Add(new Paragraph("CURRÍCULUM VITAE")
                .SetFont(fontBold)
                .SetFontSize(16));
            document.Add(new Paragraph(" "));

            // Datos personales
            document.Add(new Paragraph($"Nombre: {empleado.nombre_completo}").SetFont(fontNormal));
            document.Add(new Paragraph($"CURP: {empleado.curp}   RFC: {empleado.rfc}").SetFont(fontNormal));
            document.Add(new Paragraph($"Teléfono: {empleado.telefono}   Email: {empleado.email}").SetFont(fontNormal));
            document.Add(new Paragraph($"Dirección: {empleado.calle_empleado} #{empleado.no_ext} {empleado.colonia}, CP {empleado.cp}").SetFont(fontNormal));
            document.Add(new Paragraph(" "));

            // Estudios
            document.Add(new Paragraph("ESTUDIOS").SetFont(fontBold).SetFontSize(14));
            foreach (var est in estudios)
            {
                document.Add(new Paragraph($"{est.tipo_estudio} en {est.institucion} - {est.carrera}").SetFont(fontNormal));
                document.Add(new Paragraph($"Periodo: {est.fecha_inicio:dd/MM/yyyy} a {est.fecha_fin:dd/MM/yyyy} - Titulado: {(est.titulado ? "Sí" : "No")}").SetFont(fontNormal));
            }
            document.Add(new Paragraph(" "));
            // Gestion de puestos
            document.Add(new Paragraph("PUESTOS ASIGNADOS").SetFont(fontBold).SetFontSize(14));
            foreach (var gpuesto in gestionpuesto)
            {
                var fechaFinalTexto = gpuesto.fecha_final.HasValue
                ? gpuesto.fecha_final.Value.ToString("dd/MM/yyyy")
                : "Actual";

                var observacionTexto = string.IsNullOrWhiteSpace(gpuesto.observacion)
                    ? "Ninguna"
                    : gpuesto.observacion;

                document.Add(new Paragraph($"{gpuesto.nom_puesto} - {gpuesto.NombreDepartamento} ({gpuesto.fecha_asignacion:dd/MM/yyyy} a {fechaFinalTexto})").SetFont(fontNormal));
                document.Add(new Paragraph($"Descripción: {observacionTexto}").SetFont(fontNormal));
            }
            document.Add(new Paragraph(" "));
            // Experiencia
            document.Add(new Paragraph("EXPERIENCIA LABORAL").SetFont(fontBold).SetFontSize(14));
            foreach (var exp in experiencias)
            {
                document.Add(new Paragraph($"{exp.empresa} - {exp.puesto} ({exp.fecha_inicio:dd/MM/yyyy} a {exp.fecha_fin:dd/MM/yyyy})").SetFont(fontNormal));
                document.Add(new Paragraph($"Descripción: {exp.descripcion}").SetFont(fontNormal));
            }
            document.Add(new Paragraph(" "));

            // Cursos
            document.Add(new Paragraph("CURSOS Y SEMINARIOS").SetFont(fontBold).SetFontSize(14));
            foreach (var curso in cursos)
            {
                document.Add(new Paragraph($"{curso.titulo} - {curso.institucion} ({curso.fecha:dd/MM/yyyy}) - {curso.horas} hrs").SetFont(fontNormal));
            }
            document.Add(new Paragraph(" "));

            // Referencias
            document.Add(new Paragraph("REFERENCIAS PERSONALES").SetFont(fontBold).SetFontSize(14));
            foreach (var refp in referencias)
            {
                document.Add(new Paragraph($"{refp.nombre} ({refp.tipo}) - Edad: {refp.edad} - Tel: {refp.Telefono}").SetFont(fontNormal));
            }
            document.Add(new Paragraph(" "));

            // Documentos
            document.Add(new Paragraph("DOCUMENTOS ENTREGADOS").SetFont(fontBold).SetFontSize(14));
            foreach (var docu in documentos)
            {
                document.Add(new Paragraph($"{docu.tipo} - {docu.fecha_subida?.ToString("dd/MM/yyyy")}").SetFont(fontNormal));
            }

            document.Close();

            return File(ms.ToArray(), "application/pdf", $"Curriculo_{empleado.nombre_completo}.pdf");
        }
    }
}
