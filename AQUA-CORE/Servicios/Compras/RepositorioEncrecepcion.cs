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

    public interface IRepositorioEncrecepcion
    {
        Task CrearAsync(encrecepcion objAlgoritmos);
        Task<IEnumerable<encrecepcion>> ObtenerListado();

        Task<encrecepcion> ObtenerDetalleAsync(string idAlgoritmos);
        Task CancelarAsync(int id);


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
                                    Usuario = (int)reader["Usuario"],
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

        public async Task CrearAsync(encrecepcion objAlgoritmos)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO encrecepcion ( Fecha, Observacion, Usuario, " +
                    "DocumentoFactura,Subtotal,IVA,Total,IDProveedor,IDMetodoPago,IDMetodoPago,IDFormaPago,Nota,IDAlmacen,Suministro,Status,IDDetExterna,Lote) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objAlgoritmos.Fecha);
                    insertCommand.Parameters.AddWithValue("@Value3", objAlgoritmos.Observacion);
                    insertCommand.Parameters.AddWithValue("@Value4", objAlgoritmos.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value5", objAlgoritmos.DocumentoFactura);
                    insertCommand.Parameters.AddWithValue("@Value6", objAlgoritmos.Subtotal);
                    insertCommand.Parameters.AddWithValue("@Value7", objAlgoritmos.IVA);
                    insertCommand.Parameters.AddWithValue("@Value8", objAlgoritmos.Total);
                    insertCommand.Parameters.AddWithValue("@Value9", objAlgoritmos.IDProveedor);
                    insertCommand.Parameters.AddWithValue("@Value10", objAlgoritmos.IDMetodoPago);
                    insertCommand.Parameters.AddWithValue("@Value11", objAlgoritmos.IDFormaPago);
                    insertCommand.Parameters.AddWithValue("@Value12", objAlgoritmos.IDCondicionesPago);
                    insertCommand.Parameters.AddWithValue("@Value13", objAlgoritmos.IDUsoCFDI);
                    insertCommand.Parameters.AddWithValue("@Value14", objAlgoritmos.Status);
                
                  
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }



        public async Task<encrecepcion> ObtenerDetalleAsync(string idAlgoritmo)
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
                        selectCommand.Parameters.AddWithValue("@Value1", idAlgoritmo);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Detalle = new encrecepcion

                                {
                                    IDRecepcion = (int)reader["IDRecepcion"],
                                    Fecha = (DateTime)reader["Fecha"],
                                    Observacion = (string)reader["Observacion"],
                                    Usuario = (int)reader["Usuario"],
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

    }

}



