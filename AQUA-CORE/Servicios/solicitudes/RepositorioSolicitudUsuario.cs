using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using System;
using AQUA_CORE.Models.ordenes;
using AQUA_CORE.Models;
using AQUA_CORE.ViewsModels;
using iText.Kernel.Pdf.Canvas.Wmf;
using AQUA_CORE.Models.solicitudes;
using Microsoft.EntityFrameworkCore.SqlServer.Scaffolding.Internal;
using AQUA_CORE.Helpers;


namespace AQUA_CORE.Servicios.solicitudes
{
    public interface IRepositorioSolicitudUsuario
    {
        Task CrearAsync(Solicitud solicitud);
        Task<IEnumerable<Solicitud>> ObtenerListado();
        Task<IEnumerable<vsolicitudusuario>> ObtenerListadov();
        Task<IEnumerable<vsolicitudusuario>> ObtenerListadovxconcepto(string concepto);

        Task<List<vsolicitudusuario>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);

        Task<List<vsolicitudusuario>> ObtenerListadovfechasyestado(DateTime fechainicio, DateTime fechafinal, string estado);

        Task<Solicitud> ObtenerDetalleAsync(int IDSolicitud);

        Task<vsolicitudusuario> ObtenerDetallevAsync(int IDSolicitud);
        Task ModificarAsync(Solicitud solicitud);
        Task EliminarAsync(int IDSolicitud);
        Task<IEnumerable<SelectListItem>> ObtenerComboSolicitudesAsync(int IDSolicitud);
        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Solicitud> solicitudes, string nombreEmpresa);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
        Task<bool> Suspender(int IDProveedor);

        Task<bool> Activar(int IDProveedor);

        Task AsignarUbicacionAsync(Solicitud solicitud);

        Task<List<graficasolicitudes>> ObtenerDatosGrafica();

    }

    public class RepositorioSolicitudUsuario : IRepositorioSolicitudUsuario
    {
        private readonly string connectionString;

        public RepositorioSolicitudUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }


        public async Task<bool> Suspender(int IDSolicitud)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE solicitudusuario SET Status = 'Rechazado' WHERE IDSolicitud = @IDSolicitud";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDSolicitud", IDSolicitud);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }

                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<bool> Activar(int IDSolicitud)
        {
            bool sehizo = false;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE solicitudusuario SET Status = 'Autorizado' WHERE IDSolicitud = @IDSolicitud";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDSolicitud", IDSolicitud);
                        updateCommand.ExecuteNonQuery();
                        sehizo |= true;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            return sehizo;
        }

        public async Task<IEnumerable<Solicitud>> ObtenerListado()
        {
            List<Solicitud> listado = new List<Solicitud>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM solicitudusuario order by IDSolicitud desc limit 100";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Solicitud solicitud = new Solicitud
                                {
                                    IDSolicitud = (int)reader["IDSolicitud"],
                                    solicitadopor = (string)reader["SolicitadoPor"],
                                    parentesco = reader["Parentesco"] as string,
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDEstadoPredio = (int)reader["IDEstadoPredio"],
                                    IDTipoUsuario = (int)reader["IDTipoUsuario"],
                                    IDTipoContrato = (int)reader["IDTipoContrato"],
                                    Referencias = reader["Referencias"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaCompromiso = (DateTime)reader["FechaCompromiso"],
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    NombrePropietario = reader["NombrePropietario"] as string,
                                    id_calle = (int)reader["id_calle"],
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    IDColonia = (int)reader["IDColonia"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    CP = reader["CP"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    Status = reader["Status"] as string,
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = reader["RFC"] as string,
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                 
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    latitud = (int)reader["latitud"],
                                    longitud = (int)reader["longitud"]

                                };

                                listado.Add(solicitud);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de solicitudes: {ex.Message}");
            }

            return listado;
        }

        public async Task<IEnumerable<vsolicitudusuario>> ObtenerListadov()
        {
            List<vsolicitudusuario> listado = new List<vsolicitudusuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vsolicitudusuario  order by IDSolicitud desc limit 100";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vsolicitudusuario solicitud = new vsolicitudusuario
                                {
                                    IDSolicitud = (int)reader["IDSolicitud"],
                                    Nombre = reader["Nombre"] as string,
                                    SolicitadoPor = (string)reader["SolicitadoPor"],
                                    Parentesco = reader["Parentesco"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    EstadoPredio = reader["EstadoPredio"] as string,
                                    TipoUsuario = reader["TipoUsuario"] as string,
                                    TipoContrato = reader["TipoContrato"] as string,
                                    Referencias = reader["Referencias"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaCompromiso = (DateTime)reader["FechaCompromiso"],
                                    RegimenFiscal = reader["RegimenFiscal"] as string,
                                    NombrePropietario = reader["NombrePropietario"] as string,
                                    Calle = reader["Calle"] as string,
                                    id_calle = (int)reader["id_calle"],
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    Estado = reader["Estado"] as string,
                                    Pais = reader["Pais"] as string,
                                    Moneda = reader["Moneda"] as string,
                                    ClaveFormaPago = reader["ClaveFormaPago"] as string,
                                    FormaPago = reader["FormaPago"] as string,
                                    ClaveMetodoPago = reader["ClaveMetodoPago"] as string,
                                    MetodoPago = reader["MetodoPago"] as string,
                                    ClaveCFDI = reader["ClaveCFDI"] as string,
                                    UsoCFDI = reader["UsoCFDI"] as string,
                                    Status = reader["Status"] as string,
                                    ClaveCondicionesPago = reader["ClaveCondicionesPago"] as string,
                                    Condiciones = reader["Condiciones"] as string,
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = reader["RFC"] as string,

                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    //ID_Factibilidades = reader["ID_Factibilidades"] != DBNull.Value ? (int?)reader["ID_Factibilidades"] : null
                                };

                                listado.Add(solicitud);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }


        public async Task<IEnumerable<vsolicitudusuario>> ObtenerListadovxconcepto(string concepto)
        {
            List<vsolicitudusuario> listado = new List<vsolicitudusuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vsolicitudusuario where NombrePropietario like @concepto order by NombrePropietario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {

                        selectCommand.Parameters.AddWithValue("@concepto", "%" + concepto + "%");
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vsolicitudusuario solicitud = new vsolicitudusuario
                                {
                                    IDSolicitud = (int)reader["IDSolicitud"],
                                    Nombre = reader["Nombre"] as string,
                                    SolicitadoPor = (string)reader["SolicitadoPor"],
                                    Parentesco = reader["Parentesco"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    EstadoPredio = reader["EstadoPredio"] as string,
                                    TipoUsuario = reader["TipoUsuario"] as string,
                                    TipoContrato = reader["TipoContrato"] as string,
                                    Referencias = reader["Referencias"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaCompromiso = (DateTime)reader["FechaCompromiso"],
                                    RegimenFiscal = reader["RegimenFiscal"] as string,
                                    NombrePropietario = reader["NombrePropietario"] as string,
                                    Calle = reader["Calle"] as string,
                                    id_calle = (int)reader["id_calle"],
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    Estado = reader["Estado"] as string,
                                    Pais = reader["Pais"] as string,
                                    Moneda = reader["Moneda"] as string,
                                    ClaveFormaPago = reader["ClaveFormaPago"] as string,
                                    FormaPago = reader["FormaPago"] as string,
                                    ClaveMetodoPago = reader["ClaveMetodoPago"] as string,
                                    MetodoPago = reader["MetodoPago"] as string,
                                    ClaveCFDI = reader["ClaveCFDI"] as string,
                                    UsoCFDI = reader["UsoCFDI"] as string,
                                    Status = reader["Status"] as string,
                                    ClaveCondicionesPago = reader["ClaveCondicionesPago"] as string,
                                    Condiciones = reader["Condiciones"] as string,
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = reader["RFC"] as string,
                                 
                                  
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],
                                    ID_Factibilidades = reader["ID_Factibilidades"] != DBNull.Value ? (int?)reader["ID_Factibilidades"] : null
                                };

                                listado.Add(solicitud);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }


        public async Task<Solicitud> ObtenerDetalleAsync(int idSolicitud)
        {
            Solicitud solicitudDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM solicitudusuario WHERE IDSolicitud = @IDSolicitud";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDSolicitud", idSolicitud);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                solicitudDetalle = new Solicitud
                                {
                                    IDSolicitud = (int)reader["IDSolicitud"],
                                    solicitadopor = (string)reader["SolicitadoPor"],
                                    parentesco = reader["Parentesco"] as string,
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDEstadoPredio = (int)reader["IDEstadoPredio"],
                                    IDTipoUsuario = (int)reader["IDTipoUsuario"],
                                    IDTipoContrato = (int)reader["IDTipoContrato"],
                                    Referencias = reader["Referencias"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaCompromiso = (DateTime)reader["FechaCompromiso"],
                                    IDRegimenFiscal = (int)reader["IDRegimenFiscal"],
                                    NombrePropietario = reader["NombrePropietario"] as string,
                                    id_calle = (int)reader["id_calle"],
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    IDColonia = (int)reader["IDColonia"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    CP = reader["CP"] as string,
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    Status = reader["Status"] as string,
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = reader["RFC"] as string,
                                    IDTipoIVA = (int)reader["IDTipoIVA"],
                                   
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    idregion = (int)reader["idregion"],
                                    id_ruta = (int)reader["id_ruta"],
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"]

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la solicitud: {ex.Message}");
            }

            return solicitudDetalle;
        }
        public async Task<vsolicitudusuario> ObtenerDetallevAsync(int IDSolicitud)
        {
            vsolicitudusuario solicitudDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vsolicitudusuario WHERE IDSolicitud = @IDSolicitud";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDSolicitud", IDSolicitud);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                solicitudDetalle = new vsolicitudusuario
                                {
                                    IDSolicitud = reader.GetValueOrDefault<int>("IDSolicitud"),
                                    Nombre = reader.GetStringOrEmpty("Nombre"),
                                    SolicitadoPor = reader.GetStringOrEmpty("SolicitadoPor"),
                                    Parentesco = reader.GetStringOrEmpty("Parentesco"),
                                    IDComunidad = reader.GetValueOrDefault<int>("IDComunidad"),
                                    Comunidad = reader.GetStringOrEmpty("Comunidad"),
                                    IDEstadoPredio = reader.GetValueOrDefault<int>("IDEstadoPredio"),
                                    EstadoPredio = reader.GetStringOrEmpty("EstadoPredio"),
                                    IDTipoUsuario = reader.GetValueOrDefault<int>("IDTipoUsuario"),
                                    TipoUsuario = reader.GetStringOrEmpty("TipoUsuario"),
                                    IDTipoContrato = reader.GetValueOrDefault<int>("IDTipoContrato"),
                                    TipoContrato = reader.GetStringOrEmpty("TipoContrato"),
                                    Referencias = reader.GetStringOrEmpty("Referencias"),
                                    Fecha = reader.GetValueOrDefault<DateTime>("Fecha"),
                                    FechaCompromiso = reader.GetValueOrDefault<DateTime>("FechaCompromiso"),
                                    IDRegimenFiscal = reader.GetValueOrDefault<int>("IDRegimenFiscal"),
                                    RegimenFiscal = reader.GetStringOrEmpty("RegimenFiscal"),
                                    NombrePropietario = reader.GetStringOrEmpty("NombrePropietario"),
                                    id_calle = reader.GetValueOrDefault<int>("id_calle"),
                                    Calle = reader.GetStringOrEmpty("Calle"),
                                    NoExt = reader.GetStringOrEmpty("NoExt"),
                                    NoInt = reader.GetStringOrEmpty("NoInt"),
                                    IDColonia = reader.GetValueOrDefault<int>("IDColonia"),
                                    NombreAsentamiento = reader.GetStringOrEmpty("NombreAsentamiento"),
                                    IDMunicipio = reader.GetValueOrDefault<int>("IDMunicipio"),
                                    Municipio = reader.GetStringOrEmpty("Municipio"),
                                    CP = reader.GetStringOrEmpty("CP"),
                                    IDEstado = reader.GetValueOrDefault<int>("IDEstado"),
                                    Estado = reader.GetStringOrEmpty("Estado"),
                                    IDPais = reader.GetValueOrDefault<int>("IDPais"),
                                    Pais = reader.GetStringOrEmpty("Pais"),
                                    IDMoneda = reader.GetValueOrDefault<int>("IDMoneda"),
                                    Moneda = reader.GetStringOrEmpty("Moneda"),
                                    IDFormaPago = reader.GetValueOrDefault<int>("IDFormaPago"),
                                    ClaveFormaPago = reader.GetStringOrEmpty("ClaveFormaPago"),
                                    FormaPago = reader.GetStringOrEmpty("FormaPago"),
                                    IDMetodoPago = reader.GetValueOrDefault<int>("IDMetodoPago"),
                                    ClaveMetodoPago = reader.GetStringOrEmpty("ClaveMetodoPago"),
                                    MetodoPago = reader.GetStringOrEmpty("MetodoPago"),
                                    IDUsoCFDI = reader.GetValueOrDefault<int>("IDUsoCFDI"),
                                    ClaveCFDI = reader.GetStringOrEmpty("ClaveCFDI"),
                                    UsoCFDI = reader.GetStringOrEmpty("UsoCFDI"),
                                    Status = reader.GetStringOrEmpty("Status"),
                                    IDCondicionesPago = reader.GetValueOrDefault<int>("IDCondicionesPago"),
                                    ClaveCondicionesPago = reader.GetStringOrEmpty("ClaveCondicionesPago"),
                                    Condiciones = reader.GetStringOrEmpty("Condiciones"),
                                    Telefonouno = reader.GetStringOrEmpty("Telefonouno"),
                                    Telefonodos = reader.GetStringOrEmpty("Telefonodos"),
                                    RFC = reader.GetStringOrEmpty("RFC"),
                                    idregion = reader.GetValueOrDefault<int>("idregion"),
                                    Region = reader.GetStringOrEmpty("Region"),
                                    id_ruta = reader.GetValueOrDefault<int>("id_ruta"),
                                    Ruta = reader.GetStringOrEmpty("Ruta"),
                                    Manzana = reader.GetValueOrDefault<int>("Manzana"),
                                    Lote = reader.GetValueOrDefault<int>("Lote"),
                                    Ubicacion = reader.GetStringOrEmpty("Ubicacion"),
                                    latitud = reader.GetValueOrDefault<decimal>("latitud"),
                                    longitud = reader.GetValueOrDefault<decimal>("longitud"),
                                    ID_Factibilidades = reader.GetValueOrDefault<int>("ID_Factibilidades")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la solicitud: {ex.Message}");
            }

            return solicitudDetalle;
        }


        public async Task CrearAsync(Solicitud solicitud)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO solicitudusuario (SolicitadoPor, Parentesco, IDComunidad, IDEstadoPredio, IDTipoUsuario, IDTipoContrato, Referencias, Fecha, FechaCompromiso, IDRegimenFiscal, NombrePropietario, id_calle, NoExt, NoInt, IDColonia, IDMunicipio, CP, IDEstado, IDPais, IDMoneda, IDFormaPago, IDMetodoPago, Status, IDCondicionesPago, Telefonouno, Telefonodos, RFC, IDTipoIVA, IDUsoCFDI, idregion, id_ruta, Manzana, Lote, Ubicacion, latitud, longitud)  VALUES (@SolicitadoPor, @Parentesco, @IDComunidad, @IDEstadoPredio, @IDTipoUsuario, @IDTipoContrato, @Referencias, @Fecha, @FechaCompromiso, @IDRegimenFiscal, @NombrePropietario, @id_calle, @NoExt, @NoInt, @IDColonia, @IDMunicipio, @CP, @IDEstado, @IDPais, @IDMoneda, @IDFormaPago, @IDMetodoPago, @Status, @IDCondicionesPago, @Telefonouno, @Telefonodos, @RFC, @IDTipoIVA, @IDUsoCFDI, @idregion, @id_ruta, @Manzana, @Lote, @Ubicacion, @latitud, @longitud)";

                    solicitud.Fecha = DateTime.Now;
                    string cadenafecha = solicitud.Fecha.Year.ToString() + "/" + solicitud.Fecha.Month.ToString() + "/" + solicitud.Fecha.Day.ToString();
                    string cadenafechac = solicitud.FechaCompromiso.Year.ToString() + "/" + solicitud.FechaCompromiso.Month.ToString() + "/" + solicitud.FechaCompromiso.Day.ToString();


                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@SolicitadoPor", solicitud.solicitadopor);
                        insertCommand.Parameters.AddWithValue("@Parentesco", solicitud.parentesco);
                        insertCommand.Parameters.AddWithValue("@IDComunidad", solicitud.IDComunidad);
                        insertCommand.Parameters.AddWithValue("@IDEstadoPredio", solicitud.IDEstadoPredio);
                        insertCommand.Parameters.AddWithValue("@IDTipoUsuario", solicitud.IDTipoUsuario);
                        insertCommand.Parameters.AddWithValue("@IDTipoContrato", solicitud.IDTipoContrato);
                        insertCommand.Parameters.AddWithValue("@Referencias", solicitud.Referencias);
                        insertCommand.Parameters.AddWithValue("@Fecha", cadenafecha);
                        insertCommand.Parameters.AddWithValue("@FechaCompromiso", cadenafechac);
                        insertCommand.Parameters.AddWithValue("@IDRegimenFiscal", solicitud.IDRegimenFiscal);
                        insertCommand.Parameters.AddWithValue("@NombrePropietario", solicitud.NombrePropietario);
                        insertCommand.Parameters.AddWithValue("@id_calle", solicitud.id_calle);
                        insertCommand.Parameters.AddWithValue("@NoExt", solicitud.NoExt);
                        insertCommand.Parameters.AddWithValue("@NoInt", solicitud.NoInt);
                        insertCommand.Parameters.AddWithValue("@IDColonia", solicitud.IDColonia);
                        insertCommand.Parameters.AddWithValue("@IDMunicipio", solicitud.IDMunicipio);
                        insertCommand.Parameters.AddWithValue("@CP", solicitud.CP);
                        insertCommand.Parameters.AddWithValue("@IDEstado", solicitud.IDEstado);
                        insertCommand.Parameters.AddWithValue("@IDPais", solicitud.IDPais);
                        insertCommand.Parameters.AddWithValue("@IDMoneda", solicitud.IDMoneda);
                        insertCommand.Parameters.AddWithValue("@IDFormaPago", solicitud.IDFormaPago);
                        insertCommand.Parameters.AddWithValue("@IDMetodoPago", solicitud.IDMetodoPago);
                        insertCommand.Parameters.AddWithValue("@Status", solicitud.Status);
                        insertCommand.Parameters.AddWithValue("@IDCondicionesPago", solicitud.IDCondicionesPago);
                        insertCommand.Parameters.AddWithValue("@Telefonouno", solicitud.Telefonouno);
                        insertCommand.Parameters.AddWithValue("@Telefonodos", solicitud.Telefonodos);
                        insertCommand.Parameters.AddWithValue("@RFC", solicitud.RFC);
                        insertCommand.Parameters.AddWithValue("@IDTipoIVA", solicitud.IDTipoIVA);
                       
                        insertCommand.Parameters.AddWithValue("@IDUsoCFDI", solicitud.IDUsoCFDI);
                       
                        insertCommand.Parameters.AddWithValue("@idregion", 0);  // Valor por defecto para idregion
                        insertCommand.Parameters.AddWithValue("@id_ruta", 0);  // Valor por defecto para id_ruta
                        insertCommand.Parameters.AddWithValue("@Manzana", 0);  // Valor por defecto para Manzana
                        insertCommand.Parameters.AddWithValue("@Lote", 0);  // Valor por defecto para Lote
                        insertCommand.Parameters.AddWithValue("@Ubicacion", "Desconocido");
                        insertCommand.Parameters.AddWithValue("@latitud", solicitud.latitud);
                        insertCommand.Parameters.AddWithValue("@longitud", solicitud.longitud);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear solicitud: {ex.Message}");
            }
        }

        public async Task ModificarAsync(Solicitud solicitud)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE solicitudusuario SET SolicitadoPor = @SolicitadoPor, Parentesco = @Parentesco, IDComunidad = @IDComunidad, IDTipoUsuario = @IDTipoUsuario, IDTipoContrato = @IDTipoContrato, Referencias = @Referencias, Fecha = @Fecha, FechaCompromiso = @FechaCompromiso, IDRegimenFiscal = @IDRegimenFiscal, NombrePropietario = @NombrePropietario, id_calle = @id_calle, NoExt = @NoExt, NoInt = @NoInt, IDColonia = @IDColonia, IDMunicipio = @IDMunicipio, CP = @CP, IDEstado = @IDEstado, IDPais = @IDPais, IDMoneda = @IDMoneda, IDFormaPago = @IDFormaPago, IDMetodoPago = @IDMetodoPago, Status = @Status, IDCondicionesPago = @IDCondicionesPago, Telefonouno = @Telefonouno, Telefonodos = @Telefonodos, RFC = @RFC, IDTipoIVA = @IDTipoIVA,IDUsoCFDI = @IDUsoCFDI, latitud = @latitud, longitud = @longitud
                                       WHERE IDSolicitud = @IDSolicitud";



                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDSolicitud", solicitud.IDSolicitud);
                        updateCommand.Parameters.AddWithValue("@SolicitadoPor", solicitud.solicitadopor);
                        updateCommand.Parameters.AddWithValue("@Parentesco", solicitud.parentesco);
                        updateCommand.Parameters.AddWithValue("@IDComunidad", solicitud.IDComunidad);
                        updateCommand.Parameters.AddWithValue("@IDEstadoPredio", solicitud.IDEstadoPredio);
                        updateCommand.Parameters.AddWithValue("@IDTipoUsuario", solicitud.IDTipoUsuario);
                        updateCommand.Parameters.AddWithValue("@IDTipoContrato", solicitud.IDTipoContrato);
                        updateCommand.Parameters.AddWithValue("@Referencias", solicitud.Referencias);
                        updateCommand.Parameters.AddWithValue("@Fecha", solicitud.Fecha);
                        updateCommand.Parameters.AddWithValue("@FechaCompromiso", solicitud.FechaCompromiso);
                        updateCommand.Parameters.AddWithValue("@IDRegimenFiscal", solicitud.IDRegimenFiscal);
                        updateCommand.Parameters.AddWithValue("@NombrePropietario", solicitud.NombrePropietario);
                        updateCommand.Parameters.AddWithValue("@id_calle", solicitud.id_calle);
                        updateCommand.Parameters.AddWithValue("@NoExt", solicitud.NoExt);
                        updateCommand.Parameters.AddWithValue("@NoInt", solicitud.NoInt);
                        updateCommand.Parameters.AddWithValue("@IDColonia", solicitud.IDColonia);
                        updateCommand.Parameters.AddWithValue("@IDMunicipio", solicitud.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@CP", solicitud.CP);
                        updateCommand.Parameters.AddWithValue("@IDEstado", solicitud.IDEstado);
                        updateCommand.Parameters.AddWithValue("@IDPais", solicitud.IDPais);
                        updateCommand.Parameters.AddWithValue("@IDMoneda", solicitud.IDMoneda);
                        updateCommand.Parameters.AddWithValue("@IDFormaPago", solicitud.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@IDMetodoPago", solicitud.IDMetodoPago);
                        updateCommand.Parameters.AddWithValue("@Status", solicitud.Status);
                        updateCommand.Parameters.AddWithValue("@IDCondicionesPago", solicitud.IDCondicionesPago);
                        updateCommand.Parameters.AddWithValue("@Telefonouno", solicitud.Telefonouno);
                        updateCommand.Parameters.AddWithValue("@Telefonodos", solicitud.Telefonodos);
                        updateCommand.Parameters.AddWithValue("@RFC", solicitud.RFC);
                        updateCommand.Parameters.AddWithValue("@IDTipoIVA", solicitud.IDTipoIVA);
                      
                        updateCommand.Parameters.AddWithValue("@IDUsoCFDI", solicitud.IDUsoCFDI);
                        updateCommand.Parameters.AddWithValue("@latitud", solicitud.latitud);
                        updateCommand.Parameters.AddWithValue("@longitud", solicitud.longitud);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar solicitud: {ex.Message}");
            }
        }

        ///----------------------------------------------------------------------------------------------
        public async Task AsignarUbicacionAsync(Solicitud solicitud)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = @"UPDATE solicitudusuario SET idregion=@idregion,id_ruta=@id_ruta, manzana=@manzana, Lote=@lote, ubicacion=@ubicacion  WHERE IDSolicitud = @IDSolicitud";



                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDSolicitud", solicitud.IDSolicitud);
                        updateCommand.Parameters.AddWithValue("@idregion", solicitud.idregion);
                        updateCommand.Parameters.AddWithValue("@id_ruta", solicitud.id_ruta);
                        updateCommand.Parameters.AddWithValue("@manzana", solicitud.Manzana);
                        updateCommand.Parameters.AddWithValue("@lote", solicitud.Lote);
                        updateCommand.Parameters.AddWithValue("@ubicacion", solicitud.Ubicacion);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar solicitud: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idSolicitud)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM solicitudusuario WHERE IDSolicitud = @IDSolicitud";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@IDSolicitud", idSolicitud);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar solicitud: {ex.Message}");
            }
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerComboSolicitudesAsync(int idSolicitud)
        {
            List<SelectListItem> listado = new List<SelectListItem>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT IDSolicitud, SolicitadoPor FROM solicitudusuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SelectListItem option = new SelectListItem
                                {
                                    Value = reader["IDSolicitud"].ToString(),
                                    Text = reader["SolicitadoPor"].ToString(),
                                    Selected = (int)reader["IDSolicitud"] == idSolicitud
                                };

                                listado.Add(option);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener combo de solicitudes: {ex.Message}");
            }

            return listado;
        }

        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Solicitud> solicitudes, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Solicitudes");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:G1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado de Solicitudes";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:G2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:G3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "ID";
                    worksheet.Cells[5, 2].Value = "Solicitado Por";
                    worksheet.Cells[5, 3].Value = "RFC";
                    worksheet.Cells[5, 4].Value = "Calle";
                    worksheet.Cells[5, 5].Value = "Colonia";
                    worksheet.Cells[5, 6].Value = "Municipio";
                    worksheet.Cells[5, 7].Value = "CP";

                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:G5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // Rellenar la hoja de trabajo con los datos de las solicitudes
                    int row = 6;
                    foreach (var solicitud in solicitudes)
                    {
                        worksheet.Cells[row, 1].Value = solicitud.IDSolicitud;
                        worksheet.Cells[row, 2].Value = solicitud.solicitadopor;
                        worksheet.Cells[row, 3].Value = solicitud.RFC;
                        worksheet.Cells[row, 4].Value = solicitud.id_calle;
                        worksheet.Cells[row, 5].Value = solicitud.IDColonia;
                        worksheet.Cells[row, 6].Value = solicitud.IDMunicipio;
                        worksheet.Cells[row, 7].Value = solicitud.CP;

                        row++;
                    }

                    // Ajustar el tamaño de las columnas
                    worksheet.Cells.AutoFitColumns();

                    // Guardar el paquete Excel en un flujo de memoria
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return stream;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar el catálogo de solicitudes en Excel", ex);
            }
        }

        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                logotipo = (byte[])reader["Logo_Empresa"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }

        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }

        public async Task<List<vsolicitudusuario>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {

            List<vsolicitudusuario> listado = new List<vsolicitudusuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vsolicitudusuario where fecha>=@fechainicio and fecha<=@fechafinal  order by fecha, IDSolicitud ";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vsolicitudusuario solicitud = new vsolicitudusuario
                                {
                                    IDSolicitud = (int)reader["IDSolicitud"],
                                    Nombre = reader["Nombre"] as string,
                                    SolicitadoPor = (string)reader["SolicitadoPor"],
                                    Parentesco = reader["Parentesco"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    EstadoPredio = reader["EstadoPredio"] as string,
                                    TipoUsuario = reader["TipoUsuario"] as string,
                                    TipoContrato = reader["TipoContrato"] as string,
                                    Referencias = reader["Referencias"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaCompromiso = (DateTime)reader["FechaCompromiso"],
                                    RegimenFiscal = reader["RegimenFiscal"] as string,
                                    NombrePropietario = reader["NombrePropietario"] as string,
                                    id_calle = (int)reader["id_calle"],
                                    Calle = reader["Calle"] as string,
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    Estado = reader["Estado"] as string,
                                    Pais = reader["Pais"] as string,
                                    Moneda = reader["Moneda"] as string,
                                    ClaveFormaPago = reader["ClaveFormaPago"] as string,
                                    FormaPago = reader["FormaPago"] as string,
                                    ClaveMetodoPago = reader["ClaveMetodoPago"] as string,
                                    MetodoPago = reader["MetodoPago"] as string,
                                    ClaveCFDI = reader["ClaveCFDI"] as string,
                                    UsoCFDI = reader["UsoCFDI"] as string,
                                    Status = reader["Status"] as string,
                                    ClaveCondicionesPago = reader["ClaveCondicionesPago"] as string,
                                    Condiciones = reader["Condiciones"] as string,
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = reader["RFC"] as string,
                                    Tasa = reader["Tasa"] as string,
                                
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],




                                };

                                listado.Add(solicitud);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<List<vsolicitudusuario>> ObtenerListadovfechasyestado(DateTime fechainicio, DateTime fechafinal, string estado)
        {

            List<vsolicitudusuario> listado = new List<vsolicitudusuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vsolicitudusuario where fecha>=@fechainicio and fecha<=@fechafinal and Status=@Estado order by fecha, IDSolicitud";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        selectCommand.Parameters.AddWithValue("@Estado", estado);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vsolicitudusuario solicitud = new vsolicitudusuario
                                {
                                    IDSolicitud = (int)reader["IDSolicitud"],
                                    Nombre = reader["Nombre"] as string,
                                    SolicitadoPor = (string)reader["SolicitadoPor"],
                                    Parentesco = reader["Parentesco"] as string,
                                    Comunidad = reader["Comunidad"] as string,
                                    EstadoPredio = reader["EstadoPredio"] as string,
                                    TipoUsuario = reader["TipoUsuario"] as string,
                                    TipoContrato = reader["TipoContrato"] as string,
                                    Referencias = reader["Referencias"] as string,
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaCompromiso = (DateTime)reader["FechaCompromiso"],
                                    RegimenFiscal = reader["RegimenFiscal"] as string,
                                    NombrePropietario = reader["NombrePropietario"] as string,
                                    id_calle = (int)reader["id_calle"],
                                    Calle = reader["Calle"] as string,
                                    NoExt = reader["NoExt"] as string,
                                    NoInt = reader["NoInt"] as string,
                                    NombreAsentamiento = reader["NombreAsentamiento"] as string,
                                    Municipio = reader["Municipio"] as string,
                                    CP = reader["CP"] as string,
                                    Estado = reader["Estado"] as string,
                                    Pais = reader["Pais"] as string,
                                    Moneda = reader["Moneda"] as string,
                                    ClaveFormaPago = reader["ClaveFormaPago"] as string,
                                    FormaPago = reader["FormaPago"] as string,
                                    ClaveMetodoPago = reader["ClaveMetodoPago"] as string,
                                    MetodoPago = reader["MetodoPago"] as string,
                                    ClaveCFDI = reader["ClaveCFDI"] as string,
                                    UsoCFDI = reader["UsoCFDI"] as string,
                                    Status = reader["Status"] as string,
                                    ClaveCondicionesPago = reader["ClaveCondicionesPago"] as string,
                                    Condiciones = reader["Condiciones"] as string,
                                    Telefonouno = reader["Telefonouno"] as string,
                                    Telefonodos = reader["Telefonodos"] as string,
                                    RFC = reader["RFC"] as string,
                                    Tasa = reader["Tasa"] as string,
                                   
                                    Region = reader["Region"] as string,
                                    Ruta = reader["Ruta"] as string,
                                    Manzana = (int)reader["Manzana"],
                                    Lote = (int)reader["Lote"],
                                    Ubicacion = reader["Ubicacion"] as string,
                                    latitud = (decimal)reader["latitud"],
                                    longitud = (decimal)reader["longitud"],




                                };

                                listado.Add(solicitud);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }


        public async Task<List<graficasolicitudes>> ObtenerDatosGrafica()
        {

            List<graficasolicitudes> listado = new List<graficasolicitudes>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT valorcadmes(fecha) as mes, year(fecha) as periodo,count(IDSolicitud) as cuantos FROM solicitudusuario group by  year(fecha) desc, month(fecha) asc limit 12";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                graficasolicitudes solicitud = new graficasolicitudes
                                {

                                    mes = reader["mes"] + " " + (int)reader["periodo"] as string,

                                    cuantos = (long)reader["cuantos"]


                                };

                                listado.Add(solicitud);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }

    }
}
