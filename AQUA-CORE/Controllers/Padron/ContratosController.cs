using iText.Kernel.Pdf;
using iText.Layout.Element;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System;
using System.Data;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Servicios.Administracion;
using AQUA_CORE.Servicios;
using Microsoft.AspNetCore.Identity;
using iText.IO.Image;
using iText.Kernel.Colors;
using SIAAPI.Reportes;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Layout.Properties;
using iText.Layout.Borders;

namespace AQUA_CORE.Controllers.Padron
{
    public class ContratosController : Controller
    {

        private readonly IRepositorioUsuario _repositorioUsuario;
        private readonly IRespositorioDatosEmpresa _datosEmpresaService;
        private readonly IPdfServicioCatalogo _pdfService;
        private readonly IRepositorioCalle _repositoriocalle;
        private readonly IRepositorioColonias _repositorioColonias;
        private readonly IRepositorioComunidades _repositoriocomunidades;
        private readonly IRepositorioMunicipio _repositorioMunicipio;
        private readonly IRepositorioEstados _repositorioEstados;
        private readonly IRepositorioPaises _repositorioPaises;
        private readonly IRepositorioTarifa _repositorioTarifa;
        private readonly IRepositorioGiro _repositorioGiro;
        private readonly IRepositorioRegion _repositorioregion;
        private readonly IRepositorioRutas _repositoriorutas;
        private readonly IRepositorioMCalle _repositorioMCalle;
        private readonly IRepositorioToma _repositorioMToma;
        private readonly IRepositorioBanqueta _RepositorioMBanqueta;
        private readonly IRepositorioBitacora _RepositorioBitacora;
        private readonly IRepositorioUsuarioPredio _repositorioUsuarioPredio;
        private readonly IRepositorioEstadopredio _repositorioestadopredio;
        private readonly IRepositorioUsuarioMedidor _repositoriousuariomedidor;
        private readonly IRepositorioDiametro _repositorioDiametro;
        private readonly IRepositorioMarcaMedidor _repositoriomarcamedidor;
        private readonly IRepositorioUbicacionMedidor _reposisotorioubmedidor;
        private readonly IRepositorioc_descuentos _repositorioDescuentos;
        private readonly IRepositorioEstadoToma _repositorioEstadoToma;
        private readonly IRespositorioDatosEmpresa _repositorioempresa;
        private readonly UserManager<UsuarioCore> _userManager;

       

        DeviceRgb ColordeReporte;

        public ContratosController(IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService,
            IRepositorioCalle repositoriocalle, IRepositorioColonias repositorioColonias, IRepositorioComunidades repositoriocomunidades, IRepositorioMunicipio repositorioMunicipio, IRepositorioEstados repositorioEstados,
            IRepositorioPaises repositorioPaises, IRepositorioTarifa repositorioTarifa, IRepositorioUsuario repositorioUsuario, IRepositorioGiro repositorioGiro, IRepositorioRegion repositorioregion, IRepositorioRutas repositoriorutas,
            IRepositorioMCalle repositorioMCalle, IRepositorioToma repositorioMToma, IRepositorioBanqueta RepositorioMBanqueta, IRepositorioBitacora _RepoBitacora, IRepositorioUsuarioPredio repositorioUsuarioPredio,
            IRepositorioEstadopredio repositorioestadopredio, UserManager<UsuarioCore> userManager, IRepositorioUsuarioMedidor repomed,
            IRepositorioDiametro diame, IRepositorioMarcaMedidor marmed, IRepositorioUbicacionMedidor reposisotorioubmedidor, IRepositorioc_descuentos repositorioDescuentos,
            IRepositorioEstadoToma repoedotoma, IRespositorioDatosEmpresa repositorioempresa)
        {

            _datosEmpresaService = datosEmpresaService;
            _pdfService = pdfService;
            _repositoriocalle = repositoriocalle;
            _repositorioColonias = repositorioColonias;
            _repositoriocomunidades = repositoriocomunidades;
            _repositorioMunicipio = repositorioMunicipio;
            _repositorioEstados = repositorioEstados;
            _repositorioPaises = repositorioPaises;
            _repositorioTarifa = repositorioTarifa;
            _repositorioUsuario = repositorioUsuario;
            _repositorioGiro = repositorioGiro;
            _repositorioregion = repositorioregion;
            _repositoriorutas = repositoriorutas;
            _repositorioMCalle = repositorioMCalle;
            _repositorioMToma = repositorioMToma;
            _repositorioUsuarioPredio = repositorioUsuarioPredio;
            _RepositorioMBanqueta = RepositorioMBanqueta;
            _RepositorioBitacora = _RepoBitacora;
            _repositorioestadopredio = repositorioestadopredio;
            _repositoriousuariomedidor = repomed;
            _repositorioDiametro = diame;
            _repositoriomarcamedidor = marmed;
            _userManager = userManager;
            _reposisotorioubmedidor = reposisotorioubmedidor;
            _repositorioDescuentos = repositorioDescuentos;
            _repositorioEstadoToma = repoedotoma;
            _repositorioempresa = repositorioempresa;
        }


