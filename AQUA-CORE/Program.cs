using AQUA_CORE;
using AQUA_CORE.Models;
using AQUA_CORE.Models.Administracion;
using AQUA_CORE.Controllers;
using AQUA_CORE.Servicios;
using AQUA_CORE.Servicios.Administracion;
using AQUA_CORE.Servicios.Compras;
using AQUA_CORE.Servicios.Inventario;

using AQUA_CORE.Servicios.Servicios_PDF_Itext7;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AQUA_CORE.Administracion;
using AQUA_CORE.Servicios.Cfdi;
using AQUA_CORE.servicios.ordenes;
using AQUA_CORE.Servicios.solicitudes;
using AQUA_CORE.Servicios.Ventas;
using AQUA_CORE.Servicios.Comercial;
using AQUA_CORE.Servicio.Lecturas;
using AQUA_CORE.Servicios.RH;
using AQUA_CORE.Repositories;
using AQUA_CORE.Servicios.Facturacion;

using AQUA_CORE.Servicios.GC;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<ArchivoUtilidad>();

builder.Services.AddTransient<IPdfServicioCatalogo, PdfServicioCatalogos>();
builder.Services.AddTransient<IPdfServicioCompras, PdfServicioCompras>();
builder.Services.AddTransient<IPdfServicioInventario, PdfServicioInventario>();
builder.Services.AddTransient<IPdfServicioStudio, PdfServicioStudio>();
builder.Services.AddTransient<IPdfServicioOrdenesTrabajo, PdfServicioOrdenesTrabajo>();

// Se copia una línea igual a está pero reemplazando el parametro de la interfaz y el nombre de la clase que contiene los métodos
builder.Services.AddTransient<IRepositorioRegion, RepositorioRegion>();
builder.Services.AddTransient<IRepositorioAlgoritmos, RepositorioAlgoritmo>();
builder.Services.AddTransient<IRepositorioSectores, RepositorioSectores>();
builder.Services.AddTransient<IRepositoriofuenteAbastecimiento, RepositoriofuenteAbastecimiento>();
builder.Services.AddTransient<IRepositorioSituacion, RepositorioSituacion>();



builder.Services.AddSingleton<IRespositorioDatosEmpresa, RepositorioDatosEmpresa>();
builder.Services.AddSingleton<IRepositoriocCertificados, RepositorioCertificado>();
builder.Services.AddSingleton<IRepositorioaspnetuser, Repositorioaspnetuser>();


builder.Services.AddTransient<IRepositorioComunidades, RepositorioComunidad>();
builder.Services.AddTransient<IRepositorioRubros, RepositorioRubro>();
builder.Services.AddTransient<IRepositorioTipoConcepto, RepositorioTipoConcepto>();
builder.Services.AddTransient<IRepositorioConceptos, RepositorioConcepto>();
builder.Services.AddTransient<IRepositorioUbicacionMedidor, RepositorioUbicacionMedidor>();
builder.Services.AddTransient<IRepositorioRoles, RepositorioRoles>();
builder.Services.AddTransient<IRepositorioDepartamentos, RepositorioDepartamentos>();
builder.Services.AddTransient<IRepositorioMunicipio, RepositorioMunicipio>();
builder.Services.AddTransient<IRepositorioEstados, RepositorioEstados>();
builder.Services.AddTransient<IRepositorioClaveproducto, RepositorioClaveproducto>();
builder.Services.AddTransient<IRepositorioClaveunidad, RepositorioClaveunidad>();
builder.Services.AddTransient<IRepositorioColonias, RepositorioColonias>();
builder.Services.AddTransient<IRepositorioCalle, RepositorioCalle>();
builder.Services.AddTransient<IRepositorioMarcaMedidor, RepositorioMarcaMedidor>();
builder.Services.AddTransient<IRepositorioDiametro, RepositorioDiametro>();
builder.Services.AddTransient<IRepositorioLecturistas, RepositorioLecturista>();
builder.Services.AddTransient<IRepositorioBrigada, RepositorioBrigada>();
builder.Services.AddTransient<IRepositorioSituacion, RepositorioSituacion>();
builder.Services.AddTransient<IRepositorioTipoContrato, RepositorioTipoContrato>();
builder.Services.AddTransient<IRepositorioEstadopredio, RepositorioEstadopredio>();
builder.Services.AddTransient<IRepositorioGiro, RepositorioGiro>();
builder.Services.AddTransient<IRepositorioTipoIvas, RepositorioTipoIvas>();
builder.Services.AddTransient<IRepositorioUsoCFDI, RepositorioUsoCFDI>();
builder.Services.AddTransient<IRepositorioFormaPago, RepositorioFormaPago>();
builder.Services.AddTransient<IRepositorioMetodoPago, RepositorioMetodoPago>();
builder.Services.AddTransient<IRepositorioTipoRegimen, RepositorioTipoRegimen>();
builder.Services.AddTransient<IRepositorioCondicionesPago, RepositorioCondicionesPago>();
builder.Services.AddTransient<IRepositorioRegimenFiscal, RepositorioRegimenFiscal>();
builder.Services.AddTransient<IRepositorioRutas, RepositorioRutas>();
builder.Services.AddTransient<IRepositorioEstadoToma, RepositorioEstadoToma>();
builder.Services.AddTransient<IRepositorioOficina, RepositorioOficina>();
builder.Services.AddTransient<IRepositorioTipoUsuario, RepositorioTipoUsuario>();
builder.Services.AddTransient<IRepositorioFuente, RepositorioFuente>();
builder.Services.AddTransient<IRepositorioTarifa, RepositorioTarifa>();
builder.Services.AddTransient<IRepositorioPartidasPresupuestales, RepositorioPartidasPresupuestales>();
builder.Services.AddTransient<IRepositorioFolioCompras, RepositorioFolioCompras>();
builder.Services.AddTransient<IRepositorioCompras, RepositorioCompras>();
builder.Services.AddTransient<IRepositorioCarritoC, RepositorioCarritoC>();
builder.Services.AddTransient<IRepositorioEncrequisicion, RepositorioEncrequisicion>();
builder.Services.AddTransient<IRepositorioDetrequisicion, RepositorioDetrequisicion>();
builder.Services.AddTransient<IRepositorioencordencompra, Repositorioencordencompra>();
builder.Services.AddTransient<IRepositoriodetordencompra, Repositoriodetordencompra>();
builder.Services.AddTransient<IRepositorioProveedores, RepositorioProveedores>();
builder.Services.AddTransient<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddTransient<IRepositorioPaises, RepositorioPaises>();
builder.Services.AddTransient<IRepositorioMoneda, RepositorioMoneda>();
builder.Services.AddTransient<IRepositorioToma, RepositorioMToma>();
builder.Services.AddTransient<IRepositorioBanqueta, RepositorioMBanqueta>();
builder.Services.AddTransient<IRepositorioMCalle, RepositorioMCalle>();
builder.Services.AddTransient<IRepositorioAlmacenes, RepositorioAlmacenes>();
builder.Services.AddTransient<IRepositorioAlmacenistas, RepositorioAlmacenistas>();
builder.Services.AddTransient<IRepositorioCliente, RepositorioCliente>();
builder.Services.AddTransient<IRepositorioResumenT, RepositorioResumenTotales>();
builder.Services.AddTransient<IRepositorioInventario, RepositorioInventario>();
builder.Services.AddTransient<IRepositorioMovimientosKardex, RepositorioMovimientosKardex>();
builder.Services.AddTransient<IRepositorioCarritoRequi, RepositorioCarritoRequi>();

