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
            _repositorioColonias = repositorioColonias;
        }


        [HttpGet]
        public async Task<IActionResult> ContratoAgua(int IDUsuario)
            

        {


            // Obtener datos del organismo
            var datosOrganismo = await _repositorioempresa.ObtenerDatosSingletonAsync(1);

            // Obtener datos del usuario
            var datosUsuario = await _repositorioUsuario.ObtenerDetalleVAsync(IDUsuario);

//            var datUsuario = await _repositorioUsuario.ObtenerDetalleAsync(IDUsuario);

            // Nombre del archivo temporal
            string nombreArchivo = $"Contrato_{datosUsuario.Cuenta}.pdf";
            string rutaArchivo = Path.Combine(Path.GetTempPath(), nombreArchivo);

            // Crear el PDF
            using (var writer = new PdfWriter(rutaArchivo))
            using (var pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);

                await AgregarLogoAsync(document);
                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Contrato para servicio de agua y alcantarillado");
                document.Add(new Paragraph("\n___________________________________________________________________").SetFontSize(14).SetBold());

                // Información del usuario
                document.Add(new Paragraph("\nInformación del Usuario:").SetFontSize(8).SetBold());
                document.Add(new Paragraph($"Cuenta: {datosUsuario.Cuenta}").SetFontSize(8));
                document.Add(new Paragraph($"Nombre: {datosUsuario.Nombre}").SetFontSize(8));
                document.Add(new Paragraph($"Domicilio: {datosUsuario.Calle} {datosUsuario.NumExt} {datosUsuario.NumInt} {datosUsuario.Comunidad}").SetFontSize(9));

                document.Add(new Paragraph($"CONTRATO QUE CELEBRAN POR UNA PARTE {datosOrganismo.NombreEmpresa} {datosUsuario.IDMunicipio},{datosUsuario.IDEstado} REPRESENTADA POR {datosOrganismo.NombreDirectorComercial} Y A QUIEN EN LO SUCESIVO SE DENOMINARA “LA COMISION” Y POR LA OTRA EL C. GRUPO DE ZORRO ABARROTERO, S DE R.L. DE C.V. QUIEN EN LO SUCESIVO SE DENOMINARA “EL USUARIO” Y QUE PRESENTA \r\nLA SIGUIENTE ESCRITURA Y CUYO OBJETO SERA EL SUMINISTRO DE AGUA POTABLE DE ACUERDO A LO SEÑALADO POR LOS ARTICULOS 1,2,3,22,30,32,82,83,84,105,109, 115, 124, 126, 141 Y 164 DE LA LEY ESTATAL DE AGUA POTABLE Y ALCANTARILLADO, Y AL TENOR DE LAS").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n____________________________________________________CLAUSULAS______________________________________________________").SetFontSize(8).SetTextAlignment(TextAlignment.CENTER));


                document.Add(new Paragraph("\nPRIMERA.- El servicio será proporcionado al predio ubicado en: ENTRADA DE CHAPULTEPEC S/N ACTUALMENTE NÚMERO 11, DE LA CALLE DE CHURUBUSCO, colonia OBRERA ACTOPAN").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Segunda cláusula
                string texto = "\nSEGUNDA.- El servicio tendrá las siguientes características: " +
                "\n clase de servicio: comercial " +
                "\n Tarifa: comercial fija";
                document.Add(new Paragraph(texto).SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Tercera cláusula
                document.Add(new Paragraph("\nTERCERA.- Una vez verificada la lectura del micro medidor instalado se entregará en el predio del USUARIO, independientemente del giro o establecimiento, un aviso a efecto de que a partir de ese momento cubra el importe que corresponda al mes o periodo de servicio.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Quinta cláusula
                document.Add(new Paragraph("\nQUINTA.- El USUARIO pagará el servicio de conformidad con las tarifas aprobadas y dentro del uso o giro en que sea incluido su servicio, los pagos serán efectuados en moneda nacional de curso legal en las oficinas de “LA COMISION” o en el lugar que para tal fin autorice, dentro de los dieciocho días posteriores al mes en que se haya otorgado el servicio.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Sexta cláusula
                document.Add(new Paragraph("\nSEXTA.- La falta de pago del servicio por dos periodos o meses consecutivos faculta a “LA COMISION” para SUSPENDER EL SERVICIO DE AGUA POTABLE; ASÍ COMO PARA EL COBRO DE LOS RECARGOS Y REZAGOS RESPECTIVOS. Así mismo podrá hacerse efectivo el cobro mediante los procedimientos económico-coactivos de conformidad con las disposiciones legales aplicables.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Séptima cláusula
                document.Add(new Paragraph("\nSÉPTIMA.- En caso de que el servicio solicitado por “EL USUARIO” sea conectado y no se instale aparato micro medidor, mientras este es instalado, “el usuario” pagará los derechos correspondientes conforme a la cuota fija que señale “LA COMISION”, de conformidad con las Cuotas y Tarifas aprobadas, tomando en consideración el consumo probable, pero en ningún caso esta podrá ser menor a la cuota mínima establecida por la tarifa del servicio de que se trata.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Octava cláusula
                document.Add(new Paragraph("\nOCTAVA.- Cuando no pueda leerse el consumo marcado por el micro medidor, debido a desperfectos en el aparato o por motivos imputables a los propietarios o poseedores de los predios, se calculará el consumo promediando el del periodo anterior, debiendo “EL USUARIO” pagar la reparación o sustitución del medidor correspondiente; independientemente de las multas o sanciones a que se hiciere acreedor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Novena cláusula
                document.Add(new Paragraph("\nNOVENA.- “EL USUARIO” se obliga a permitir el acceso al inmueble en el que se instale la toma a fin de que el personal de LA COMISION realice las verificaciones y mantenimiento correspondientes.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));


                ;

                document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));







                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Contrato para servicio de agua y alcantarillado");
                document.Add(new Paragraph("\n___________________________________________________________________").SetFontSize(14).SetBold());






                document.Add(new Paragraph("\n DECIMA.- Cuando el aparato medidor instalado sufra algún daño o presente fuga,  “EL USUARIO”  deberá reportarlo de inmediato a “LA COMISION” para que proceda a su reparación o sus tución, independientemente de las multas o sanciones a que se hiciere acreedor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA PRIMERA.- En caso de que  “EL USUARIO” tenga que ejecutar obras de construcción o reconstrucción del edificio, desocupando el inmueble, deberá solicitar la suspención de la toma, una vez que tenga de las autoridades sanitarias y municipales la constancia correspondiente de la desocupación.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA SEGUNDA.- Cuando “EL USUARIO” tenga la necesidad de dejar de usar el agua, deberá solicitar por escrito a la comisión para que esta proceda a cobrar la cuota mínima.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA TERCERA.- “LA COMISION” podrá suspender el servicio temporalmente por causas de fuerza mayor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA CUARTA.- “EL USUARIO”  se compromete a no re rar, ni modificar las instalaciones del aparato medidor y únicamente permi rá que sea revisado, operado y re rado por el personal oficial que designe “LA COMISION” obligándose a cubrir y responder de los daños y perjuicios ocasionados por personas extrañas al servicio, independientemente de as multas o sanciones a que se hiciere acreedor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA QUINTA.- “EL USUARIO” se da por enterado y reconoce que no podrá permi r ni conceder derivaciones de las instalaciones del servicio de agua potable que reciba, a otra u otros edificios, predios, giros o establecimientos así como de que en caso de incurrir en algún acto de los anteriormente citados, “LA COMISION” impondrá las sanciones correspondientes conforme a las leyes y reglamentos aplicacables.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA SEXTA.- La facultad económica-coac va, se ejercerá en contra del predio que se menciona en el presente contrato y a cargo del propietario del inmueble.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA SEPTIMA. -Solo \"LA COMISION\" tendráatribuciones para modificar las condiciones hodráulicas de la red de distrivución, en función de la capacidad de sus intalaciones y de la cuan a integral de la demanda del servicio, construyéndose en autoridad inmediata y exclusiva para regularizar los caudales de acuerdo con las funciones de la relación Necesidad-Capacidad. Debiendo el usuario respetar desde ahora y en el futuro las disposiciones que para tales fines dicte \"LA COMISION\".").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA OCTAVA.- “EL USUARIO” se obliga a no causar daño ni perjuicio a las instalaciones del sistema en detrimento de los demás usuarios y el propio sistema, ya sea ejerciendo u omi endo actos o hechos encaminados a tales fines.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA NOVENA.- La responsabilidad de “LA COMISION” cesa precisamente en el punto de entrega de servicio a “EL USUARIO”, será de la exclusiva responsabilidad del mismo.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n VIGESIMA.- “LA COMISION” tendrá derecho, sin restricción alguna por parte de  “EL USUARIO” para instalar, extender, reparar o sus tuir la línea, equipo de medición y demás materiales necesarios para el servicio objeto de este contrato y que correspondan a “LA COMISION”. Estando enteradas las partes del contenido del presente contrato, lo firman sin que medie para tal efecto vicio de consenmiento alguno y enterado de los efectos legales a que haya lugar. Actopan,  Hidalgo a sábado, 1 de enero de 2000").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Cierre del documento
                document.Add(new Paragraph("\n\nFirma del Usuario: ____________________________").SetFontSize(12).SetBold());
                document.Add(new Paragraph("Firma del Representante: ______________________").SetFontSize(12).SetBold());


                // Cierre del documento
                // Cierre del documento
                document.Add(
                    new Paragraph("Firma del Usuario: ____________________________").SetFontSize(8).SetTextAlignment(TextAlignment.LEFT));

                document.Add(
                    new Paragraph("Firma del Representante: ______________________")
                        .SetFontSize(8)
                        .SetTextAlignment(TextAlignment.RIGHT)




                );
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
            float fontSize12 = 10;
            float fontSize10 = 10;
            float fontSize8 = 10;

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
            float fontSize12 = 9;
            float fontSize10 = 9;
            float fontSize8 = 9;
            float fontSize6 = 9;
            float fontSize7 = 9;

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
            string nombreArchivo = $"Contrato_{datosUsuario.Cuenta}.pdf";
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
                document.Add(new Paragraph($"Nombre del Solicitante: {datosUsuario.Nombre}").SetFontSize(12));
                document.Add(new Paragraph($"Domicilio : {datosUsuario.Calle} {datosUsuario.NumExt} {datosUsuario.NumInt} ").SetFontSize(12));


                document.Add(new Paragraph("\nDatos de la Toma de Agua:")
                    .SetFontSize(14)
                    .SetBold()
                   .SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph($"Municipio. {datosUsuario.IDMunicipio} Localidad. {datosUsuario.IDComunidad}").SetFontSize(12));
                document.Add(new Paragraph($"Calle: {datosUsuario.IDCalle}").SetFontSize(12));
               // document.Add(new Paragraph($"Entre la calle de. {datosUsuario.Calle} y la calle. {datosUsuario.Calle}").SetFontSize(12));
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
            string nombreArchivo = $"Contrato_{datosUsuario.Cuenta}.pdf";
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
                document.Add(new Paragraph($"Nombre del Solicitante: {datosUsuario.Nombre}").SetFontSize(12));
                document.Add(new Paragraph($"Domicilio :  {datosUsuario.Calle} {datosUsuario.NumExt} {datosUsuario.NumInt} ,{datosUsuario.NombreAsentamiento}  ").SetFontSize(12));


                document.Add(new Paragraph("\nDatos de la Toma de Agua:")
                    .SetFontSize(14)
                    .SetBold()
                   .SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph($"Municipio. {datosUsuario.IDMunicipio} Localidad. {datosUsuario.IDComunidad}").SetFontSize(12));
                document.Add(new Paragraph($"Calle: {datosUsuario.IDCalle}").SetFontSize(12));
                //document.Add(new Paragraph($"Entre la calle de. {datosUsuario.calle} y la calle. {datosUsuario.calle}").SetFontSize(12));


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


        public async Task<IActionResult> ContratoNom(int IDUsuario)


        {


            // Obtener datos del organismo
            var datosOrganismo = await _repositorioempresa.ObtenerDatosSingletonAsync(1);

            // Obtener datos del usuario
            var datosUsuario = await _repositorioUsuario.ObtenerDetalleVAsync(IDUsuario);

          //  var datUsuario = await _repositorioUsuario.ObtenerDetalleAsync(IDUsuario);

            // Nombre del archivo temporal
            string nombreArchivo = $"Contrato_{datosUsuario.Cuenta}.pdf";
            string rutaArchivo = Path.Combine(Path.GetTempPath(), nombreArchivo);

            // Crear el PDF
            using (var writer = new PdfWriter(rutaArchivo))
            using (var pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);

                await AgregarLogoAsync(document);
                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Contrato para cambio de nombre");
                document.Add(new Paragraph("\n___________________________________________________________________").SetFontSize(14).SetBold());

                // Información del usuario
                document.Add(new Paragraph("\nInformación del Usuario:").SetFontSize(8).SetBold());
                document.Add(new Paragraph($"Cuenta: {datosUsuario.Cuenta}").SetFontSize(8));
                document.Add(new Paragraph($"Nombre: {datosUsuario.Nombre}").SetFontSize(8));
                document.Add(new Paragraph($"Domicilio: {datosUsuario.Calle} {datosUsuario.NumExt} {datosUsuario.NumInt},{datosUsuario.NombreAsentamiento}, {datosUsuario.Comunidad}").SetFontSize(9));

                document.Add(new Paragraph($"CONTRATO QUE CELEBRAN POR UNA PARTE {datosOrganismo.NombreEmpresa} {datosUsuario.IDMunicipio},{datosUsuario.IDEstado} REPRESENTADA POR {datosOrganismo.NombreDirectorComercial} Y A QUIEN EN LO SUCESIVO SE DENOMINARA “LA COMISION” Y POR LA OTRA EL C. GRUPO DE ZORRO ABARROTERO, S DE R.L. DE C.V. QUIEN EN LO SUCESIVO SE DENOMINARA “EL USUARIO” Y QUE PRESENTA \r\nLA SIGUIENTE ESCRITURA Y CUYO OBJETO SERA EL SUMINISTRO DE AGUA POTABLE DE ACUERDO A LO SEÑALADO POR LOS ARTICULOS 1,2,3,22,30,32,82,83,84,105,109, 115, 124, 126, 141 Y 164 DE LA LEY ESTATAL DE AGUA POTABLE Y ALCANTARILLADO, Y AL TENOR DE LAS").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n____________________________________________________CLAUSULAS______________________________________________________").SetFontSize(8).SetTextAlignment(TextAlignment.CENTER));


                document.Add(new Paragraph("\nPRIMERA.- El servicio será proporcionado al predio ubicado en: ENTRADA DE CHAPULTEPEC S/N ACTUALMENTE NÚMERO 11, DE LA CALLE DE CHURUBUSCO, colonia OBRERA ACTOPAN").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Segunda cláusula
                string texto = "\nSEGUNDA.- El servicio tendrá las siguientes características: " +
                "\n clase de servicio: comercial " +
                "\n Tarifa: comercial fija";
                document.Add(new Paragraph(texto).SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Tercera cláusula
                document.Add(new Paragraph("\nTERCERA.- Una vez verificada la lectura del micro medidor instalado se entregará en el predio del USUARIO, independientemente del giro o establecimiento, un aviso a efecto de que a partir de ese momento cubra el importe que corresponda al mes o periodo de servicio.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Quinta cláusula
                document.Add(new Paragraph("\nQUINTA.- El USUARIO pagará el servicio de conformidad con las tarifas aprobadas y dentro del uso o giro en que sea incluido su servicio, los pagos serán efectuados en moneda nacional de curso legal en las oficinas de “LA COMISION” o en el lugar que para tal fin autorice, dentro de los dieciocho días posteriores al mes en que se haya otorgado el servicio.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Sexta cláusula
                document.Add(new Paragraph("\nSEXTA.- La falta de pago del servicio por dos periodos o meses consecutivos faculta a “LA COMISION” para SUSPENDER EL SERVICIO DE AGUA POTABLE; ASÍ COMO PARA EL COBRO DE LOS RECARGOS Y REZAGOS RESPECTIVOS. Así mismo podrá hacerse efectivo el cobro mediante los procedimientos económico-coactivos de conformidad con las disposiciones legales aplicables.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Séptima cláusula
                document.Add(new Paragraph("\nSÉPTIMA.- En caso de que el servicio solicitado por “EL USUARIO” sea conectado y no se instale aparato micro medidor, mientras este es instalado, “el usuario” pagará los derechos correspondientes conforme a la cuota fija que señale “LA COMISION”, de conformidad con las Cuotas y Tarifas aprobadas, tomando en consideración el consumo probable, pero en ningún caso esta podrá ser menor a la cuota mínima establecida por la tarifa del servicio de que se trata.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Octava cláusula
                document.Add(new Paragraph("\nOCTAVA.- Cuando no pueda leerse el consumo marcado por el micro medidor, debido a desperfectos en el aparato o por motivos imputables a los propietarios o poseedores de los predios, se calculará el consumo promediando el del periodo anterior, debiendo “EL USUARIO” pagar la reparación o sustitución del medidor correspondiente; independientemente de las multas o sanciones a que se hiciere acreedor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Novena cláusula
                document.Add(new Paragraph("\nNOVENA.- “EL USUARIO” se obliga a permitir el acceso al inmueble en el que se instale la toma a fin de que el personal de LA COMISION realice las verificaciones y mantenimiento correspondientes.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));


                ;

                document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));







                await AddEncabezadoEmpresaContent(document);
                AddTituloContent(document, "Contrato para cambio de nombre");
                document.Add(new Paragraph("\n___________________________________________________________________").SetFontSize(14).SetBold());






                document.Add(new Paragraph("\n DECIMA.- Cuando el aparato medidor instalado sufra algún daño o presente fuga,  “EL USUARIO”  deberá reportarlo de inmediato a “LA COMISION” para que proceda a su reparación o sus tución, independientemente de las multas o sanciones a que se hiciere acreedor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA PRIMERA.- En caso de que  “EL USUARIO” tenga que ejecutar obras de construcción o reconstrucción del edificio, desocupando el inmueble, deberá solicitar la suspención de la toma, una vez que tenga de las autoridades sanitarias y municipales la constancia correspondiente de la desocupación.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA SEGUNDA.- Cuando “EL USUARIO” tenga la necesidad de dejar de usar el agua, deberá solicitar por escrito a la comisión para que esta proceda a cobrar la cuota mínima.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA TERCERA.- “LA COMISION” podrá suspender el servicio temporalmente por causas de fuerza mayor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA CUARTA.- “EL USUARIO”  se compromete a no re rar, ni modificar las instalaciones del aparato medidor y únicamente permi rá que sea revisado, operado y re rado por el personal oficial que designe “LA COMISION” obligándose a cubrir y responder de los daños y perjuicios ocasionados por personas extrañas al servicio, independientemente de as multas o sanciones a que se hiciere acreedor.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA QUINTA.- “EL USUARIO” se da por enterado y reconoce que no podrá permi r ni conceder derivaciones de las instalaciones del servicio de agua potable que reciba, a otra u otros edificios, predios, giros o establecimientos así como de que en caso de incurrir en algún acto de los anteriormente citados, “LA COMISION” impondrá las sanciones correspondientes conforme a las leyes y reglamentos aplicacables.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA SEXTA.- La facultad económica-coac va, se ejercerá en contra del predio que se menciona en el presente contrato y a cargo del propietario del inmueble.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n DECIMA SEPTIMA. -Solo \"LA COMISION\" tendráatribuciones para modificar las condiciones hodráulicas de la red de distrivución, en función de la capacidad de sus intalaciones y de la cuan a integral de la demanda del servicio, construyéndose en autoridad inmediata y exclusiva para regularizar los caudales de acuerdo con las funciones de la relación Necesidad-Capacidad. Debiendo el usuario respetar desde ahora y en el futuro las disposiciones que para tales fines dicte \"LA COMISION\".").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA OCTAVA.- “EL USUARIO” se obliga a no causar daño ni perjuicio a las instalaciones del sistema en detrimento de los demás usuarios y el propio sistema, ya sea ejerciendo u omi endo actos o hechos encaminados a tales fines.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n  DECIMA NOVENA.- La responsabilidad de “LA COMISION” cesa precisamente en el punto de entrega de servicio a “EL USUARIO”, será de la exclusiva responsabilidad del mismo.").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                document.Add(new Paragraph("\n VIGESIMA.- “LA COMISION” tendrá derecho, sin restricción alguna por parte de  “EL USUARIO” para instalar, extender, reparar o sus tuir la línea, equipo de medición y demás materiales necesarios para el servicio objeto de este contrato y que correspondan a “LA COMISION”. Estando enteradas las partes del contenido del presente contrato, lo firman sin que medie para tal efecto vicio de consenmiento alguno y enterado de los efectos legales a que haya lugar. Actopan,  Hidalgo a sábado, 1 de enero de 2000").SetFontSize(8).SetTextAlignment(TextAlignment.JUSTIFIED));

                // Cierre del documento
                document.Add(new Paragraph("\n\nFirma del Usuario: ____________________________").SetFontSize(12).SetBold());
                document.Add(new Paragraph("Firma del Representante: ______________________").SetFontSize(12).SetBold());


                // Cierre del documento
                // Cierre del documento
                document.Add(
                    new Paragraph("Firma del Usuario: ____________________________").SetFontSize(8).SetTextAlignment(TextAlignment.LEFT));

                document.Add(
                    new Paragraph("Firma del Representante: ______________________")
                        .SetFontSize(8)
                        .SetTextAlignment(TextAlignment.RIGHT)




                );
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
        // Devolver el archivo al navegador
        [HttpGet]
        public async Task<IActionResult> Contratonoadeudo(int IDUsuario)
        {


            // Obtener datos del organismo
            var datosOrganismo = await _repositorioempresa.ObtenerDatosSingletonAsync(1);

            // Obtener datos del usuario
            var datosUsuario = await _repositorioUsuario.ObtenerDetalleVAsync(IDUsuario);

            // Nombre del archivo temporal
            string nombreArchivo = $"Contrato_{datosUsuario.Cuenta}.pdf";
            string rutaArchivo = Path.Combine(Path.GetTempPath(), nombreArchivo);

            // Crear el PDF
            using (var writer = new PdfWriter(rutaArchivo))
            using (var pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);


                await AgregarLogoAsync(document);

                await AddEncabezadoEmpresaContent(document);

                AddTituloContent(document, "CONSTANCIA DE NO ADEUDO");
                // Título del documento

                /// de aqui para abajo modificar


                // Información del usuario
                document.Add(new Paragraph("\nA QUIEN CORRESPONDA:").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"PRESENTE: ").SetFontSize(14).SetBold());
                document.Add(new Paragraph($" QUIEN SUSCRIBE, ING. ALDO DAVID PEREZ CEDILLO, JEFE DEL ÁREA COMERCIAL DE LA COMISIÓN DE AGUA Y ALCANTARILLADO DEL MUNICIPIO DE PROGRESO DE ÁLVARO OBREGÓN HIDALGO. \r\n").SetFontSize(12));
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"DESPUES DE REVISAR EL INMUEBLE 175, A NOMBRE DE {datosUsuario.Nombre}, UBICADO {datosUsuario.Calle} {datosUsuario.NumExt} {datosUsuario.NumInt} {datosUsuario.Comunidad},{datosUsuario.Cp}  HIDALGO, EL MENCIONADO CONTRATO SE ENCUENTRA AL CORRIENTE Y CUBIERTA LA TOTALIDAD DEL PAGO POR SERVICIO DE AGUA POTABLE asta la fecha {datosUsuario.Fecha}.\r\n").SetFontSize(12));
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"").SetFontSize(14));
                document.Add(new Paragraph($"SE EXTIENDE LA PRESENTE CONSTANCIA DE NO ADEUDO A LOS 17 DIAS {datosUsuario.Fecha}; PARA LOS FINES LEGALES QUE AL INTERESADO CONVENGA EN PROGRESO DE OBREGÓN HIDALGO.\r\n").SetFontSize(12));
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"\r\nA T E N T A M E N T E.\r\n").SetFontSize(14).SetBold().SetTextAlignment(TextAlignment.CENTER));
                document.Add(new Paragraph($"").SetFontSize(14).SetBold());
                document.Add(new Paragraph($"\r\nÁREA COMERCIAL\r\n").SetFontSize(14).SetBold().SetBold().SetTextAlignment(TextAlignment.CENTER));
                // Cierre del documento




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
    }
}


        
    

