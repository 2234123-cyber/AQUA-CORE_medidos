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

    public interface IRepositorioencordencompra
    {
        Task<int> CrearAsync(encordencompra objencordencompra);
        Task<IEnumerable<encordencompra>> ObtenerListado();
        Task<IEnumerable<Vencordencompra>> ObtenerListadoV();
        Task ModificarAsync(encordencompra objencordencompra);
        Task<encordencompra> ObtenerDetalleAsync(int idencordencompra);

        Task<encordencompra> ObtenerDetalle(int id);
        Task<Vencordencompra> VObtenerDetalle(int id);

        Task<IEnumerable<vdetordencompra>> VObtenerDetalleAsync(int id);

        Task CancelarAsync(string id);

      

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
                                    Subtotal = (int)reader["Subtotal"],
                                    IVA = (int)reader["IVA"],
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
<<<<<<< HEAD
                                    Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                                    IVA = reader.GetDecimal(reader.GetOrdinal("IVA")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("Total")),
=======
                                    Subtotal = (decimal)reader["Subtotal"],
                                    IVA = (decimal)reader["IVA"],
                                    Total = (decimal)reader["Total"],
>>>>>>> f31faee94c65af111a73c58c747d6ff76e3584b1
                                    IDMetodoPago = (int)reader["IDMetodoPago"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    Status = (string)reader["Status"],
                                    UserID = (string)reader["UserID"],
<<<<<<< HEAD
                                    TipoCambio = reader.GetDecimal(reader.GetOrdinal("TipoCambio")),
=======
                                    TipoCambio = (decimal)reader["TipoCambio"],
>>>>>>> f31faee94c65af111a73c58c747d6ff76e3584b1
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

        public async Task CancelarAsync(string id)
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


    }

}