builder.Services.AddTransient<IRepositorioElementosOC, RepositorioElementosOC>();

builder.Services.AddTransient<IRepositorioEncrecepcion, RepositorioEncrecepcion>();
builder.Services.AddTransient<IRepositorioDetrecepcion, RepositorioDetrecepcion>();
//builder.Services.AddTransient<IRepositorioEncdevo, RepositorioEncdevolucion>();
builder.Services.AddTransient<IRepositorioSolicitudUsuario, RepositorioSolicitudUsuario>();
builder.Services.AddTransient<IRepositorioMotivoCancelaciones, RepositorioMotivoCancelaciones>();
builder.Services.AddTransient<IRepositorioCarritoRecepcion, RepositorioCarritoRecepcion>();
builder.Services.AddTransient<IRepositorioc_descuentos, Repositorioc_descuentos>();
builder.Services.AddTransient<IRepositorioFormaServicio, RepositorioServicio>();
builder.Services.AddTransient<IDeclaracionesRepositorio, RepositorioDeclaraciones>();
builder.Services.AddTransient<IRepositorioc_direccion, Repositorioc_direccion>();
builder.Services.AddTransient<IRepositorioOrdenes, RepositorioOrdenes>();
builder.Services.AddTransient<IRepositorioConceptos_ordenesservicio, RepositorioConceptos_ordenesservicio>();
builder.Services.AddTransient<IRepositoriofuenteAbastecimiento,RepositoriofuenteAbastecimiento>();
builder.Services.AddTransient<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddTransient<IRepositorioUsuarioAudiencia, RepositorioUsuarioAudiencia>();
builder.Services.AddTransient<IRepositorioUsuarioContrato, RepositorioUsuarioContrato>();
builder.Services.AddTransient<IRepositorioUsuarioMedidor, RepositorioUsuarioMedidor>();

builder.Services.AddTransient<IRepositorioUsuarioPredio, RepositorioUsuarioPredio>();
builder.Services.AddTransient<IRepositorioEncdevolucion, RepositorioEncdevolucion>();
builder.Services.AddTransient<IRepositorioCarritoDevo, RepositorioCarritoDevo>();
builder.Services.AddTransient<IRepositorioDetdevo, RepositorioDetdevo>();
builder.Services.AddTransient<IFactibilidadRepositorio, RepositorioFactibilidad>();
builder.Services.AddTransient<IRepositorioFacturaProv, RepositorioFacturaProv>();
builder.Services.AddTransient<IRepositorioBitacora, RepositorioBitacora>();
builder.Services.AddTransient<IRepositorioMotivosRechazo, RepositorioMotivoRechazo>();
builder.Services.AddTransient<IRepositorioC_cajas,RepositorioC_cajas>();
builder.Services.AddTransient<IRepositorioc_estadosordenes, Repositorioc_estadosordenes>();

