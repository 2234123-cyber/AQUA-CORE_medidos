using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using AQUA_CORE.Models.solicitudes;
using AQUA_CORE.ViewsModels;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.StyledXmlParser.Jsoup.Select;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios.Compras
{

    public interface IRepositorioencordencompra
    {
        Task<int> CrearAsync(encordencompra objencordencompra);
        Task<IEnumerable<encordencompra>> ObtenerListado();
        Task<IEnumerable<Vencordencompra>> ObtenerListadoV();
        Task ModificarAsync(encordencompra objencordencompra);
        Task<encordencompra> ObtenerDetalleAsync(int idencordencompra);

        Task<encordencompra> ObtenerDetalle(int id);
        Task<Vencordencompra> VObtenerDetalle(int id);

        Task<CarritoRequi> VObtenerDetalles(int id);

        Task<IEnumerable<vdetordencompra>> VObtenerDetalleAsync(int id);

        Task CancelarAsync(int id);
        Task EliminarAsync(int id);

        Task AutorizarOrdenCompraAsync(int id);

        Task<encordencompra> ObtenerOrdenPorIdAsync(int id);

        Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Vencordencompra> encordencompra, string nombreEmpresa);

        Task<List<Vencordencompra>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal);

        Task<List<graficasolicitudes>> ObtenerDatosGrafica();
        Task<List<Vencordencompra>> ObtenerListadovfechasyestado(DateTime fechainicio, DateTime fechafinal, string estado);


    }

    public class Repositorioencordencompra : IRepositorioencordencompra
    {
        private readonly string connectionString;

        public Repositorioencordencompra(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<encordencompra>> ObtenerListado()
        {
            List<encordencompra> listado = new List<encordencompra>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encordencompra"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                encordencompra objencordencompra = new encordencompra

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDOrdenCompra = (int)reader["IDOrdenCompra"],
                                    Serie = (string)reader["Serie"],
                                    Numero = (int)reader["Numero"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Status = (string)reader["Status"],
                                    UserID = (string)reader["UserID"],
                                    TipoCambio = (int)reader["TipoCambio"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Entregaren = (string)reader["Entregaren"],
                                    Ticket = (string)reader["Ticket"]


                                };

                                listado.Add(objencordencompra);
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

        public async Task<int> CrearAsync(encordencompra objencordencompra)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = @"INSERT INTO encordencompra ( Fecha, FechaRequiere, IDProveedor, IDFormaPago,IDMoneda,Observacion,Subtotal,IVA,Total,IDMetodoPago,IDCondicionesPago,Status,UserID,TipoCambio,IDUsoCFDI,Entregaren,Ticket, Serie, Numero) 
                VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14,@Value15,@Value16,@Value17,@Value18, @Value19, @Value20);
                SELECT LAST_INSERT_ID(); ";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                   
                    insertCommand.Parameters.AddWithValue("@Value2", objencordencompra.Fecha);
                    insertCommand.Parameters.AddWithValue("@Value3", objencordencompra.FechaRequiere);
                    insertCommand.Parameters.AddWithValue("@Value4", objencordencompra.IDProveedor);
                    insertCommand.Parameters.AddWithValue("@Value5", objencordencompra.IDFormaPago);
                    insertCommand.Parameters.AddWithValue("@Value6", objencordencompra.IDMoneda);
                    insertCommand.Parameters.AddWithValue("@Value7", objencordencompra.Observacion);
                    insertCommand.Parameters.AddWithValue("@Value8", objencordencompra.Subtotal);
                    insertCommand.Parameters.AddWithValue("@Value9", objencordencompra.IVA);
                    insertCommand.Parameters.AddWithValue("@Value10", objencordencompra.Total);
                    insertCommand.Parameters.AddWithValue("@Value11", objencordencompra.IDMetodoPago);
                    insertCommand.Parameters.AddWithValue("@Value12", objencordencompra.IDCondicionesPago);
                    insertCommand.Parameters.AddWithValue("@Value13", objencordencompra.Status);
                    insertCommand.Parameters.AddWithValue("@Value14", objencordencompra.UserID);
                    insertCommand.Parameters.AddWithValue("@Value15", objencordencompra.TipoCambio);
                    insertCommand.Parameters.AddWithValue("@Value16", objencordencompra.IDUsoCFDI);
                    insertCommand.Parameters.AddWithValue("@Value17", objencordencompra.Entregaren);
                    insertCommand.Parameters.AddWithValue("@Value18", objencordencompra.Ticket);
                    insertCommand.Parameters.AddWithValue("@Value19", objencordencompra.Serie);
                    insertCommand.Parameters.AddWithValue("@Value20", objencordencompra.Numero);


                    //await insertCommand.ExecuteNonQueryAsync();

                    // Ejecutar el comando y obtener el ID de la fila insertada
                    var IDOrdenCompra = Convert.ToInt32(await insertCommand.ExecuteScalarAsync());

                    // Devolver el ID de la requisición insertada
                    return IDOrdenCompra;
                }


            }

        }

        public async Task ModificarAsync(encordencompra objencordencompra)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE encordencompra SET Fecha = @Value2, FechaRequiere = @Value3, IDProveedor = @Value4, IDFormaPago = @Value5,IDMoneda = @Value6,Observacion = @Value7,Subtotal = @Value8,IVA = @Value9,Total = @Value10,IDMetodoPago = @Value11,IDCondicionesPago = @Value12,Status = @Value13,UserID = @Value14,TipoCambio = @Value15,IDUsoCFDI = @Value16,Entregaren = @Value17,Ticket = @Value18 WHERE IDOrdenCompra = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objencordencompra.IDOrdenCompra);
                        updateCommand.Parameters.AddWithValue("@Value2", objencordencompra.Fecha);
                        updateCommand.Parameters.AddWithValue("@Value3", objencordencompra.FechaRequiere);
                        updateCommand.Parameters.AddWithValue("@Value4", objencordencompra.IDProveedor);
                        updateCommand.Parameters.AddWithValue("@Value5", objencordencompra.IDFormaPago);
                        updateCommand.Parameters.AddWithValue("@Value6", objencordencompra.IDMoneda);
                        updateCommand.Parameters.AddWithValue("@Value7", objencordencompra.Observacion);
                        updateCommand.Parameters.AddWithValue("@Value8", objencordencompra.Subtotal);
                        updateCommand.Parameters.AddWithValue("@Value9", objencordencompra.IVA);
                        updateCommand.Parameters.AddWithValue("@Value10", objencordencompra.Total);
                        updateCommand.Parameters.AddWithValue("@Value11", objencordencompra.IDMetodoPago);
                        updateCommand.Parameters.AddWithValue("@Value12", objencordencompra.IDCondicionesPago);
                        updateCommand.Parameters.AddWithValue("@Value13", objencordencompra.Status);
                        updateCommand.Parameters.AddWithValue("@Value14", objencordencompra.UserID);
                        updateCommand.Parameters.AddWithValue("@Value15", objencordencompra.TipoCambio);
                        updateCommand.Parameters.AddWithValue("@Value16", objencordencompra.IDUsoCFDI);
                        updateCommand.Parameters.AddWithValue("@Value17", objencordencompra.Entregaren);
                        updateCommand.Parameters.AddWithValue("@Value18", objencordencompra.Ticket);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<encordencompra> ObtenerDetalleAsync(int idencordencompra)
        {
            encordencompra encordencompraDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encordencompra WHERE IDOrdenCompra = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idencordencompra);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                encordencompraDetalle = new encordencompra

                                {
                                    IDOrdenCompra = (int)reader["IDOrdenCompra"],
                                    Serie = (string)reader["Serie"],
                                    Numero = (int)reader["Numero"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    Observacion = (string)reader["Observacion"],

                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),

                                  

                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Status = (string)reader["Status"],
                                    UserID = (string)reader["UserID"],

                                    TipoCambio = reader.GetDecimal(reader.GetOrdinal("TipoCambio")),

                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Entregaren = (string)reader["Entregaren"],
                                    Ticket = (string)reader["Ticket"]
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

            return encordencompraDetalle;
        }

        public async Task CancelarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                
                    string updateQuery = "UPDATE encordencompra SET Status = @Status WHERE IDOrdenCompra = @IDOrdenCompra";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Status", "Cancelado"); // Cambia este valor según el campo que tengas
                        updateCommand.Parameters.AddWithValue("@IDOrdenCompra", id);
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



        public async Task<IEnumerable<Vencordencompra>> ObtenerListadoV()
        {
            List<Vencordencompra> listado = new List<Vencordencompra>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencordencompra order by numero desc"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Vencordencompra objEncrequisicion = new Vencordencompra

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDOrdenCompra = (int)reader["idordenCompra"],
                                    Serie = (string)reader["Serie"],
                                    Numero = (int)reader["Numero"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    Proveedor = (string)reader["Proveedor"],
                                    FormaPago = (string)reader["FormaPago"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),
                                    MetodoPago = (string)reader["MetodoPago"],
                                    CondicionesPago = (string)reader["CondicionesPago"],
                                    Status = (string)reader["Status"],
                                    Usuario = (string)reader["Usuario"],
                                    TipoCambio = reader.GetDecimal(reader.GetOrdinal("TipoCambio")),
                                    UsoCFDI = (string)reader["UsoCFDI"],
                                    Entregaren = (string)reader["entregaren"],
                                    Ticket = (string)reader["ticket"]

                                };

                                listado.Add(objEncrequisicion);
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

        public async Task<encordencompra> ObtenerDetalle(int id)
        {
            encordencompra encrequi = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encordencompra WHERE IDOrdenCompra = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                encrequi = new encordencompra

                                {
                                    IDOrdenCompra = (int)reader["IDOrdenCompra"],
                                    Serie = (string)reader["Serie"],
                                    Numero = (int)reader["Numero"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    IDProveedor = (int)reader["IDProveedor"],
                                    IDFormaPago = (int)reader["IDFormaPago"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total= reader.GetDecimal(reader.GetOrdinal("Total")),
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Status = (string)reader["Status"],
                                    UserID = (string)reader["UserID"],
                                    TipoCambio = reader.GetDecimal(reader.GetOrdinal("TipoCambio")),
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    Entregaren = (string)reader["Entregaren"],
                                    Ticket = (string)reader["Ticket"]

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



        public async Task<Vencordencompra> VObtenerDetalle(int id)
        {
            Vencordencompra encrequi = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencordencompra WHERE idordenCompra = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                encrequi = new Vencordencompra

                                {
                                    IDOrdenCompra = (int)reader["idordenCompra"],
                                    Serie = (string)reader["Serie"],
                                    Numero = (int)reader["Numero"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    Proveedor = (string)reader["Proveedor"],
                                    FormaPago = (string)reader["FormaPago"],                                
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
                                    MetodoPago = (string)reader["MetodoPago"],
                                    CondicionesPago = (string)reader["CondicionesPago"],
                                    Status = (string)reader["Status"],
                                    Usuario = (string)reader["Usuario"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
                                    UsoCFDI = (string)reader["UsoCFDI"],
                                    Entregaren = (string)reader["entregaren"],
                                    Ticket = (string)reader["ticket"]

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




        public async Task<IEnumerable<vdetordencompra>> VObtenerDetalleAsync(int id)
        {
            List<vdetordencompra> listado = new List<vdetordencompra>();


            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {   
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vdetordencompra WHERE IDORDENCOMPRA =" + id;
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                vdetordencompra objCarritoC = new vdetordencompra

                                {
                                    IDDetOrdencompra = (int)reader["IDDetOrdencompra"],
                                    IDOrdencompra = (int)reader["IDOrdencompra"],
                                    Concepto = (string)reader["Concepto"],
                                    Cantidad = reader.GetDecimal(reader.GetOrdinal("cantidad")),
                                    Costo = reader.GetDecimal(reader.GetOrdinal("Costo")),
                                    CantidadPedida = reader.GetDecimal(reader.GetOrdinal("cantidadpedida")),
                                    Descuento = reader.GetDecimal(reader.GetOrdinal("descuento")),
                                    Importe = reader.GetDecimal(reader.GetOrdinal("importe")),
                                    IVA = (bool)reader["iva"],
                                    ImporteIVA = reader.GetDecimal(reader.GetOrdinal("importeiva")),
                                    ImporteTotal = reader.GetDecimal(reader.GetOrdinal("importetotal")),
                                    Nota = (string)reader["nota"],
                                    
                                    Suministro = reader.GetDecimal(reader.GetOrdinal("suministro")),
                                    Status = (string)reader["status"]
                                   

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




        public async Task<CarritoRequi> VObtenerDetalles(int id)
        {
            CarritoRequi encrequi = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritorequi WHERE IDCarrito = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                encrequi = new CarritoRequi

                                {
                                    IDCarrito = (int)reader["IDCarrito"],
                                    IDRequisicion = (int)reader["IDRequisicion"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Importe = (decimal)reader["Importe"],
                                    Nota = (string)reader["Nota"],
                                    Usuario = (string)reader["Usuario"],
                                    IDDetExterna = (int)reader["IDDetExterna"]
                                    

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


        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM encordencompra WHERE IDCarrito = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", id);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{id}' no existe.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Error al eliminar el sector: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al eliminar el sector: {ex.Message}");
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
                    string updateEncOrdenQuery = "UPDATE encordencompra SET Status = 'Autorizado' WHERE IDOrdenCompra = @IDOrdenCompra";
                    using (var updateEncOrdenCommand = new MySqlCommand(updateEncOrdenQuery, connection))
                    {
                        updateEncOrdenCommand.Parameters.AddWithValue("@IDOrdenCompra", id);
                        await updateEncOrdenCommand.ExecuteNonQueryAsync();
                    }

                    // Actualiza el estado de los detalles de la orden
                    string updateDetOrdenQuery = "UPDATE detordencompra SET Status = 'Autorizado' WHERE IDOrdenCompra = @IDOrdenCompra"; // Asegúrate de que esto coincida con la clave foránea
                    using (var updateDetOrdenCommand = new MySqlCommand(updateDetOrdenQuery, connection))
                    {
                        updateDetOrdenCommand.Parameters.AddWithValue("@IDOrdenCompra", id);
                        await updateDetOrdenCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al autorizar la orden de compra: {ex.Message}");
            }
        }



        public async Task<encordencompra> ObtenerOrdenPorIdAsync(int id)
        {
            encordencompra orden = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encordencompra WHERE IDOrdenCompra = @IDOrdenCompra";
                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDOrdenCompra", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                orden = new encordencompra
                                {
                                    IDOrdenCompra = (int)reader["IDOrdenCompra"]
                                    // Mapea las demás propiedades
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







        public async Task<MemoryStream> GenerarCatalogoExcelAsync(IEnumerable<Vencordencompra> encordencompra, string nombreEmpresa)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Catalogo Orden de Compra");
                    string fechaActual = DateTime.UtcNow.ToString("dd-MM-yyyy");

                    // Establecer el título
                    worksheet.Cells["A1:R1"].Merge = true;
                    worksheet.Cells["A1"].Value = "Listado Orden de Compra";
                    worksheet.Cells["A1"].Style.Font.Bold = true;
                    worksheet.Cells["A1"].Style.Font.Size = 14;
                    worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A1"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells["A1"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer la fecha
                    worksheet.Cells["A2:R2"].Merge = true;
                    worksheet.Cells["A2"].Value = fechaActual;
                    worksheet.Cells["A2"].Style.Font.Bold = true;
                    worksheet.Cells["A2"].Style.Font.Size = 10;
                    worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A2"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A2"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Establecer el nombre de la organización
                    worksheet.Cells["A3:R3"].Merge = true;
                    worksheet.Cells["A3"].Value = nombreEmpresa;
                    worksheet.Cells["A3"].Style.Font.Bold = true;
                    worksheet.Cells["A3"].Style.Font.Size = 10;
                    worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells["A3"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells["A3"].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    // Encabezados de columnas
                    worksheet.Cells[5, 1].Value = "Fecha";
                    worksheet.Cells[5, 2].Value = "FechaRequiere";
                    worksheet.Cells[5, 3].Value = "Proveedor";
                    worksheet.Cells[5, 4].Value = "FormaPago";
                    worksheet.Cells[5, 5].Value = "Observacion";
                    worksheet.Cells[5, 6].Value = "Subtotal";
                    worksheet.Cells[5, 7].Value = "IVA";
                    worksheet.Cells[5, 8].Value = "Total";
                    worksheet.Cells[5, 9].Value = "MetodoPago";
                    worksheet.Cells[5, 10].Value = "CondicionesPago";
                    worksheet.Cells[5, 11].Value = "Serie";
                    worksheet.Cells[5, 12].Value = "Numero";
                    worksheet.Cells[5, 13].Value = "Status";
                    worksheet.Cells[5, 14].Value = "Usuario";
                    worksheet.Cells[5, 15].Value = "TipoCambio";
                    worksheet.Cells[5, 16].Value = "UsoCFDI";
                    worksheet.Cells[5, 17].Value = "Entregaren";
                    worksheet.Cells[5, 18].Value = "Ticket";


                    // Establecer estilo para el encabezado
                    using (var range = worksheet.Cells["A5:R5"])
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
                    foreach (var orden in encordencompra)
                    {
                        worksheet.Cells[row, 1].Value = orden.Fecha.ToString("yyyy-MM-dd"); ;
                        worksheet.Cells[row, 2].Value = orden.FechaRequiere.ToString("yyyy-MM-dd"); ;
                        worksheet.Cells[row, 3].Value = orden.Proveedor;
                        worksheet.Cells[row, 4].Value = orden.FormaPago;
                        worksheet.Cells[row, 5].Value = orden.Observacion;
                        worksheet.Cells[row, 6].Value = orden.Subtotal;
                        worksheet.Cells[row, 7].Value = orden.IVA;
                        worksheet.Cells[row, 8].Value = orden.Total;
                        worksheet.Cells[row, 9].Value = orden.MetodoPago;
                        worksheet.Cells[row, 10].Value = orden.CondicionesPago;
                        worksheet.Cells[row, 11].Value = orden.Serie;
                        worksheet.Cells[row, 12].Value = orden.Numero;
                        worksheet.Cells[row, 13].Value = orden.Status;
                        worksheet.Cells[row, 14].Value = orden.Usuario;
                        worksheet.Cells[row, 15].Value = orden.TipoCambio;
                        worksheet.Cells[row, 16].Value = orden.UsoCFDI;
                        worksheet.Cells[row, 17].Value = orden.Entregaren;
                        worksheet.Cells[row, 18].Value = orden.Ticket;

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
                throw new Exception("Error al generar el catálogo de Orden Compra en Excel", ex);
            }
        }



        public async Task<List<Vencordencompra>> ObtenerListadovfechas(DateTime fechainicio, DateTime fechafinal)
        {

            List<Vencordencompra> listado = new List<Vencordencompra>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencordencompra WHERE fecha >= @fechainicio AND fecha < DATE_ADD(@fechafinal, INTERVAL 1 DAY) ORDER BY fecha, idordenCompra";


                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Vencordencompra compra = new Vencordencompra
                                {
                                    IDOrdenCompra = (int)reader["idordenCompra"],
                                    Serie = (string)reader["Serie"],
                                    Numero = (int)reader["Numero"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    Proveedor = (string)reader["Proveedor"],
                                    FormaPago = (string)reader["FormaPago"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),
                                    MetodoPago = (string)reader["MetodoPago"],
                                    CondicionesPago = (string)reader["CondicionesPago"],
                                    Status = (string)reader["Status"],
                                    Usuario = (string)reader["Usuario"],
                                    TipoCambio = reader.GetDecimal(reader.GetOrdinal("tipocambio")),
                                    UsoCFDI = (string)reader["UsoCFDI"],
                                    Entregaren = (string)reader["entregaren"],
                                    Ticket = (string)reader["ticket"]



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





        public async Task<List<Vencordencompra>> ObtenerListadovfechasyestado(DateTime fechainicio, DateTime fechafinal, string estado)
        {

            List<Vencordencompra> listado = new List<Vencordencompra>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vencordencompra where fecha>=@fechainicio and fecha<=@fechafinal and Status=@Estado order by fecha, idordenCompra";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@fechainicio", fechainicio);
                        selectCommand.Parameters.AddWithValue("@fechafinal", fechafinal);
                        selectCommand.Parameters.AddWithValue("@Estado", estado);
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Vencordencompra solicitud = new Vencordencompra
                                {
                                    IDOrdenCompra = (int)reader["idordenCompra"],
                                    Serie = (string)reader["Serie"],
                                    Numero = (int)reader["Numero"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    FechaRequiere = (DateTime)reader["FechaRequiere"],
                                    Proveedor = (string)reader["Proveedor"],
                                    FormaPago = (string)reader["FormaPago"],
                                    Observacion = (string)reader["Observacion"],
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),
                                    MetodoPago = (string)reader["MetodoPago"],
                                    CondicionesPago = (string)reader["CondicionesPago"],
                                    Status = (string)reader["Status"],
                                    Usuario = (string)reader["Usuario"],
                                    TipoCambio = reader.GetDecimal(reader.GetOrdinal("tipocambio")),
                                    UsoCFDI = (string)reader["UsoCFDI"],
                                    Entregaren = (string)reader["entregaren"],
                                    Ticket = (string)reader["ticket"]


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

                    string selectQuery = "SELECT valorcadmes(fecha) as mes, year(fecha) as periodo,count(IDOrdenCompra) as cuantos FROM encordencompra group by  year(fecha) desc, month(fecha) asc limit 12";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                graficasolicitudes solicitud = new graficasolicitudes
                                {

                                    mes = reader["mes"] + " " + (int)reader["periodo"] as string,

                                    cuantos = (Int64)reader["cuantos"]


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



