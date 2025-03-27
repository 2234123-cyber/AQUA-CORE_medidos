using AQUA_CORE.Controllers.AdminCatalog;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Models.Clientes;
using AQUA_CORE.Models.Padron;

using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;
using AQUA_CORE.Servicios.Servicios_PDF_Itext7;
using AQUA_CORE.ViewsModels;
using iText.Commons.Utils;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Events;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Colorspace;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIAAPI.Reportes;
using System;
using System.Diagnostics.Contracts;


namespace AQUA_CORE.Controllers.Padron
{
    public class ListadoContratoController : Controller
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
        private readonly UserManager<UsuarioCore> _userManager;
        private readonly IRepositorioDiametro _repositoriodiametro;
        private readonly IRepositorioFormaServicio _repositorioformaservicio;
        private readonly IRepositorioTipoContrato _repositoriotipocontrato;
        private readonly IRepositorioTipoUsuario _repositoriotipousuario;

        private int page;
        private int pageSize;

        public ListadoContratoController(IRespositorioDatosEmpresa datosEmpresaService, IPdfServicioCatalogo pdfService,
            IRepositorioCalle repositoriocalle, IRepositorioColonias repositorioColonias, IRepositorioComunidades repositoriocomunidades, IRepositorioMunicipio repositorioMunicipio, IRepositorioEstados repositorioEstados,
            IRepositorioPaises repositorioPaises, IRepositorioTarifa repositorioTarifa, IRepositorioUsuario repositorioUsuario, IRepositorioGiro repositorioGiro, IRepositorioRegion repositorioregion, IRepositorioRutas repositoriorutas,
            IRepositorioMCalle repositorioMCalle, IRepositorioToma repositorioMToma, IRepositorioBanqueta RepositorioMBanqueta, IRepositorioBitacora _RepoBitacora, IRepositorioUsuarioPredio repositorioUsuarioPredio,
            IRepositorioEstadopredio repositorioestadopredio, UserManager<UsuarioCore> userManager, IRepositorioUsuarioMedidor repomed,
            IRepositorioDiametro diame, IRepositorioMarcaMedidor marmed, IRepositorioUbicacionMedidor reposisotorioubmedidor, IRepositorioc_descuentos repositorioDescuentos,
            IRepositorioEstadoToma repoedotoma, IRepositorioDiametro repositoriodiametro, IRepositorioFormaServicio repositorioformaservicio, IRepositorioTipoContrato repositoriotipocontrato, IRepositorioTipoUsuario repositoriotipousuario )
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
            _repositoriodiametro = repositoriodiametro;
            _repositoriodiametro = repositoriodiametro;
            _repositorioformaservicio = repositorioformaservicio;
            _repositoriotipocontrato = repositoriotipocontrato;
            _repositoriotipousuario = repositoriotipousuario;
        }


        [HttpGet("ListadoContrato/Index")]
        public async Task<IActionResult> Index(string searchstring, int page = 1, int pageSize = 10)
        {
            ViewBag.searchstring = searchstring;

            // Filtra la lista de contratos según el valor de búsqueda
            var contrato = string.IsNullOrEmpty(searchstring)
                ? await _repositorioUsuario.ObtenerListadov()
                : await _repositorioUsuario.ObtenerListadovxnombre(searchstring);

            // Paginación: selecciona los elementos para la página actual
            var elementosPaginados = contrato.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // Calcula el total de páginas
            int count = contrato.Count();
            ViewBag.TotalPages = (int)Math.Ceiling((double)count / pageSize);
            ViewBag.CurrentPage = page;

            return View(elementosPaginados);
        }




        // GET: ListadoContrato/Create
        public async Task<IActionResult> Create()
        {

            var listaCalles = await _repositoriocalle.ObtenerListado();
            ViewBag.IDCalle = listaCalles;

            var listaColonias = await _repositorioColonias.ObtenerListado();
            ViewBag.IDColonia = listaColonias;

            var listaComunidades = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDComunidad = listaComunidades;

            var listaMunicipios = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDMunicipio = listaMunicipios;

            var listaEstados = await _repositorioEstados.ObtenerListado();
            ViewBag.IDEstado = listaEstados;

            var listaPaises = await _repositorioPaises.ObtenerListado();
            ViewBag.IDPais = listaPaises;

            var listaGiro = await _repositorioGiro.ObtenerListado();
            ViewBag.IDGiro = listaGiro;

            var listaTarifa = await _repositorioTarifa.ObtenerListadoAsync();
            ViewBag.IDTarifa = listaTarifa;

            var materialcalle = await _repositorioMCalle.ObtenerListado();
            ViewBag.IDMatcalle = materialcalle;

            var materialbanqueta = await _RepositorioMBanqueta.ObtenerListado();
            ViewBag.IDMatbanqueta = materialbanqueta;

            var materialtoma = await _repositorioMToma.ObtenerListado();
            ViewBag.IDMattoma = materialtoma;

            var diametro = await _repositoriodiametro.ObtenerListado();
            ViewBag.ID_Diametro = diametro;

            var empresa = await _datosEmpresaService.ObtenerDatosAsync();

            var formaservicio = await _repositorioformaservicio.ObtenerListadoAsync();
            ViewBag.formaservicio = formaservicio;

            var estadiopredio = await _repositorioestadopredio.ObtenerListado();
            ViewBag.estadopredio = estadiopredio;

            var tipocontrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.tipodecontrato = tipocontrato;

            var tipousuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.tipodeusuario = tipousuario;

            var descuentos = await _repositorioDescuentos.ObtenerListado();
            ViewBag.descuentos = descuentos;
           

            Usuario nuevaListaContrato = new Usuario();

            nuevaListaContrato.Latitud = empresa.latitud;
            nuevaListaContrato.Longitud = empresa.longitud;

            return View(nuevaListaContrato);
        }

        // POST: ListadoContrato/Create
        [HttpPost]
        public async Task<IActionResult> Create(Usuario contrato)
        {
            contrato.IDEstadotoma = 1;

            await _repositorioUsuario.CrearUsuario(contrato);

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> PedirNom(int id)
        {
            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(id);

                if (usuario == null)
                {
                    // Usuario no encontrado, puedes agregar un mensaje o redirigir a otra acción
                    ModelState.AddModelError("", "El usuario no fue encontrado.");
                    return RedirectToAction("Index"); // O muestra un mensaje de error
                }

                Pedirnombre pedir = new Pedirnombre
                {
                    Id = id,
                    Nombre = usuario.Nombre
                };

                return View(pedir);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los detalles del usuario: {ex.Message}");
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public async Task<IActionResult> PedirNom(Pedirnombre cambio, int Id, string Nombre, string Motivo)
        {
            ViewBag.Id = Id;
            ViewBag.Nombre = Nombre;
            ViewBag.Motivo = Motivo;

            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, devolver la vista con los datos actuales

                return View(cambio);
            }



            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleAsync(cambio.Id);

                // Modificar el nombre
                await _repositorioUsuario.PedirNom(cambio.Id, cambio.Nombre);



                // Registrar en bitácora
                bitacora bit = new bitacora
                {
                    Concepto = $"Modifica el nombre. Antes: {usuario.Nombre} Ahora: {cambio.Nombre}",
                    Fecha = DateTime.Now,
                    Evento = "Cambio de Nombre",
                    cuenta = usuario.Cuenta,
                    Hora = DateTime.Now.Hour + ":" + DateTime.Now.Minute,
                    Motivo = cambio.Motivo,

                };


                await _RepositorioBitacora.CrearAsync(bit);


                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al modificar el nombre del usuario: {ex.Message}");
                return View(cambio); // Devuelve a la vista para revisar el error
            }
        }

        [HttpGet]
        public async Task<IActionResult> cammedidor(int id)
        {
            try
            {
                // Obtener los detalles del medidor según el ID
               
                var marcas = await _repositoriomarcamedidor.ObtenerListado();

                var ubicaciones =await _reposisotorioubmedidor.ObtenerListado();

                var usuario = await _repositorioUsuario.ObtenerDetalleAsync(id);

                var yatienemedidor = await _repositoriousuariomedidor.ObtenerDetalleAsync(usuario.IDUsuario);
                ViewBag.usuario = usuario;
                ViewBag.marcas = marcas;
              
                ViewBag.ubicaciones = ubicaciones;




                if (yatienemedidor == null)
                {
                    cammedidor cammedidor1 = new cammedidor();

                    return View(cammedidor1);
                }
                else
                {
                    // Crear una nueva instancia del modelo cammcammedidor
                    cammedidor cammedidor = new cammedidor
                    {

                        IDUsuMed = yatienemedidor.IDUsuMed,        // Asignar el valor de IDUsuMed

                        idmarca = yatienemedidor.idmarca,          // Asignar el valor de idmarca
                        nodemedidor = yatienemedidor.nodemedidor,  // Asignar el valor de nodemedidor
                        EstadoMedidor = yatienemedidor.EstadoMedidor, // Asignar el valor de EstadoMedidor
                        ubmedidor = yatienemedidor.ubmedidor,      // Asignar el valor de ubmedidor
                        IDUser = yatienemedidor.IDUser             // Asignar el valor de IDUser

                    };
                    return View(cammedidor);
                }
                // Retornar la vista con el modelo cammcammedidor

            }
            catch (Exception ex)
            {
                // Si ocurre un error al obtener los detalles
                ModelState.AddModelError("", $"Error al cargar los detalles del medidor: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> cammedidor(cammedidor cambio,  string _Motivo)
        {
            // Enviar los valores necesarios a la vista mediante ViewBag
        
            ViewBag.Motivo = _Motivo;

            // Verificar si el modelo es válido
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, devolver la vista con los datos actuales
                return View(cambio);
            }

            try
            {
                // Obtener el detalle del medidor según el Id
                var usuario = await _repositorioUsuario.ObtenerDetalleAsync(cambio.IDUsuario);
                var usuariomed = await _repositoriousuariomedidor.ObtenerDetalleAsync(cambio.IDUsuario);

               // await _repositoriousuariomedidor.ModificarAsync
                // Modificar los datos del medidor
                // Suponiendo que "PedirNom" es un método que modifica la marca del medidor (o puedes adaptarlo según tus necesidades)
                //await _repositorioUsuario.PedirNom(cambio.Id, cambio.idmarca);  // Asumimos que "PedirNom" cambia el nombre o marca del medidor

                // Registrar el cambio en la bitácora
                bitacora bit = new bitacora
                {
                    Concepto = $"Modifica el medidor. nomedidor: {usuariomed.nodemedidor} Ahora: {cambio.nodemedidor}",
                    Fecha = DateTime.Now,
                    Evento = "Cambio de Medidor",
                    cuenta = usuario.Cuenta,
                    Hora = DateTime.Now.Hour + ":" + DateTime.Now.Minute,
                    Motivo = _Motivo
                };

                // Crear el registro en la bitácora
                await _RepositorioBitacora.CrearAsync(bit);

                // Redirigir al índice después de guardar los cambios
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Si ocurre un error, agregar el mensaje al ModelState
                ModelState.AddModelError("", $"Error al modificar el medidor: {ex.Message}");
                return View(cambio); // Devolver a la vista para revisar el error
            }
        }







        [HttpGet]
        public async Task<IActionResult> CambioTarifa(int Id)
        {
            try
            {
               
                var usuario = await _repositorioUsuario.ObtenerDetalleAsync(Id);

                
                var cuotas = await _repositorioTarifa.ObtenerListadoAsync();

                var otarifa = await _repositorioTarifa.ObtenerDetalleAsync(usuario.IDTarifa);
                var descripcion = otarifa.Descripcion;

                ViewBag.Tarifas = cuotas;
                ViewBag.Descripcion = descripcion;

                CambiodeTarifa model = new CambiodeTarifa
                {
                    Id = Id,
                    Tarifaactual = usuario.IDTarifa,
                    
                    Motivodecambio = string.Empty 
                };

               
                return View(model);
            }
            catch (Exception ex)
            {
              
                ModelState.AddModelError("", $"Error al cargar los detalles del usuario: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CambioTarifa(CambiodeTarifa cambio)
        {
            ViewBag.Id = cambio.Id;
            ViewBag.TarifaActual =cambio.Tarifaactual;
            
        

        
            

            try
            {
                
                var usuario = await _repositorioUsuario.ObtenerDetalleAsync(cambio.Id);

                if (usuario == null)
                {
                  
                    ModelState.AddModelError("", "El usuario no fue encontrado.");
                    return RedirectToAction("Index");
                }

               
                usuario.IDTarifa = cambio.TarifaNueva;

               await _repositorioUsuario.Cambiotarifa(usuario.IDUsuario, cambio.TarifaNueva);
              
                bitacora bit = new bitacora
                {
                    Concepto = $" Antes: {cambio.Tarifaactual} Ahora: {cambio.TarifaNueva}",
                    Fecha = DateTime.Now,
                    Evento = "Cambio de Tarifa",
                    Hora = DateTime.Now.ToString("HH:mm"),
                    Motivo = cambio.Motivodecambio
                };

                
                await _RepositorioBitacora.CrearAsync(bit);

               
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
            
                ModelState.AddModelError("", $"Error al modificar la tarifa del usuario: {ex.Message}");
                return View(cambio);
            }
        }





        // GET: ListadoContrato/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            // Obtener los datos del contrato (usuario)
            var contrato = await _repositorioUsuario.ObtenerDetalleAsync(id);

            if (contrato == null)
            {
                return NotFound();
            }

            // Obtener los datos adicionales para las listas desplegables
            ViewBag.IDCalle = await _repositoriocalle.ObtenerListado();
            ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            ViewBag.IDTarifa = await _repositorioTarifa.ObtenerListadoAsync();
            ViewBag.IDGiro = await _repositorioGiro.ObtenerListado();
            ViewBag.IDMatcalle = await _repositorioMCalle.ObtenerListado();
            ViewBag.IDMatbanqueta = await _RepositorioMBanqueta.ObtenerListado();
            ViewBag.IDMattoma = await _repositorioMToma.ObtenerListado();
            ViewBag.ID_Diametro = await _repositorioDiametro.ObtenerListado();
            ViewBag.tipodeusuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.id_EstadoPredio = await _repositorioestadopredio.ObtenerListado();
            ViewBag.estadopredio = await _repositorioestadopredio.ObtenerListado();
            ViewBag.tipodecontrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.formaservicio = await _repositorioformaservicio.ObtenerListadoAsync();
            ViewBag.descuentos = await _repositorioDescuentos.ObtenerListado();

            return View(contrato);
        }

        // POST: ListadoContrato/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Usuario contrato)
        {
            // Obtener las listas desplegables
            ViewBag.IDCalle = await _repositoriocalle.ObtenerListado();
            ViewBag.IDColonia = await _repositorioColonias.ObtenerListado();
            ViewBag.IDComunidad = await _repositoriocomunidades.ObtenerListado();
            ViewBag.IDMunicipio = await _repositorioMunicipio.ObtenerListado();
            ViewBag.IDEstado = await _repositorioEstados.ObtenerListado();
            ViewBag.IDPais = await _repositorioPaises.ObtenerListado();
            ViewBag.IDTarifa = await _repositorioTarifa.ObtenerListadoAsync();
            ViewBag.IDGiro = await _repositorioGiro.ObtenerListado();
            ViewBag.IDMatcalle = await _repositorioMCalle.ObtenerListado();
            ViewBag.IDMatbanqueta = await _RepositorioMBanqueta.ObtenerListado();
            ViewBag.IDMattoma = await _repositorioMToma.ObtenerListado();
            ViewBag.ID_Diametro = await _repositorioDiametro.ObtenerListado();
            ViewBag.tipodeusuario = await _repositoriotipousuario.ObtenerListado();
            ViewBag.estadopredio = await _repositorioestadopredio.ObtenerListado();
            ViewBag.tipodecontrato = await _repositoriotipocontrato.ObtenerListado();
            ViewBag.formaservicio = await _repositorioformaservicio.ObtenerListadoAsync();
            ViewBag.descuentos = await _repositorioDescuentos.ObtenerListado();
            // Establecer el estado del contrato
            // contrato.IDEstadotoma = 1;

            // Modificar los datos del contrato
            await _repositorioUsuario.ActualizarUsuario(contrato);

            // Redirigir al índice después de la modificación
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> AsignarUbicacion(int id)
        {
            var contrato = await _repositorioUsuario.ObtenerDetalleVAsync(id);

            if (contrato == null)
            {
                return NotFound();
            }

            ViewBag.IDRegion = await _repositorioregion.ObtenerListado();
            ViewBag.IDRuta = await _repositoriorutas.ObtenerListado();



            return View(contrato);
        }

        // POST: contrato/Edit/5
        [HttpPost]
        public async Task<IActionResult> AsignarUbicacion(Usuario objUsuario)
        {


            await _repositorioUsuario.AsignarUbicacionAsync(objUsuario);
            return RedirectToAction("Index");
        }


        // GET: ListadoContrato/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var usuarioDetalle = await _repositorioUsuario.ObtenerDetalleAsync(id);

            var calle = await _repositoriocalle.ObtenerDetalleAsync(usuarioDetalle.IDCalle);
            var colonia = await _repositorioColonias.ObtenerDetalleAsync(usuarioDetalle.IDColonia);
            var comunidad = await _repositoriocomunidades.ObtenerDetalleAsync(usuarioDetalle.IDComunidad);
            var municipio = await _repositorioMunicipio.ObtenerDetalleAsync(usuarioDetalle.IDMunicipio);
            var estado = await _repositorioEstados.ObtenerDetalleAsync(usuarioDetalle.IDEstado);
            var pais = await _repositorioPaises.ObtenerDetalleAsync(usuarioDetalle.IDPais);
            var tarifa = await _repositorioTarifa.ObtenerDetalleAsync(usuarioDetalle.IDTarifa);
            var giro = await _repositorioGiro.ObtenerDetalleAsync(usuarioDetalle.IDGiro);
            var mcalle = await _repositorioMCalle.ObtenerDetalleAsync(usuarioDetalle.IDMatcalle);
            var banqueta = await _RepositorioMBanqueta.ObtenerDetalleAsync(usuarioDetalle.IDMatbanqueta);
            var toma = await _repositorioMToma.ObtenerDetalleAsync(usuarioDetalle.IDMattoma);
            var region = await _repositorioregion.ObtenerDetalleAsync(usuarioDetalle.IDGiro);
            var ruta = await _repositoriorutas.ObtenerDetalleAsync(usuarioDetalle.IDRuta);
            var diametro = await _repositoriodiametro.ObtenerDetalleAsync(usuarioDetalle.ID_Diametro);

            ViewBag.Calle = calle.Nombre;
            ViewBag.Colonia = colonia.NomAsentamiento;
            ViewBag.Comunidad = comunidad.comunidad;
            ViewBag.Municipio = municipio.Descripcion;
            ViewBag.Estado = estado.Estado;
            ViewBag.Pais = pais.Pais;
            ViewBag.Tarifa = tarifa.Descripcion;
          //  ViewBag.Giro = giro.codgir;
            ViewBag.MCalle = mcalle.material;
            ViewBag.MBanqueta = banqueta.material;
            ViewBag.MToma = toma.material;
            ViewBag.ID_Diametro = diametro.Descripcion;

            if (region == null)
            {
                ViewBag.Region = "";
            }
            else
            {
                ViewBag.Region = region.Region;
            }
            if (ruta == null)
            {
                ViewBag.Ruta = "";
            }
            else
            {
                ViewBag.Ruta = ruta.Ruta;
            }


            ViewBag.calle = calle.Nombre;
            ViewData["calle2"] = calle.Nombre;

            if (usuarioDetalle == null)
            {
                return NotFound();
            }


            return View(usuarioDetalle);
        }


        // GET: ListadoContrato/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            var contrato = await _repositorioUsuario.ObtenerDetalleAsync(id);
            if (contrato == null)
            {
                return NotFound();
            }

            return View(contrato);
        }



        // POST: ListadoContrato/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminacion(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            try
            {
                await _repositorioUsuario.EliminarUsuario(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error al eliminar el contrato: {ex.Message}";
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> PedirFechas()
        {
            // Crear una instancia de Intervalodefecha con valores predefinidos
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),               // Fecha actual para Fechainicio
                Fechafinal = DateTime.Now   // Fecha actual + 7 días para Fechafinal
            };

            // Pasar el modelo a la vista
            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> PedirFechas(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<VUsuario> usuario = (List<VUsuario>)await _repositorioUsuario.ObtenerListadovfechas(intervalo.Fechainicio, intervalo.Fechafinal);

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString();
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(usuario, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoUsuario.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }


        private async Task<byte[]> GenerarListadoAsync(List<VUsuario> usuario, string FILTRO)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(ms);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, iText.Kernel.Geom.PageSize.LETTER);

                // Ajustar márgenes
                document.SetMargins(50, 50, 70, 50);

                // Definir el tamaño de la fuente
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                float fontSize12 = 12;
                float fontSize10 = 10;
                float fontSize8 = 8;
                float fontSize7 = 7;
                float fontSize5 = 5;

                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);

                if (datosEmpresa.LogoEmpresa == null || datosEmpresa.LogoEmpresa.Length == 0)
                {
                    return null; // Si no hay logo, no generamos el PDF
                }

                // Agregar el logo
                ImageData imageData = ImageDataFactory.Create(datosEmpresa.LogoEmpresa);
                Image imagen = new Image(imageData);
                imagen.ScaleToFit(100, 70);
                imagen.SetFixedPosition(1, 20, 670);
                document.Add(imagen);

                ClsColoresReporte color = new ClsColoresReporte(datosEmpresa.ColorReporte);
                DeviceRgb ColordeReporte = new DeviceRgb(color.Red, color.Green, color.Blue);



                // Crear una tabla con una columna
                Table tableEncabezado = new Table(UnitValue.CreatePercentArray(new float[] { 1 })).UseAllAvailableWidth();

                // Agregar los encabezados de esta tabla en particular
                Cell cell = new Cell().Add(new Paragraph(datosEmpresa.NombreEmpresa).SetFont(font).SetFontSize(fontSize12).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell);

                Cell cell2 = new Cell().Add(new Paragraph($"{datosEmpresa.DomicilioEmpresa}, {datosEmpresa.ColoniaEmpresa}, {datosEmpresa.CodPostalEmpresa}, {datosEmpresa.PoblacionEmpresa}").SetFont(font).SetFontSize(fontSize10).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell2);

                Cell cell3 = new Cell().Add(new Paragraph(datosEmpresa.RFCEmpresa).SetFont(font).SetFontSize(fontSize8).SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER);
                tableEncabezado.AddHeaderCell(cell3);

                // Se crea un contenedor al que se agrega la tabla y después se agrega el contenedor al documento
                //  Div divEnc = new Div().Add(tableEncabezado);
                // divEnc.SetFixedPosition(160, 680, 450); // X, Y, Width (ajustar según sea necesario)

                document.Add(tableEncabezado);
                // Definir tamaños de fuente



                // Crear la tabla del título
                Table tableTitulo = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 })).UseAllAvailableWidth();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("Listado de Factibilidades").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                String fechaActual = DateTime.Now.ToLongDateString();
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph(FILTRO).SetFont(font).SetFontSize(fontSize5).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph("").SetFont(font).SetFontSize(fontSize10).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBorder(Border.NO_BORDER));
                tableTitulo.AddHeaderCell(new Cell().Add(new Paragraph($"Fecha de impresión: {fechaActual}").SetFont(font).SetFontSize(fontSize7).SetTextAlignment(TextAlignment.LEFT)).SetBorder(Border.NO_BORDER));


                // Agregar el título al documento
                //  Div divTit = new Div().Add(tableTitulo).SetFixedPosition(20, 640, 600);
                document.Add(tableTitulo);

                // Crear la tabla para el listado de solicitudes
                Table table = new Table(UnitValue.CreatePointArray(new float[] { 40, 120, 100, 90, 50, 40 }))
                    .SetMarginLeft(10)
                    .SetMarginRight(10)
                    .SetMarginTop(10)
                    .UseAllAvailableWidth();

                // Encabezados
                Cell headerCell = new Cell().SetBackgroundColor(ColordeReporte).SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(font).SetFontSize(fontSize7).SetBold().SetFontColor(ColorConstants.WHITE).SetBorder(Border.NO_BORDER);

                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NO")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NOMBRE")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("NOMBRE ASENTAMIENTO")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("COMUNIDAD")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("FECHA")));
                table.AddHeaderCell(headerCell.Clone(false).Add(new Paragraph("Status")));

                int totalRegistros = usuario.Count;
                var conteoPorEstado = usuario.GroupBy(s => s.Status)
                                                 .Select(g => new { Status = g.Key, Conteo = g.Count() })
                                                 .ToList();
                // Llenar las filas con los datos
                foreach (var Usuario in usuario)
                {


                    table.AddCell(new Cell().Add(new Paragraph(Usuario.IDUsuario.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(Usuario.Nombre.ToString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(Usuario.NombreAsentamiento).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(Usuario.Comunidad).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(Usuario.Fecha.ToShortDateString()).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));
                    table.AddCell(new Cell().Add(new Paragraph(Usuario.Status).SetFont(font).SetFontSize(fontSize7)).SetBorder(Border.NO_BORDER));

                    table.StartNewRow();
                }
                document.Add(table);

                Table resumenTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
                resumenTable.AddHeaderCell(new Cell(1, 2).Add(new Paragraph("Resumen").SetFont(font).SetFontSize(fontSize7).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBackgroundColor(ColordeReporte).SetFontColor(ColorConstants.WHITE));
                resumenTable.AddCell(new Cell().Add(new Paragraph("Total de Registros:").SetFont(font).SetFontSize(fontSize7)));
                resumenTable.AddCell(new Cell().Add(new Paragraph(totalRegistros.ToString()).SetFont(font).SetFontSize(fontSize7)));

                // Agregar la tabla de resumen al documento
                document.Add(resumenTable);

                // **Tabla de resumen (Conteo por Estado)**
                Table estadoTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 })).UseAllAvailableWidth();
                estadoTable.AddHeaderCell(new Cell(1, 2).Add(new Paragraph("Conteo por Estado").SetFont(font).SetFontSize(fontSize7).SetBold().SetTextAlignment(TextAlignment.CENTER)).SetBackgroundColor(ColordeReporte).SetFontColor(ColorConstants.WHITE));

                // Añadir las filas del conteo por estado
                foreach (var item in conteoPorEstado)
                {
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Status).SetFont(font).SetFontSize(fontSize7)));
                    estadoTable.AddCell(new Cell().Add(new Paragraph(item.Conteo.ToString()).SetFont(font).SetFontSize(fontSize7)));
                }

                // Agregar la tabla de conteo por estado al documento
                document.Add(estadoTable);

                // Agregar la tabla al documento

                document.Close();

                // Retornar el PDF como un arreglo de bytes
                return ms.ToArray();
            }
        }


        [HttpGet]
        public async Task<IActionResult> Rutasxregion(int idregion)
        {
            var region = await _repositorioregion.ObtenerDetalleAsync(idregion);
            var datos = await _repositorioregion.ObtenerRutasxRegion(region.Region);
            return Json(datos);
        }



        public async Task<IActionResult> ImprimirCatalogoExcel()
        {
            try
            {
                var datosEmpresa = await _datosEmpresaService.ObtenerDatosSingletonAsync(1);
                var contrato = await _repositorioUsuario.ObtenerListadov();
                var stream = await _repositorioUsuario.GenerarCatalogoExcelAsync(contrato, datosEmpresa.NombreEmpresa);

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "catalogo_ListadoContrato.xlsx");
            }
            catch (Exception ex)
            {
                // Manejo de errores
                ViewBag.ErrorMessage = $"Error al descargar el catalogo de Listado de contrato en Excel: {ex.Message}";
                return View("Error");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Suspender(int id)
        {
            await _repositorioUsuario.Suspender(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Activar(int id)
        {
            await _repositorioUsuario.Activar(id);
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Baja(int id)
        {
            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(id);

                if (usuario == null)
                {
                    // Usuario no encontrado, puedes agregar un mensaje o redirigir a otra acción
                    ModelState.AddModelError("", "El usuario no fue encontrado.");
                    return RedirectToAction("Index"); // O muestra un mensaje de error
                }

                ViewBag.Estadotoma = usuario.EstadoToma;
                ViewBag.color = usuario.Colorestado;

                Baja pedir = new Baja
                {
                    Id = id,
                    motivo= string.Empty
                };

                return View(pedir);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los detalles del usuario: {ex.Message}");
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public async Task<IActionResult> Baja(Baja cambio)
        {
            ViewBag.Id = cambio.Id;
           
            ViewBag.motivo = cambio.motivo;

            


            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(cambio.Id);

                // Modificar el nombre
                await _repositorioUsuario.Baja(cambio.Id);



                // Registrar en bitácora
                bitacora bit = new bitacora
                {
                    Concepto = $"Modifica el estado. Antes: {usuario.EstadoToma} Ahora: Baja Definitiva",
                    Fecha = DateTime.Now,
                    Evento = "Cambio de status",
                    cuenta = usuario.Cuenta,
                    Hora = DateTime.Now.Hour + ":" + DateTime.Now.Minute,
                    Motivo = cambio.motivo,

                };

                await _RepositorioBitacora.CrearAsync(bit);


                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al modificar el nombre del usuario: {ex.Message}");
                return View(cambio); // Devuelve a la vista para revisar el error
            }
        }

        [HttpGet]
        public async Task<IActionResult> Quitar(int id)
        {
            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(id);

                if (usuario == null)
                {
                    // Usuario no encontrado, puedes agregar un mensaje o redirigir a otra acción
                    ModelState.AddModelError("", "El usuario no fue encontrado.");
                    return RedirectToAction("Index"); // O muestra un mensaje de error
                }

                ViewBag.Estadotoma = usuario.EstadoToma;
                ViewBag.color = usuario.Colorestado;

                quitar pedir = new quitar
                {
                    id = id,
                    Motivo = string.Empty
                };

                return View(pedir);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los detalles del usuario: {ex.Message}");
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public async Task<IActionResult> Quitar(quitar cambio)
        {
            ViewBag.id = cambio.id;

            ViewBag.Motivo = cambio.Motivo;


            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(cambio.id);

                // Modificar el nombre
                await _repositorioUsuario.Quitar(cambio.id);



                // Registrar en bitácora
                bitacora bit = new bitacora
                {
                    Concepto = $"Modifica el estado. Antes: {usuario.EstadoToma} Ahora: Suspendido",
                    Fecha = DateTime.Now,
                    Evento = "Cambio de status",
                    cuenta = usuario.Cuenta,
                    Hora = DateTime.Now.Hour + ":" + DateTime.Now.Minute,
                    Motivo = cambio.Motivo,

                };

                await _RepositorioBitacora.CrearAsync(bit);


                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al modificar el nombre del usuario: {ex.Message}");
                return View(cambio); // Devuelve a la vista para revisar el error
            }
        }



        [HttpGet]
        public async Task<IActionResult> Acti(int id)
         {
            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(id);

                if (usuario == null)
                {
                    ModelState.AddModelError("", "El usuario no fue encontrado.");
                    return RedirectToAction("Index");
                }

                Activar activarModel = new Activar
                {
                    id = id,
                    Cuenta = usuario.Cuenta,
                    MOTIVO = string.Empty
                };

                ViewBag.Estadoactual = usuario.EstadoToma;
                ViewBag.Color = usuario.Colorestado?.ToString() ?? "Desconocido"; // Manejo de null

                return View(activarModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los detalles del usuario: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Acti(Activar model)
        {
            try
            {
                if (model.ConfirmarActivacion == "true")
                {
                    var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(model.id);

                    // Verificar si el usuario es null antes de continuar
                    if (usuario == null)
                    {
                        ModelState.AddModelError("", "El usuario no fue encontrado.");
                        return View(model);
                    }

                    bool resultado = await _repositorioUsuario.Acti(model.id, model.Cuenta, model.MOTIVO);

                    if (resultado)
                    {
                        // Registrar en bitácora
                        bitacora bit = new bitacora
                        {
                            Concepto = $"Modifica el Estado. Antes: {(usuario.EstadoToma != null ? usuario.EstadoToma.ToString() : "Desconocido")} Ahora: Funcionando",
                            Fecha = DateTime.Now,
                            Evento = "Activar",
                            //cuenta = usuario.Cuenta ?? "Desconocido",
                            Hora = $"{DateTime.Now.Hour}:{DateTime.Now.Minute}",
                            Motivo = model.MOTIVO
                        };

                        await _RepositorioBitacora.CrearAsync(bit);
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "No se pudo activar la cuenta.");
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "La activación de la cuenta fue cancelada.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al activar la cuenta: {ex.Message}");
                return View(model);
            }
        }



        [HttpGet]
        public async Task<IActionResult> Descuento(int id)
        {
            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleAsync(id);
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                var descuentos = await _repositorioDescuentos.ObtenerListado();
                var odescuento = await _repositorioDescuentos.ObtenerDetalleAsync(usuario.IDDescuento);
                var descripcion = odescuento?.xDescrip ?? "Descuento no encontrado";

                ViewBag.Descuentos = descuentos;
                ViewBag.Descripcion = descripcion;

                var model = new descuento
                {
                    Id = id,
                    Motivo = string.Empty,
                    Iddescuento = usuario.IDDescuento,


                };

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los detalles del usuario: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Descuento(descuento descuento)
        {
            ViewBag.Id = descuento.Id;
            ViewBag.IDdescuento = descuento.Iddescuento;

            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleAsync(descuento.Id);
                if (usuario == null)
                {
                    ModelState.AddModelError("", "Usuario no encontrado");
                    return View(descuento);
                }

                var tenia = await _repositorioDescuentos.ObtenerDetalleAsync(usuario.IDUsuario);
                var tiene = await _repositorioDescuentos.ObtenerDetalleAsync(descuento.Iddescuento);

                usuario.IDDescuento = descuento.Iddescuento;

                await _repositorioUsuario.Descuento(usuario.IDUsuario, descuento.Iddescuento);

                var concepto = $" Tenia: {tenia?.xDescrip ?? "N/A"}, Tiene: {tiene?.xDescrip ?? "N/A"}";

                var bitacora = new bitacora
                {
                    Concepto = concepto,
                    Fecha = DateTime.Now,
                    Evento = "Aplicación de Descuento",
                    Hora = DateTime.Now.ToString("HH:mm"),
                    Motivo = descuento.Descripcion ?? "Sin motivo"
                };

                await _RepositorioBitacora.CrearAsync(bitacora);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al aplicar el descuento al usuario: {ex.Message}");
                return View(descuento);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BajaTemporal(int ID)
        {
            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(ID);

                if (usuario == null)
                {
                    // Usuario no encontrado, puedes agregar un mensaje o redirigir a otra acción
                    ModelState.AddModelError("", "El usuario no fue encontrado.");
                    return RedirectToAction("Index"); // O muestra un mensaje de error
                }

                ViewBag.Estado = usuario.EstadoToma;
                ViewBag.color = usuario.Colorestado;

                Temporal pedir = new Temporal
                {
                    ID = ID,
                    motivo = string.Empty
                };

                return View(pedir);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los detalles del usuario: {ex.Message}");
                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public async Task<IActionResult> BajaTemporal(Temporal cambio)
        {
            ViewBag.ID = cambio.ID;

            ViewBag.motivo = cambio.motivo;




            try
            {
                var usuario = await _repositorioUsuario.ObtenerDetalleVAsync(cambio.ID);

                // Modificar el nombre
                await _repositorioUsuario.BajaTemporal(cambio.ID);



                // Registrar en bitácora
                bitacora bit = new bitacora
                {
                    Concepto = $"Modifica el estado. Antes: {usuario.EstadoToma} Ahora: Baja Temporal",
                    Fecha = DateTime.Now,
                    Evento = "Cambio de status",
                    cuenta = usuario.Cuenta,
                    Hora = DateTime.Now.Hour + ":" + DateTime.Now.Minute,
                    Motivo = cambio.motivo,

                };

                await _RepositorioBitacora.CrearAsync(bit);


                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al modificar el nombre del usuario: {ex.Message}");
                return View(cambio); // Devuelve a la vista para revisar el error
            }
        }


        [HttpGet]
        public async Task<IActionResult> PedirFechasRechazadas()
        {
            // Crear una instancia de Intervalodefecha con valores predefinidos
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),               // Fecha actual para Fechainicio
                Fechafinal = DateTime.Now   // Fecha actual + 7 días para Fechafinal
            };

            // Pasar el modelo a la vista
            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> PedirFechasRechazadas(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<VUsuario> usuario = (List<VUsuario>)await _repositorioUsuario.ObtenerListadoBaja(intervalo.Fechainicio, intervalo.Fechafinal);

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString() + " ESTADO:BAJA";
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(usuario, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoUsuario.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerUsuarioPorFecha()
        {
            // Crear una instancia de Intervalodefecha con valores predefinidos
            Intervalodefecha intervalo = new Intervalodefecha
            {
                Fechainicio = DateTime.Now.AddDays(-7),               // Fecha actual para Fechainicio
                Fechafinal = DateTime.Now   // Fecha actual + 7 días para Fechafinal
            };

            // Pasar el modelo a la vista
            return View(intervalo);
        }

        [HttpPost]
        public async Task<IActionResult> ObtenerUsuarioPorFecha(Intervalodefecha intervalo)
        {
            if (ModelState.IsValid)
            {
                // Obtener las solicitudes basadas en el intervalo de fechas
                List<VUsuario> usuario = (List<VUsuario>)await _repositorioUsuario.ObtenerListadovfechas(intervalo.Fechainicio, intervalo.Fechafinal);

                string TITULODELFILTRO = "FECHA DE INICIO: " + intervalo.Fechainicio.ToShortDateString() + "  FECHA FINAL: " + intervalo.Fechafinal.ToShortDateString() + " ESTADO:ALTA";
                // Generar el archivo PDF y retornarlo para su descarga
                byte[] pdfBytes = await GenerarListadoAsync(usuario, TITULODELFILTRO);

                // Retornar el PDF para su descarga en el navegador
                return File(pdfBytes, "application/pdf", "ListadoUsuario.pdf");
            }

            // Si el modelo no es válido, volver a mostrar la vista
            return View(intervalo);
        }



    }

}