builder.Services.AddTransient<IRepositorioCarritoV, RepositorioCarritoV>();
builder.Services.AddTransient<IRepositorioDetpedido, RepositorioDetpedido>();
builder.Services.AddTransient<IRepositorioEncPedido, RepositorioEncpedido>();
builder.Services.AddTransient<IRepositorioUsuarioPredio, RepositorioUsuarioPredio>();
builder.Services.AddTransient<IRepositorioOrdenCompraRequisicion, RepositorioOrdenCompraRequisicion>();
builder.Services.AddTransient<IRepositorioOtrosCobros, RepositorioOtrosCobros>();
builder.Services.AddTransient<IRepositorioComposicion, RepositorioComposicion>();
builder.Services.AddTransient<IRepositorioLecturas, RepositorioLecturas>();
builder.Services.AddTransient<IRepositorioCuotasMedidas, RepositorioCuotasMedidas>();
builder.Services.AddTransient<IRepositorioCuotasFijas, RepositorioCuotasFijas>();
builder.Services.AddTransient<IRepositorioAlcantarillado, RepositorioAlcantarillado>();

//RH
builder.Services.AddTransient<IRepositorioEmpleado, RepositorioEmpleado>();
builder.Services.AddTransient<IRepositorioEstudios, RepositorioEstudios>();
builder.Services.AddTransient<IRepositorioVacaciones, RepositorioVacaciones>();
builder.Services.AddTransient<IRepositorioExperiencia, RepositorioExperiencia>();
builder.Services.AddTransient<IRepositorioCursos, RepositorioCursos>();
builder.Services.AddTransient<IRepositorioReferencias, RepositorioReferencia>();
builder.Services.AddTransient<IRepositorioGestionPuestos, RepositorioGestionPuestos>();
builder.Services.AddTransient<IRepositorioEvaluaciones, RepositorioEvaluaciones>();
builder.Services.AddTransient<IRepositorioIncidencias, RepositorioIncidencias>();
builder.Services.AddTransient<IRepositorioDocumentos, RepositorioDocumentos>();
builder.Services.AddTransient<IRepositorioNomina, RepositorioNomina>();
builder.Services.AddTransient<IRepositorioVacacionesemp, RepositorioVacacionesemp>();
builder.Services.AddTransient<IRepositorioDepartamentos, RepositorioDepartamentos>();
builder.Services.AddTransient<IRepositorioc_puesto, Repositorioc_puesto>();
builder.Services.AddTransient<IRepositorioEvaluador, RepositorioEvaluador>();
builder.Services.AddTransient<IRepositorioestadoimss, Repositorioestadoimss>();
builder.Services.AddTransient<IRepositorioSocioeconomico, RepositorioSocioeconomico>();


//COBRANZA
builder.Services.AddTransient<IRepositorioClientesCxc, RepositorioClientesCxc>();

// facturacion
builder.Services.AddScoped<IRepositorioCierreFijo, RepositorioCierreFijo>();
builder.Services.AddScoped<IRepositorioCierres, RepositorioCierres>();



//VEHICULOS

builder.Services.AddTransient<IRepositorioVehiculos, RepositorioVehiculos>();

// CORRESPONDENCIA
builder.Services.AddTransient<IRepositorioGC, RepositorioGC>();
builder.Services.AddTransient<IRepositorioTipoCorrespondencia, RepositorioTipoCorrespondencia>();
builder.Services.AddTransient<IRepositorioTB, RepositorioTB>();
builder.Services.AddTransient<IRepositorioEstadoCorrespondecia, RepositorioEstadoCorrespondecia>();

//builder.Services.AddSingleton <IRepositorioTipoCorrespondencia, RepositorioEstadoCorrespondecia>();



var connectionString = builder.Configuration.GetConnectionString("ConexionMySql");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//builder.Services.AddIdentity<UsuarioCore, IdentityRole>()
//    .AddEntityFrameworkStores<ApplicationDbContext>()
//    .AddDefaultTokenProviders();
//builder.Services.AddDbContext<DbA8c8a1Aquan6Context>(optionsBuilder => optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login"; // Asegúrate de tener una ruta válida
});
// Middleware para autenticación

builder.Services.AddIdentity<UsuarioCore, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = true;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.RequireUniqueEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddSignInManager<SignInManager<UsuarioCore>>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/FalloIdentidad";
});

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
//Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();



using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<UsuarioCore>>();
    SeedData.Initialize(services, userManager).Wait();
}


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");



IWebHostEnvironment env = app.Environment;
//var rotativaPath = Path.Combine(env.WebRootPath, "../Rotativa", 
  //  OperatingSystem.IsWindows() ? "Windows" : "Linux");

//Rotativa.AspNetCore.RotativaConfiguration.Setup(env.WebRootPath, rotativaPath);

app.Run();

