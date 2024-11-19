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

    public interface IRepositorioDetrecepcion
    {
        Task CrearAsync(detrecepcion objAlgoritmos);
        Task<IEnumerable<detrecepcion>> ObtenerListado(int id);

        Task<detrecepcion> ObtenerDetalleAsync(int id);
        Task CancelarAsync(int id);


    }

    public class RepositorioDetrecepcion : IRepositorioDetrecepcion
    {
        private readonly string connectionString;

        public RepositorioDetrecepcion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<detrecepcion>> ObtenerListado(int id)
        {
            List<detrecepcion> listado = new List<detrecepcion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detrecepcion where IDDetRecepcion=" + id; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                detrecepcion objAlgoritmos = new detrecepcion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDDetRecepcion = (int)reader["IDDetRecepcion"],
                                    IDRecepcion = (int)reader["IDRecepcion"],
                                    IDExterna = (int)reader["IDExterna"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    CantidadPedida = (decimal)reader["CantidadPedida"],
                                    Descuento = (decimal)reader["Descuento"],
                                    Importe = (decimal)reader["Importe"],
                                    IVA = (bool)reader["IVA"],
                                    ImporteIva = (decimal)reader["ImporteIva"],
                                    ImporteTotal = (decimal)reader["ImporteTotal"],
                                    Nota = (string)reader["Nota"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Suministro = (decimal)reader["Suministro"],
                                    Status = (string)reader["Status"],
                                    IDDetExterna = (int)reader["IDDetExterna"],
                                    Lote = (string)reader["Lote"]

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

        public async Task CrearAsync(detrecepcion objAlgoritmos)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO detrecepcion ( IDRecepcion, IDExterna, IDConcepto, " +
                    "Cantidad,Costo,CantidadPedida,Descuento,Importe,IVA,ImporteIva,ImporteTotal,Nota,IDAlmacen,Suministro,Status,IDDetExterna,Lote) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14,@Value15,@Value16,@Value17,@Value18)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objAlgoritmos.IDRecepcion);
                    insertCommand.Parameters.AddWithValue("@Value3", objAlgoritmos.IDExterna);
                    insertCommand.Parameters.AddWithValue("@Value4", objAlgoritmos.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value5", objAlgoritmos.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value6", objAlgoritmos.Costo);
                    insertCommand.Parameters.AddWithValue("@Value7", objAlgoritmos.CantidadPedida);
                    insertCommand.Parameters.AddWithValue("@Value8", objAlgoritmos.Descuento);
                    insertCommand.Parameters.AddWithValue("@Value9", objAlgoritmos.Importe);
                    insertCommand.Parameters.AddWithValue("@Value10", objAlgoritmos.IVA);
                    insertCommand.Parameters.AddWithValue("@Value11", objAlgoritmos.ImporteIva);
                    insertCommand.Parameters.AddWithValue("@Value12", objAlgoritmos.ImporteTotal);
                    insertCommand.Parameters.AddWithValue("@Value13", objAlgoritmos.Nota);
                    insertCommand.Parameters.AddWithValue("@Value14", objAlgoritmos.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value15", objAlgoritmos.Suministro);
                    insertCommand.Parameters.AddWithValue("@Value16", objAlgoritmos.Status);
                    insertCommand.Parameters.AddWithValue("@Value17", objAlgoritmos.IDDetExterna);
                    insertCommand.Parameters.AddWithValue("@Value18", objAlgoritmos.Lote);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

      

        public async Task<detrecepcion> ObtenerDetalleAsync(int id)
        {
            detrecepcion Detalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detrecepcion WHERE IDDetRecepcion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Detalle = new detrecepcion

                                {
                                    IDDetRecepcion = (int)reader["IDDetRecepcion"],
                                    IDRecepcion = (int)reader["IDRecepcion"],
                                    IDExterna = (int)reader["IDExterna"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    CantidadPedida = (decimal)reader["CantidadPedida"],
                                    Descuento = (decimal)reader["Descuento"],
                                    Importe = (decimal)reader["Importe"],
                                    IVA = (bool)reader["IVA"],
                                    ImporteIva = (decimal)reader["ImporteIva"],
                                    ImporteTotal = (decimal)reader["ImporteTotal"],
                                    Nota = (string)reader["Nota"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Suministro = (decimal)reader["Suministro"],
                                    Status = (string)reader["Status"],
                                    IDDetExterna = (int)reader["IDDetExterna"],
                                    Lote = (string)reader["Lote"]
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


                    string updateQuery = "UPDATE detrecepcion SET Status = @Status WHERE IDDetRecepcion = @IDDetRecepcion";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Status", "Cancelado"); // Cambia este valor según el campo que tengas
                        updateCommand.Parameters.AddWithValue("@IDDetRecepcion", id);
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