        [HttpGet]
        public async Task<IActionResult> ContratoAgua(int IDUsuario)
        {
           
            // Obtener datos del organismo
            var datosOrganismo = await _repositorioempresa.ObtenerDatosSingletonAsync(1);

            // Obtener datos del usuario
            var datosUsuario = await _repositorioUsuario.ObtenerDetalleVAsync(IDUsuario);

            var datUsuario = await _repositorioUsuario.ObtenerDetalleAsync(IDUsuario);

            // Nombre del archivo temporal
            string nombreArchivo = $"Contrato_{datosUsuario.cuenta}.pdf";
            string rutaArchivo = Path.Combine(Path.GetTempPath(), nombreArchivo);

            // Crear el PDF
            using (var writer = new PdfWriter(rutaArchivo))
            using (var pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);


                await AgregarLogoAsync(document);

                await AddEncabezadoEmpresaContent(document);

                AddTituloContent(document, "Contrato de ");
                // Título del documento
            
                /// de aqui para abajo modificar
            

                // Información del usuario
                document.Add(new Paragraph("\nInformación del Usuario:").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"Cuenta: {datosUsuario.cuenta}").SetFontSize(12));
                document.Add(new Paragraph($"Nombre: {datosUsuario.NOMBRE}").SetFontSize(12));
                document.Add(new Paragraph($"Domicilio: {datosUsuario.Calle} {datosUsuario.numext} {datosUsuario.numint} {datosUsuario.Comunidad}").SetFontSize(12));


                // Cierre del documento
                document.Add(new Paragraph("\n\nFirma del Usuario: ____________________________").SetFontSize(12).SetBold());
                document.Add(new Paragraph("Firma del Representante: ______________________").SetFontSize(12).SetBold());



                // aqui no mover
                document.Close();
            }
           
                // Leer el archivo generado para devolverlo como respuesta
                var fileBytes = System.IO.File.ReadAllBytes(rutaArchivo);

            // Eliminar el archivo temporal después de leerlo
            System.IO.File.Delete(rutaArchivo);

