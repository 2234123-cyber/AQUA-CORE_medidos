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

    public interface IRepositorioDetdevo
    {
        Task CrearAsync(detdevolucion objdetdevolucion);
        Task<IEnumerable<detdevolucion>> ObtenerListado(int id);

        Task<detdevolucion> ObtenerDetalleAsync(int id);
        Task CancelarAsync(int id);


    }

    public class RepositorioDetdevo : IRepositorioDetdevo
    {

        private readonly string connectionString;

        public RepositorioDetdevo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<detdevolucion>> ObtenerListado(int id)
        {
            List<detdevolucion> listado = new List<detdevolucion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detdevolucion where iddevolucion=" + id; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                detdevolucion objdetdevolucion = new detdevolucion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDDetDevolucion = (int)reader["IDDetDevolucion"],
                                    IDDevolucion = (int)reader["IDDevolucion"],
                                    IDRecepcion = (int)reader["IDRecepcion"],
                                    IDDetRecepcion = (int)reader["IDDetRecepcion"],                                   
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],                              
                                    Importe = (decimal)reader["Importe"],
                                    ImporteIva = (decimal)reader["ImporteIva"],
                                    ImporteTotal = (decimal)reader["ImporteTotal"],
                                    Nota = (string)reader["Nota"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Lote = (string)reader["Lote"],
                                    Status = (string)reader["Status"]

                                };

                                listado.Add(objdetdevolucion);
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

        public async Task CrearAsync(detdevolucion objdetdevolucion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO detdevolucion (IDDevolucion, IDRecepcion, IDDetRecepcion, IDConcepto, " +
                    "Cantidad,Costo,Importe,ImporteIva,ImporteTotal,Nota,IDAlmacen,Lote,Status) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objdetdevolucion.IDDevolucion);
                    insertCommand.Parameters.AddWithValue("@Value3", objdetdevolucion.IDRecepcion);
                    insertCommand.Parameters.AddWithValue("@Value4", objdetdevolucion.IDDetRecepcion);
                    insertCommand.Parameters.AddWithValue("@Value5", objdetdevolucion.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value6", objdetdevolucion.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value7", objdetdevolucion.Costo);
                    insertCommand.Parameters.AddWithValue("@Value8", objdetdevolucion.Importe);
                    insertCommand.Parameters.AddWithValue("@Value9", objdetdevolucion.ImporteIva);
                    insertCommand.Parameters.AddWithValue("@Value10", objdetdevolucion.ImporteTotal);
                    insertCommand.Parameters.AddWithValue("@Value11", objdetdevolucion.Nota);
                    insertCommand.Parameters.AddWithValue("@Value12", objdetdevolucion.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value13", objdetdevolucion.Lote);
                    insertCommand.Parameters.AddWithValue("@Value14", objdetdevolucion.Status);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }



        public async Task<detdevolucion> ObtenerDetalleAsync(int id)
        {
            detdevolucion Detalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detdevolucion WHERE IDDetDevolucion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Detalle = new detdevolucion

                                {
                                    IDDetDevolucion = (int)reader["IDDetDevolucion"],
                                    IDDevolucion = (int)reader["IDDevolucion"],
                                    IDRecepcion = (int)reader["IDRecepcion"],
                                    IDDetRecepcion = (int)reader["IDDetRecepcion"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Importe = (decimal)reader["Importe"],
                                    ImporteIva = (decimal)reader["ImporteIva"],
                                    ImporteTotal = (decimal)reader["ImporteTotal"],
                                    Nota = (string)reader["Nota"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Lote = (string)reader["Lote"],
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


                    string updateQuery = "UPDATE detdevolucion SET Status = @Status WHERE IDDetDevolucion = @IDDetDevolucion";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Status", "Cancelado"); // Cambia este valor según el campo que tengas
                        updateCommand.Parameters.AddWithValue("@IDDetDevolucion", id);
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
