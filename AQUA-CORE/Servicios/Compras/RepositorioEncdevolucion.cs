using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{

    public interface IRepositorioEncdevolucion
    {
        Task CrearAsync(encdevolucion objDevolucion);
        Task<IEnumerable<encdevolucion>> ObtenerListado();

        Task<encdevolucion> ObtenerDetalleAsync(int id);
        Task CancelarAsync(int id);


    }

    public class RepositorioEncdevolucion : IRepositorioEncdevolucion
    {
        private readonly string connectionString;

        public RepositorioEncdevolucion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<encdevolucion>> ObtenerListado()
        {
            List<encdevolucion> listado = new List<encdevolucion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encdevolucion"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                encdevolucion objDevolucion = new encdevolucion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDDevolucion = (int)reader["IDDevolucion"],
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
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
                                    Status = (string)reader["Status"]

                                };

                                listado.Add(objDevolucion);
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

        public async Task CrearAsync(encdevolucion objDevolucion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO encdevolucion ( Fecha, Observacion, Usuario, " +
                    "DocumentoFactura,Subtotal,IVA,Total,IDProveedor,IDMetodoPago,IDFormaPago,IDMoneda,IDCondicionesPago,IDAlmacen,IDUsoCFDI,TipoCambio,Status) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14,@Value15,@Value16,@Value17)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objDevolucion.Fecha);
                    insertCommand.Parameters.AddWithValue("@Value3", objDevolucion.Observacion);
                    insertCommand.Parameters.AddWithValue("@Value4", objDevolucion.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value5", objDevolucion.DocumentoFactura);
                    insertCommand.Parameters.AddWithValue("@Value6", objDevolucion.Subtotal);
                    insertCommand.Parameters.AddWithValue("@Value7", objDevolucion.IVA);
                    insertCommand.Parameters.AddWithValue("@Value8", objDevolucion.Total);
                    insertCommand.Parameters.AddWithValue("@Value9", objDevolucion.IDProveedor);
                    insertCommand.Parameters.AddWithValue("@Value10", objDevolucion.IDMetodoPago);
                    insertCommand.Parameters.AddWithValue("@Value11", objDevolucion.IDFormaPago);
                    insertCommand.Parameters.AddWithValue("@Value12", objDevolucion.IDMoneda);
                    insertCommand.Parameters.AddWithValue("@Value13", objDevolucion.IDCondicionesPago);
                    insertCommand.Parameters.AddWithValue("@Value14", objDevolucion.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value15", objDevolucion.IDUsoCFDI);
                    insertCommand.Parameters.AddWithValue("@Value16", objDevolucion.TipoCambio);
                    insertCommand.Parameters.AddWithValue("@Value17", objDevolucion.Status);


                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }



        public async Task<encdevolucion> ObtenerDetalleAsync(int id)
        {
            encdevolucion Detalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM encdevolucion WHERE IDDevolucion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Detalle = new encdevolucion

                                {
                                    IDDevolucion = (int)reader["IDDevolucion"],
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
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDCondicionesPago = (int)reader["IDCondicionesPago"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    IDUsoCFDI = (int)reader["IDUsoCFDI"],
                                    TipoCambio = (decimal)reader["TipoCambio"],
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

            return Detalle;
        }



        public async Task CancelarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();


                    string updateQuery = "UPDATE encdevolucion SET Status = @Status WHERE IDDevolucion = @IDDevolucion";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Status", "Cancelado"); // Cambia este valor según el campo que tengas
                        updateCommand.Parameters.AddWithValue("@IDDevolucion", id);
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

    }

}