            // Devolver el archivo al navegador
            return File(fileBytes, "application/pdf", nombreArchivo);
        }



        private async Task AgregarLogoAsync(Document document)
        {
            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

            if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
            {
                // Si el logo no se carga correctamente
                return;
            }

            // Cargar la imagen desde el repositorio centralizado de los datos de la empresa
            ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
            Image imagen = new Image(imageData);

            // Ajustar la imagen
            imagen.ScaleToFit(100, 70);
            imagen.SetFixedPosition(1, 20, 720);

            // Agregar la imagen al documento
            ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
            document.Add(imagen);
            int r = color.Red;
            int g = color.Green;
            int b = color.Blue;
            ColordeReporte = new DeviceRgb(r, g, b);
        }

        private async Task AddEncabezadoEmpresaContent(Document document)
        {
            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

            // Verifica que ColorReporte no sea NULL antes de crear la instancia de ClsColoresReporte


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize12 = 12;
            float fontSize10 = 10;
            float fontSize8 = 8;

            // Crear una tabla con una columna
            Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

            // Agregar los encabezados de esta tabla en particular
            Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
            tableEncabezado.AddHeaderCell(cell);

            Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
            tableEncabezado.AddHeaderCell(cell2);

            Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
            tableEncabezado.AddHeaderCell(cell3);


            // X, Y, Width (ajustar según sea necesario)

            document.Add(tableEncabezado);
        }

        private void AddTituloContent(Document document, string tituloReporte)
        {


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize12 = 12;
            float fontSize10 = 10;
            float fontSize8 = 8;
            float fontSize6 = 6;
            float fontSize7 = 7;

            // Crear una tabla con una columna

            Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            Cell cell = new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableTitulo.AddHeaderCell(cell);


            Cell cell2 = new Cell().Add(new Paragraph(tituloReporte).SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableTitulo.AddHeaderCell(cell2);

            String fechaActual = DateTime.Now.ToLongDateString();

            Cell cell3 = new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize6).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER); // Centrando el texto
            cell3.SetHorizontalAlignment(HorizontalAlignment.LEFT);
            tableTitulo.AddHeaderCell(cell3);

            tableTitulo.SetPaddingBottom(10);
            
            document.Add(tableTitulo);

        }

        public async Task<IActionResult> BajaTemporal(int IDUsuario)
        {

            // Obtener datos del organismo
            var datosOrganismo = await _repositorioempresa.ObtenerDatosSingletonAsync(1);

            // Obtener datos del usuario
            var datosUsuario = await _repositorioUsuario.ObtenerDetalleVAsync(IDUsuario);

            // Nombre del archivo temporal
            string nombreArchivo = $"Contrato_{datosUsuario.cuenta}.pdf";
            string rutaArchivo = Path.Combine(Path.GetTempPath(), nombreArchivo);

            // Crear el PDF
            using (var writer = new PdfWriter(rutaArchivo))
            using (var pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);


                await AgregarLogoAsync(document);

                await AddEncabezadoEmpresaConten(document);

                AddTituloConten(document, "Contrato de Baja Temporal  ");
                // Título del documento

                /// de aqui para abajo modificar


                // Información del usuario
                document.Add(new Paragraph("\nDatos del Usuario:")
                    .SetFontSize(14)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph($"Contrato No. {datosUsuario.Toma}").SetFontSize(12));
                document.Add(new Paragraph($"Nombre del Solicitante: {datosUsuario.NOMBRE}").SetFontSize(12));
                document.Add(new Paragraph($"Domicilio : {datosUsuario.Calle}").SetFontSize(12));


                document.Add(new Paragraph("\nDatos de la Toma de Agua:")
                    .SetFontSize(14)
                    .SetBold()
                   .SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph($"Municipio. {datosUsuario.IDMunicipio} Localidad. {datosUsuario.IDComunidad}").SetFontSize(12));
                document.Add(new Paragraph($"Calle: {datosUsuario.IDCalle}").SetFontSize(12));
                document.Add(new Paragraph($"Entre la calle de. {datosUsuario.Calle} y la calle. {datosUsuario.Calle}").SetFontSize(12));
                document.Add(new Paragraph("\nDatos de la Toma de Agua:").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"Municipio. {datosUsuario.IDMunicipio} Localidad. {datosUsuario.IDComunidad}").SetFontSize(12));

                document.Add(new Paragraph("\n\nCon base en el Articulo No. 33 fracción I, II y III de la Ley del Agua y Alcantarillado del Estado de Hidalgo, a partir del mes de ___ del año ___\r\nMe comprometo a cumplir con una la cuota mensual vigente de: $_____\r\n(___________), correspondiente al 50% del pago normal por concepto de mantenimiento de la red de distribución en tanto no haga uso del servicio de agua potable de la toma cuyo número de contrato es el anteriormente mencionado. De igual manera me doy por enterado que de hacer uso del servicio sin previo aviso a este Organismo CAAMPAO, me haré acreedor a las sanciones y multas correspondientes al artículo No. 91, 92, 93 y 94 de la citada Ley.\r\nNota: La CAAMPAO realizará revisiones domiciliarias periódicas").SetFontSize(12));

                // Cierre del documento
                document.Add(new Paragraph("\n\nFirma del Usuario: ____________________________").SetFontSize(12).SetBold());
                document.Add(new Paragraph("Firma del Representante: ______________________").SetFontSize(12).SetBold());



                // aqui no mover
                document.Close();
            }

            // Leer el archivo generado para devolverlo como respuesta
            var fileBytes = System.IO.File.ReadAllBytes(rutaArchivo);

            // Eliminar el archivo temporal después de leerlo
            System.IO.File.Delete(rutaArchivo);

            // Devolver el archivo al navegador
            return File(fileBytes, "application/pdf", nombreArchivo);
        }

        public async Task<IActionResult> BajaDefinitiva(int IDUsuario)
        {

            // Obtener datos del organismo
            var datosOrganismo = await _repositorioempresa.ObtenerDatosSingletonAsync(1);

            // Obtener datos del usuario
            var datosUsuario = await _repositorioUsuario.ObtenerDetalleVAsync(IDUsuario);

            // Nombre del archivo temporal
            string nombreArchivo = $"Contrato_{datosUsuario.cuenta}.pdf";
            string rutaArchivo = Path.Combine(Path.GetTempPath(), nombreArchivo);

            // Crear el PDF
            using (var writer = new PdfWriter(rutaArchivo))
            using (var pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);


                await AgregarLogoAsync(document);

                await AddEncabezadoEmpresaConten(document);

                AddTituloConten(document, "Contrato de Baja Definitiva ");
                // Título del documento

                /// de aqui para abajo modificar


                // Información del usuario
                document.Add(new Paragraph("\nDatos del Usuario:")
                    .SetFontSize(14)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph($"Contrato No. {datosUsuario.Toma}").SetFontSize(12));
                document.Add(new Paragraph($"Nombre del Solicitante: {datosUsuario.NOMBRE}").SetFontSize(12));
                document.Add(new Paragraph($"Domicilio : {datosUsuario.Calle}").SetFontSize(12));


                document.Add(new Paragraph("\nDatos de la Toma de Agua:")
                    .SetFontSize(14)
                    .SetBold()
                   .SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph($"Municipio. {datosUsuario.IDMunicipio} Localidad. {datosUsuario.IDComunidad}").SetFontSize(12));
                document.Add(new Paragraph($"Calle: {datosUsuario.IDCalle}").SetFontSize(12));
                document.Add(new Paragraph($"Entre la calle de. {datosUsuario.Calle} y la calle. {datosUsuario.Calle}").SetFontSize(12));
                

                document.Add(new Paragraph("\n\nCon base en el Articulo No. 33 fracción I, II y III de la Ley del Agua y Alcantarillado del Estado de Hidalgo, a partir del mes de ___ del año ___\r\nMe comprometo a cumplir con una la cuota mensual vigente de: $_____\r\n(___________), correspondiente al 50% del pago normal por concepto de mantenimiento de la red de distribución en tanto no haga uso del servicio de agua potable de la toma cuyo número de contrato es el anteriormente mencionado. De igual manera me doy por enterado que de hacer uso del servicio sin previo aviso a este Organismo CAAMPAO, me haré acreedor a las sanciones y multas correspondientes al artículo No. 91, 92, 93 y 94 de la citada Ley.\r\nNota: La CAAMPAO realizará revisiones domiciliarias periódicas").SetFontSize(12));

                // Cierre del documento
                document.Add(new Paragraph("\n\nFirma del Usuario: ____________________________").SetFontSize(12).SetBold());
                document.Add(new Paragraph("Firma del Representante: ______________________").SetFontSize(12).SetBold());



                // aqui no mover
                document.Close();
            }

            // Leer el archivo generado para devolverlo como respuesta
            var fileBytes = System.IO.File.ReadAllBytes(rutaArchivo);

            // Eliminar el archivo temporal después de leerlo
            System.IO.File.Delete(rutaArchivo);

            // Devolver el archivo al navegador
            return File(fileBytes, "application/pdf", nombreArchivo);
        }



        private async Task AgregarLogoAsyn(Document document)
        {
            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

            if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
            {
                // Si el logo no se carga correctamente
                return;
            }

            // Cargar la imagen desde el repositorio centralizado de los datos de la empresa
            ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
            Image imagen = new Image(imageData);

            // Ajustar la imagen
            imagen.ScaleToFit(100, 70);
            imagen.SetFixedPosition(1, 20, 720);

            // Agregar la imagen al documento
            ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
            document.Add(imagen);
            int r = color.Red;
            int g = color.Green;
            int b = color.Blue;
            ColordeReporte = new DeviceRgb(r, g, b);
        }

        private async Task AddEncabezadoEmpresaConten(Document document)
        {
            var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

            // Verifica que ColorReporte no sea NULL antes de crear la instancia de ClsColoresReporte


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize12 = 12;
            float fontSize10 = 10;
            float fontSize8 = 8;

            // Crear una tabla con una columna
            Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

            // Agregar los encabezados de esta tabla en particular
            Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
            tableEncabezado.AddHeaderCell(cell);

            Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
            tableEncabezado.AddHeaderCell(cell2);

            Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
            tableEncabezado.AddHeaderCell(cell3);


            // X, Y, Width (ajustar según sea necesario)

            document.Add(tableEncabezado);
        }




        private void AddTituloConten(Document document, string tituloReporte)
        {


            // Definir el tamaño de la fuente
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            float fontSize12 = 12;
            float fontSize10 = 10;
            float fontSize8 = 8;
            float fontSize6 = 6;
            float fontSize7 = 7;

            // Crear una tabla con una columna

            Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();

            // Agregar los encabezados de está tabla en particular
            Cell cell = new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableTitulo.AddHeaderCell(cell);


            Cell cell2 = new Cell().Add(new Paragraph(tituloReporte).SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER); // Centrando el texto
            tableTitulo.AddHeaderCell(cell2);

            String fechaActual = DateTime.Now.ToLongDateString();

            Cell cell3 = new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize6).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER); // Centrando el texto
            cell3.SetHorizontalAlignment(HorizontalAlignment.LEFT);
            tableTitulo.AddHeaderCell(cell3);

            tableTitulo.SetPaddingBottom(10);

            document.Add(tableTitulo);

        }
        //public async Task<IActionResult> Baja(int IDUsuario)
       // {

            // Obtener datos del organismo
            //
            // Obtener datos del usuario
            //var datosUsuario = await _repositorioUsuario.ObtenerDetalleVAsync(IDUsuario);

            // Nombre del archivo temporal
            //string nombreArchivo = $"Contrato_{datosUsuario.cuenta}.pdf";
            //string rutaArchivo = Path.Combine(Path.GetTempPath(), nombreArchivo);

            // Crear el PDF
            //using (var writer = new PdfWriter(rutaArchivo))
            //using (var pdf = new PdfDocument(writer))
            //{
                //// <summary>
                /// Document document = new Document(pdf);
                /// </summary>
                /// <param name=""></param>
                /// <returns></returns>


                //await AgregarLogoAsync(document);

              //  await AddEncabezadoEmpresaConten(document);

                //AddTituloConten(document, "Contrato de Baja ");
                // Título del documento

                /// de aqui para abajo modificar


                // Información del usuario
               // document.Add(new Paragraph("\nA QUIEN CORRESPONDA:").SetFontSize(14).SetBold());
               // document.Add(new Paragraph("\nPRESENTE:").SetFontSize(14));


                //document.Add(new Paragraph("\n\nQUIEN SUSCRIBE, ING. ALDO DAVID PEREZ CEDILLO, JEFE DEL ÁREA COMERCIAL DE LA COMISIÓN DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE PROGRESO DE ÁLVARO OBREGÓN HIDALGO." +
                   // " \r\n\r\nDESPUES DE REVISAR EL INMUEBLE 175, A NOMBRE DE INES GASPAR RECENDIZ, UBICADO EN CALLE 16 DE SEPTIEMBRE 50, COL. CENTRO,        C.P. 42730; EN PROGRESO DE OBREGÓN; HIDALGO, EL MENCIONADO CONTRATO SE ENCUENTRA AL CORRIENTE Y CUBIERTA LA TOTALIDAD DEL PAGO POR SERVICIO DE AGUA POTABLE HASTA EL MES DE SEPTIEMBRE DEL 2024." +
                   // "\r\nSE EXTIENDE LA PRESENTE CONSTANCIA DE NO ADEUDO A LOS 17 DIAS DEL MES DE OCTUBRE DEL AÑO 2024; PARA LOS FINES LEGALES QUE AL INTERESADO CONVENGA EN PROGRESO DE OBREGÓN HIDALGO.").SetFontSize(12).SetBold());

                //// Cierre del documento
                //document.Add(new Paragraph("\n\nATENTAMENTE")
                // .SetFontSize(14)
                  //  .SetBold()
                  //  .SetTextAlignment(TextAlignment.CENTER));
               // document.Add(new Paragraph("AREA COMERCIAL")
                   // .SetFontSize(14)
                  //  .SetBold()
                  //  .SetTextAlignment(TextAlignment.CENTER));



                // aqui no mover
               // document.Close();
            //}

            // Leer el archivo generado para devolverlo como respuesta
            //var fileBytes = System.IO.File.ReadAllBytes(rutaArchivo);
        
            // Eliminar el archivo temporal después de leerlo
            //System.IO.File.Delete(rutaArchivo);

            // Devolver el archivo al navegador
            //return File(fileBytes, "application/pdf", nombreArchivo);
        //}
        }
    }


        
    

