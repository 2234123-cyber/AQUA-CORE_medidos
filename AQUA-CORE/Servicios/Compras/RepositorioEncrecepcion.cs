using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.StyledXmlParser.Jsoup.Select;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;

namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioEncrecepcion
    {
        Task<int> CrearAsync(encrecepcion objencrecepcion);
        Task<IEnumerable<encrecepcion>> ObtenerListado();
        Task<IEnumerable<vencrecepcion>> ObtenerListadoV();
        Task<encrecepcion> ObtenerDetalleAsync(int id);
        Task CancelarAsync(int id);

        Task ModificarAsync(encrecepcion objencrecepcion);

        Task AutorizarOrdenCompraAsync(int id);

        Task<encrecepcion> ObtenerOrdenPorIdAsync(int id);

        Task<vencrecepcion> VObtenerDetalle(int id);

        Task<IEnumerable<vdetrecepcion>> VObtenerDetalleAsync(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vencrecepcion> encrecepcion, string nombreEmpresa);

        Task<List<vencrecepcion>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);

        Task<encrecepcion> ObtenerDetalle(int id);
    }

    public class RepositorioEncrecepcion : IRepositorioEncrecepcion
    {
        private readonly string connectionString;

        public RepositorioEncrecepcion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<encrecepcion>> ObtenerListado()
        {
            List<encrecepcion> listado = new List<encrecepcion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encrecepcion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                encrecepcion objAlgoritmos = new encrecepcion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDRecepcion = (int)reader["IDRecepcion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = (string)reader["Observacion"],
                                    Usuario = (string)reader["Usuario"],
                                    DocumentoFactura = (string)reader["DocumentoFactura"],
                                    Subtotal = (decimal)reader["Subtotal"],                                   
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Status = (string)reader["Status"]

                                };

                                listado.Add(objAlgoritmos);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }




        public async Task<IEnumerable<vencrecepcion>> ObtenerListadoV()
        {
            List<vencrecepcion> listado = new List<vencrecepcion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencrecepcion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vencrecepcion objAlgoritmos = new vencrecepcion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idrecepcion = reader.IsDBNull(reader.GetOrdinal("idrecepcion")) ? 0 : (int)reader["idrecepcion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = reader.IsDBNull(reader.GetOrdinal("Observacion")) ? string.Empty : (string)reader["Observacion"],
                                    Usuario = reader.IsDBNull(reader.GetOrdinal("Usuario")) ? string.Empty : (string)reader["Usuario"],
                                    documentofactura = reader.IsDBNull(reader.GetOrdinal("documentofactura")) ? string.Empty : (string)reader["documentofactura"],
                                    Subtotal = reader.IsDBNull(reader.GetOrdinal("Subtotal")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.IsDBNull(reader.GetOrdinal("IVA")) ? 0 : reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.IsDBNull(reader.GetOrdinal("Total")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Total")),
                                    Proveedor = reader.IsDBNull(reader.GetOrdinal("Proveedor")) ? string.Empty : (string)reader["Proveedor"],
                                    MetodoPago = reader.IsDBNull(reader.GetOrdinal("MetodoPago")) ? string.Empty : (string)reader["MetodoPago"],
                                    FormaPago = reader.IsDBNull(reader.GetOrdinal("FormaPago")) ? string.Empty : (string)reader["FormaPago"],
                                    CondicionesPago = reader.IsDBNull(reader.GetOrdinal("CondicionesPago")) ? string.Empty : (string)reader["CondicionesPago"],
                                    UsoCFDI = reader.IsDBNull(reader.GetOrdinal("UsoCFDI")) ? string.Empty : (string)reader["UsoCFDI"],
                                    Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? string.Empty : (string)reader["Status"]




                                };

                                listado.Add(objAlgoritmos);
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                Console.WriteLine($"Error al Obtener Listado: {ex.Message}");
            }

            return listado;
        }


        //public async Task<int> CrearAsync(encrecepcion objencrecepcion)
        //{
        //    using (MySqlConnection connection = new MySqlConnection(connectionString))
        //    {
        //        await connection.OpenAsync();

        //        string insertQuery = "INSERT INTO encrecepcion (Fecha, Observacion, Usuario, " +
        //            "DocumentoFactura, Subtotal, IVA, Total, IDProveedor, IDMetodoPago, IDFormaPago, " +
        //            "IDCondicionesPago, IDUsoCFDI, Status) VALUES (@Value2, @Value3, @Value4, @Value5, " +
        //            "@Value6, @Value7, @Value8, @Value9, @Value10, @Value11, @Value12, @Value13, @Value14);";

        //        using (var insertCommand = new MySqlCommand(insertQuery, connection))
        //        {
        //            insertCommand.Parameters.AddWithValue("@Value2", objencrecepcion.Fecha);
        //            insertCommand.Parameters.AddWithValue("@Value3", objencrecepcion.Observacion);
        //            insertCommand.Parameters.AddWithValue("@Value4", objencrecepcion.Usuario);
        //            insertCommand.Parameters.AddWithValue("@Value5", objencrecepcion.DocumentoFactura);
        //            insertCommand.Parameters.AddWithValue("@Value6", objencrecepcion.Subtotal);
        //            insertCommand.Parameters.AddWithValue("@Value7", objencrecepcion.IVA);
        //            insertCommand.Parameters.AddWithValue("@Value8", objencrecepcion.Total);
        //            insertCommand.Parameters.AddWithValue("@Value9", objencrecepcion.IDProveedor);
        //            insertCommand.Parameters.AddWithValue("@Value10", objencrecepcion.IDMetodoPago);
        //            insertCommand.Parameters.AddWithValue("@Value11", objencrecepcion.IDFormaPago);
        //            insertCommand.Parameters.AddWithValue("@Value12", objencrecepcion.IDCondicionesPago);
        //            insertCommand.Parameters.AddWithValue("@Value13", objencrecepcion.IDUsoCFDI);
        //            insertCommand.Parameters.AddWithValue("@Value14", objencrecepcion.Status);

        //            // Ejecutar la inserción
        //            await insertCommand.ExecuteNonQueryAsync();
        //        }

        //        // Recuperar el último ID insertado
        //        using (var idCommand = new MySqlCommand("SELECT LAST_INSERT_ID();", connection))
        //        {
        //            var idrecepcion = Convert.ToInt32(await idCommand.ExecuteScalarAsync());
        //            return idrecepcion;
        //        }
        //    }
        //}




        public async Task<int> CrearAsync(encrecepcion objencrecepcion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO encrecepcion (Fecha, Observacion, Usuario, " +
                        "DocumentoFactura, Subtotal, IVA, Total, IDProveedor, IDMetodoPago, IDFormaPago, " +
                        "IDCondicionesPago, IDUsoCFDI, Status) VALUES (@Value2, @Value3, @Value4, @Value5, " +
                        "@Value6, @Value7, @Value8, @Value9, @Value10, @Value11, @Value12, @Value13, @Value14);";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Value2", objencrecepcion.Fecha);
                        insertCommand.Parameters.AddWithValue("@Value3", objencrecepcion.Observacion);
                        insertCommand.Parameters.AddWithValue("@Value4", objencrecepcion.Usuario);
                        insertCommand.Parameters.AddWithValue("@Value5", objencrecepcion.DocumentoFactura);
                        insertCommand.Parameters.AddWithValue("@Value6", objencrecepcion.Subtotal);
                        insertCommand.Parameters.AddWithValue("@Value7", objencrecepcion.IVA);
                        insertCommand.Parameters.AddWithValue("@Value8", objencrecepcion.Total);
                        insertCommand.Parameters.AddWithValue("@Value9", objencrecepcion.IDProveedor);
                        insertCommand.Parameters.AddWithValue("@Value10", objencrecepcion.IDMetodoPago);
                        insertCommand.Parameters.AddWithValue("@Value11", objencrecepcion.IDFormaPago);
                        insertCommand.Parameters.AddWithValue("@Value12", objencrecepcion.IDCondicionesPago);
                        insertCommand.Parameters.AddWithValue("@Value13", objencrecepcion.IDUsoCFDI);
                        insertCommand.Parameters.AddWithValue("@Value14", objencrecepcion.Status);

                        // Ejecutar la inserción
                        await insertCommand.ExecuteNonQueryAsync();
                    }

                    // Recuperar el último ID insertado
                    using (var idCommand = new MySqlCommand("SELECT LAST_INSERT_ID();", connection))
                    {
                        var idrecepcion = Convert.ToInt32(await idCommand.ExecuteScalarAsync());
                        return idrecepcion;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log de error (opcional, si tienes un sistema de logs)
                Console.WriteLine($"Error en CrearAsync: {ex.Message}");

                // Opcionalmente puedes lanzar la excepción para manejarla en un nivel superior
                throw new Exception("Error al crear la recepción en la base de datos.", ex);
            }
        }



        public async Task<encrecepcion> ObtenerDetalleAsync(int id)
        {
            encrecepcion Detalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encrecepcion WHERE IDRecepcion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Detalle = new encrecepcion

                                {
                                    IDRecepcion = reader["IDRecepcion"] != DBNull.Value ? (int)reader["IDRecepcion"] : 0,
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : DateTime.MinValue,
                                    Observacion = reader["Observacion"] != DBNull.Value ? (string)reader["Observacion"] : string.Empty,
                                    //Usuario = reader["Usuario"] != DBNull.Value ? (string)reader["Usuario"] : 0,
                                    DocumentoFactura = reader["DocumentoFactura"] != DBNull.Value ? (string)reader["DocumentoFactura"] : string.Empty,
                                    Subtotal = reader["Subtotal"] != DBNull.Value ? (decimal)reader["Subtotal"] : 0m,
                                    IVA = reader["IVA"] != DBNull.Value ? (decimal)reader["IVA"] : 0m,
                                    Total = reader["Total"] != DBNull.Value ? (decimal)reader["Total"] : 0m,
                                    IDProveedor = reader["IDProveedor"] != DBNull.Value ? (int)reader["IDProveedor"] : 0,
                                    IDMetodoPago = reader["IDMetodoPago"] != DBNull.Value ? (int)reader["IDMetodoPago"] : 0,
                                    IDFormaPago = reader["IDFormaPago"] != DBNull.Value ? (int)reader["IDFormaPago"] : 0,
                                    IDCondicionesPago = reader["IDCondicionesPago"] != DBNull.Value ? (int)reader["IDCondicionesPago"] : 0,
                                    IDUsoCFDI = reader["IDUsoCFDI"] != DBNull.Value ? (int)reader["IDUsoCFDI"] : 0,
                                    Status = reader["Status"] != DBNull.Value ? (string)reader["Status"] : string.Empty

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return Detalle;
        }



        public async Task CancelarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();


                    string updateQuery = "UPDATE encrecepcion SET Status = @Status WHERE IDRecepcion = @IDRecepcion";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Status", "Cancelado"); // Cambia este valor según el campo que tengas
                        updateCommand.Parameters.AddWithValue("@IDRecepcion", id);
                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"La orden de compra con la clave '{id}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al cancelar la orden de compra: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al cancelar la orden de compra: {ex.Message}");
            }
        }


        public async Task ModificarAsync(encrecepcion objencrecepcion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE encrecepcion SET Fecha = @Value2, Observacion = @Value3, Usuario = @Value4, DocumentoFactura = @Value5,Subtotal = @Value6,IVA = @Value7,Total = @Value8,IDProveedor = @Value9,IDMetodoPago = @Value10,IDFormaPago = @Value11,IDCondicionesPago = @Value12,IDUsoCFDI = @Value13,Status = @Value14 WHERE IDRecepcion = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Value1", objencrecepcion.IDRecepcion);

                        updateCommand.Parameters.AddWithValue("@Value2", objencrecepcion.Fecha);
                        updateCommand.Parameters.AddWithValue("@Value3", objencrecepcion.Observacion);
                        updateCommand.Parameters.AddWithValue("@Value4", objencrecepcion.Usuario);
                        updateCommand.Parameters.AddWithValue("@Value5", objencrecepcion.DocumentoFactura);
                        updateCommand.Parameters.AddWithValue("@Value6", objencrecepcion.Subtotal);
                        updateCommand.Parameters.AddWithValue("@Value7", objencrecepcion.IVA);
                        updateCommand.Parameters.AddWithValue("@Value8", objencrecepcion.Total);
                        updateCommand.Parameters.AddWithValue("@Value9", objencrecepcion.IDProveedor);
                        updateCommand.Parameters.AddWithValue("@Value10", objencrecepcion.IDMetodoPago);
                        updateCommand.Parameters.AddWithValue("@Value11", objencrecepcion.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@Value12", objencrecepcion.IDCondicionesPago);
                        updateCommand.Parameters.AddWithValue("@Value13", objencrecepcion.IDUsoCFDI);
                        updateCommand.Parameters.AddWithValue("@Value14", objencrecepcion.Status);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }




        public async Task AutorizarOrdenCompraAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    // Actualiza el estado de la orden de compra
                    string updateEncOrdenQuery = "UPDATE encrecepcion SET Status = 'Autorizado' WHERE IDRecepcion = @IDRecepcion";
                    using (var updateEncOrdenCommand = new MySqlCommand(updateEncOrdenQuery, connection))
                    {
                        updateEncOrdenCommand.Parameters.AddWithValue("@IDRecepcion", id);
                        await updateEncOrdenCommand.ExecuteNonQueryAsync();
                    }

                    // Actualiza el estado de los detalles de la orden
                    string updateDetOrdenQuery = "UPDATE detrecepcion SET Status = 'Autorizado' WHERE IDRecepcion = @IDRecepcion"; // Asegúrate de que esto coincida con la clave foránea
                    using (var updateDetOrdenCommand = new MySqlCommand(updateDetOrdenQuery, connection))
                    {
                        updateDetOrdenCommand.Parameters.AddWithValue("@IDRecepcion", id);
                        await updateDetOrdenCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al autorizar la orden de compra: {ex.Message}");
            }
        }



        public async Task<encrecepcion> ObtenerOrdenPorIdAsync(int id)
        {
            encrecepcion orden = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encrecepcion WHERE IDRecepcion = @IDRecepcion";
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDRecepcion", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                orden = new encrecepcion
                                {
                                    IDRecepcion = reader["idrecepcion"] != DBNull.Value ? (int)reader["idrecepcion"] : 0, // Valor por defecto 0 para int
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : DateTime.MinValue, // Valor por defecto para fechas
                                    IDProveedor = reader["IDProveedor"] != DBNull.Value ? (int)reader["IDProveedor"] : 0, // Valor por defecto vacío para strings
                                    IDFormaPago = reader["IDFormaPago"] != DBNull.Value ? (int)reader["IDFormaPago"] : 0,
                                    Observacion = reader["Observacion"] != DBNull.Value ? (string)reader["Observacion"] : string.Empty,
                                    Subtotal = reader["Subtotal"] != DBNull.Value ? (decimal)reader["Subtotal"] : 0, // Valor por defecto 0 para decimal
                                    IVA = reader["IVA"] != DBNull.Value ? (decimal)reader["IVA"] : 0,
                                    Total = reader["Total"] != DBNull.Value ? (decimal)reader["Total"] : 0,
                                    IDMetodoPago = reader["IDMetodoPago"] != DBNull.Value ? (int)reader["IDMetodoPago"] : 0,
                                    IDCondicionesPago = reader["IDCondicionesPago"] != DBNull.Value ? (int)reader["IDCondicionesPago"] : 0,
                                    Status = reader["Status"] != DBNull.Value ? (string)reader["Status"] : string.Empty,
                                    Usuario = reader["Usuario"] != DBNull.Value ? (string)reader["Usuario"] : string.Empty,
                                    DocumentoFactura = reader["documentofactura"] != DBNull.Value ? (string)reader["documentofactura"] : string.Empty,
                                    IDUsoCFDI = reader["IDUsoCFDI"] != DBNull.Value ? (int)reader["IDUsoCFDI"] : 0

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener la orden de compra: {ex.Message}");
            }

            return orden;
        }


        public async Task<encrecepcion> ObtenerDetalle(int id)
        {
            encrecepcion encrequi = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encrecepcion WHERE IDRecepcion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                encrequi = new encrecepcion

                                {
                                    IDRecepcion = (int)reader["IDRecepcion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = (string)reader["Observacion"],
                                    Usuario = (string)reader["Usuario"],
                                    DocumentoFactura = (string)reader["DocumentoFactura"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Status = (string)reader["Status"]

                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return encrequi;
        }



        public async Task<vencrecepcion> VObtenerDetalle(int id)
        {
            vencrecepcion encrequi = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencrecepcion WHERE idrecepcion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                encrequi = new vencrecepcion

                                {
                                    idrecepcion = reader["idrecepcion"] != DBNull.Value ? (int)reader["idrecepcion"] : 0, // Valor por defecto 0 para int
                                    Fecha = reader["Fecha"] != DBNull.Value ? (DateTime)reader["Fecha"] : DateTime.MinValue, // Valor por defecto para fechas
                                    Proveedor = reader["Proveedor"] != DBNull.Value ? (string)reader["Proveedor"] : string.Empty, // Valor por defecto vacío para strings
                                    FormaPago = reader["FormaPago"] != DBNull.Value ? (string)reader["FormaPago"] : string.Empty,
                                    Observacion = reader["Observacion"] != DBNull.Value ? (string)reader["Observacion"] : string.Empty,
                                    Subtotal = reader["Subtotal"] != DBNull.Value ? (decimal)reader["Subtotal"] : 0, // Valor por defecto 0 para decimal
                                    IVA = reader["IVA"] != DBNull.Value ? (decimal)reader["IVA"] : 0,
                                    Total = reader["Total"] != DBNull.Value ? (decimal)reader["Total"] : 0,
                                    MetodoPago = reader["MetodoPago"] != DBNull.Value ? (string)reader["MetodoPago"] : string.Empty,
                                    CondicionesPago = reader["CondicionesPago"] != DBNull.Value ? (string)reader["CondicionesPago"] : string.Empty,
                                    Status = reader["Status"] != DBNull.Value ? (string)reader["Status"] : string.Empty,
                                    Usuario = reader["Usuario"] != DBNull.Value ? (string)reader["Usuario"] : string.Empty,
                                    documentofactura = reader["documentofactura"] != DBNull.Value ? (string)reader["documentofactura"] : string.Empty,
                                    UsoCFDI = reader["UsoCFDI"] != DBNull.Value ? (string)reader["UsoCFDI"] : string.Empty


                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return encrequi;
        }




        public async Task<IEnumerable<vdetrecepcion>> VObtenerDetalleAsync(int id)
        {
            List<vdetrecepcion> listado = new List<vdetrecepcion>();


            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vdetrecepcion WHERE iddetrecepcion =" + id;
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vdetrecepcion objCarritoC = new vdetrecepcion

                                {
                                    iddetrecepcion = (int)reader["iddetrecepcion"],
                                    idrecepcion = (int)reader["idrecepcion"],

                                    Concepto = (string)reader["Concepto"],
                                    cantidad = reader.GetDecimal(reader.GetOrdinal("cantidad")),
                                    costo = reader.GetDecimal(reader.GetOrdinal("costo")),
                                    descuento = reader.GetDecimal(reader.GetOrdinal("descuento")),
                                    importe = reader.GetDecimal(reader.GetOrdinal("importe")),
                                    iva = (bool)reader["iva"],
                                    importeiva = reader.GetDecimal(reader.GetOrdinal("importeiva")),
                                    importetotal = reader.GetDecimal(reader.GetOrdinal("importetotal")),
                                    nota = (string)reader["nota"],
                                    suministro = reader.GetDecimal(reader.GetOrdinal("suministro")),
                                    status = (string)reader["status"]

                                };

                                listado.Add(objCarritoC);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de ruta: {ex.Message}");
            }

            return listado;
        }




        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<vencrecepcion> encrecepcion, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Recepción");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:M1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado Recepción";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:M2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:M3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "Fecha";
                    worksheet.Cells[5, 2].Value = "Observacion";
                    worksheet.Cells[5, 3].Value = "Usuario";
                    worksheet.Cells[5, 4].Value = "Documento Factura";
                    worksheet.Cells[5, 5].Value = "Subtotal";
                    worksheet.Cells[5, 6].Value = "IVA";
                    worksheet.Cells[5, 7].Value = "TOTAL";
                    worksheet.Cells[5, 8].Value = "Proveedor";
                    worksheet.Cells[5, 9].Value = "Metodo Pago";
                    worksheet.Cells[5, 10].Value = "Forma Pago";
                    worksheet.Cells[5, 11].Value = "Condiciones Pago";
                    worksheet.Cells[5, 12].Value = "Uso CFDI";
                    worksheet.Cells[5, 13].Value = "Status";
 


                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:M5"])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    // se Rellena la hoja de trabajo con los datos de la vista de comunidades
                    int row = 6;
                    foreach (var recep in encrecepcion)
                    {
                        worksheet.Cells[row, 1].Value = recep.Fecha.ToString("yyyy-MM-dd"); ;
                        worksheet.Cells[row, 2].Value = recep.Observacion;
                        worksheet.Cells[row, 3].Value = recep.Usuario;
                        worksheet.Cells[row, 4].Value = recep.documentofactura;
                        worksheet.Cells[row, 5].Value = recep.Subtotal;
                        worksheet.Cells[row, 6].Value = recep.IVA;
                        worksheet.Cells[row, 7].Value = recep.Total;
                        worksheet.Cells[row, 8].Value = recep.Proveedor;
                        worksheet.Cells[row, 9].Value = recep.MetodoPago;
                        worksheet.Cells[row, 10].Value = recep.FormaPago;                                  
                        worksheet.Cells[row, 11].Value = recep.CondicionesPago;                                 
                        worksheet.Cells[row, 12].Value = recep.UsoCFDI;
                        worksheet.Cells[row, 13].Value = recep.Status;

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
                // Manejar excepciones
                throw new Exception("Error al generar el catálogo de Recepción en Excel", ex);
            }
        }




        public async Task<List<vencrecepcion>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {

            List<vencrecepcion> listado = new List<vencrecepcion>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencrecepcion where fecha >= @fechainicio AND fecha < DATE_ADD(@fechafinal, INTERVAL 1 DAY)  order by fecha, idrecepcion ";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vencrecepcion compra = new vencrecepcion
                                {
                                    idrecepcion = reader.IsDBNull(reader.GetOrdinal("idrecepcion")) ? 0 : (int)reader["idrecepcion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = reader.IsDBNull(reader.GetOrdinal("Observacion")) ? string.Empty : (string)reader["Observacion"],
                                    Usuario = reader.IsDBNull(reader.GetOrdinal("Usuario")) ? string.Empty : (string)reader["Usuario"],
                                    documentofactura = reader.IsDBNull(reader.GetOrdinal("documentofactura")) ? string.Empty : (string)reader["documentofactura"],
                                    Subtotal = reader.IsDBNull(reader.GetOrdinal("Subtotal")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.IsDBNull(reader.GetOrdinal("IVA")) ? 0 : reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.IsDBNull(reader.GetOrdinal("Total")) ? 0 : reader.GetDecimal(reader.GetOrdinal("Total")),
                                    Proveedor = reader.IsDBNull(reader.GetOrdinal("Proveedor")) ? string.Empty : (string)reader["Proveedor"],
                                    MetodoPago = reader.IsDBNull(reader.GetOrdinal("MetodoPago")) ? string.Empty : (string)reader["MetodoPago"],
                                    FormaPago = reader.IsDBNull(reader.GetOrdinal("FormaPago")) ? string.Empty : (string)reader["FormaPago"],
                                    CondicionesPago = reader.IsDBNull(reader.GetOrdinal("CondicionesPago")) ? string.Empty : (string)reader["CondicionesPago"],
                                    UsoCFDI = reader.IsDBNull(reader.GetOrdinal("UsoCFDI")) ? string.Empty : (string)reader["UsoCFDI"],
                                    Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? string.Empty : (string)reader["Status"]



                                };

                                listado.Add(compra);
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



