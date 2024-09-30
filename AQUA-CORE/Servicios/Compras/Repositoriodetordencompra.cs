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

    public interface IRepositoriodetordencompra
    {
        Task<int> CrearAsync(detordencompra objencordencompra);
        //Task CrearAsync(detordencompra objdetordencompra);
        Task<IEnumerable<detordencompra>> ObtenerListado(int id);
        
        Task ModificarAsync(detordencompra objdetordencompra);
        Task<detordencompra> ObtenerDetalleAsync(string iddetordencompra);
        Task EliminarAsync(string id);

       

    }

    public class Repositoriodetordencompra : IRepositoriodetordencompra
    {
        private readonly string connectionString;

        public Repositoriodetordencompra(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<detordencompra>> ObtenerListado(int id)
        {
            List<detordencompra> listado = new List<detordencompra>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detordencompra where idordencompra="+ id; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                detordencompra objdetordencompra = new detordencompra

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDDetOrdenCompra = (int)reader["IDDetOrdenCompra"],
                                    IDOrdenCompra = (int)reader["IDOrdenCompra"],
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
                                    Suministro = (decimal)reader["Suministro"],
                                    Status = (string)reader["Status"],
                                    IDDetExterna = (int)reader["IDDetExterna"],
                                    IDAlmacen = (int)reader["IDAlmacen"]

                                };

                                listado.Add(objdetordencompra);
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

        public async Task<int> CrearAsync(detordencompra objdetordencompra)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO detordencompra ( IDOrdenCompra, IDConcepto, Cantidad, Costo,CantidadPedida,Descuento,Importe,IVA,ImporteIva,ImporteTotal,Nota,Suministro,Status,IDDetExterna,IDAlmacen) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14,@Value15,@Value16)" +
                    "   SELECT LAST_INSERT_ID();"
                    ;
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                   
                    insertCommand.Parameters.AddWithValue("@Value2", objdetordencompra.IDOrdenCompra);
                    insertCommand.Parameters.AddWithValue("@Value3", objdetordencompra.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value4", objdetordencompra.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value5", objdetordencompra.Costo);
                    insertCommand.Parameters.AddWithValue("@Value6", objdetordencompra.CantidadPedida);
                    insertCommand.Parameters.AddWithValue("@Value7", objdetordencompra.Descuento);
                    insertCommand.Parameters.AddWithValue("@Value8", objdetordencompra.Importe);
                    insertCommand.Parameters.AddWithValue("@Value9", objdetordencompra.IVA);
                    insertCommand.Parameters.AddWithValue("@Value10", objdetordencompra.ImporteIva);
                    insertCommand.Parameters.AddWithValue("@Value11", objdetordencompra.ImporteTotal);
                    insertCommand.Parameters.AddWithValue("@Value12", objdetordencompra.Nota);               
                    insertCommand.Parameters.AddWithValue("@Value13", objdetordencompra.Suministro);
                    insertCommand.Parameters.AddWithValue("@Value14", objdetordencompra.Status);
                    insertCommand.Parameters.AddWithValue("@Value15", objdetordencompra.IDDetExterna);
                    insertCommand.Parameters.AddWithValue("@Value16", objdetordencompra.IDAlmacen);

                    //await insertCommand.ExecuteNonQueryAsync();
                    var IDDetOrdenCompra = Convert.ToInt32(await insertCommand.ExecuteScalarAsync());
                    return IDDetOrdenCompra;

                }


            }

        }

        public async Task ModificarAsync(detordencompra objdetordencompra)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE detordencompra SET IDOrdenCompra = @Value2, IDConcepto = @Value3, Cantidad = @Value4, Costo = @Value5, CantidadPedida = @Value6,  Descuento = @Value7, Importe = @Value8, IVA = @Value9, ImporteIva = @Value10, ImporteTotal = @Value11, Nota = @Value12, Suministro = @Value13, Status = @Value14, IDDetExterna = @Value15,IDAlmacen = @Value16 WHERE IDDetOrdenCompra = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objdetordencompra.IDDetOrdenCompra);
                        updateCommand.Parameters.AddWithValue("@Value2", objdetordencompra.IDOrdenCompra);
                        updateCommand.Parameters.AddWithValue("@Value3", objdetordencompra.IDConcepto);
                        updateCommand.Parameters.AddWithValue("@Value4", objdetordencompra.Cantidad);
                        updateCommand.Parameters.AddWithValue("@Value5", objdetordencompra.Costo);
                        updateCommand.Parameters.AddWithValue("@Value6", objdetordencompra.CantidadPedida);
                        updateCommand.Parameters.AddWithValue("@Value7", objdetordencompra.Descuento);
                        updateCommand.Parameters.AddWithValue("@Value8", objdetordencompra.Importe);
                        updateCommand.Parameters.AddWithValue("@Value9", objdetordencompra.IVA);
                        updateCommand.Parameters.AddWithValue("@Value10", objdetordencompra.ImporteIva);
                        updateCommand.Parameters.AddWithValue("@Value11", objdetordencompra.ImporteTotal);
                        updateCommand.Parameters.AddWithValue("@Value12", objdetordencompra.Nota);
                        updateCommand.Parameters.AddWithValue("@Value13", objdetordencompra.Suministro);
                        updateCommand.Parameters.AddWithValue("@Value14", objdetordencompra.Status);
                        updateCommand.Parameters.AddWithValue("@Value15", objdetordencompra.IDDetExterna);
                        updateCommand.Parameters.AddWithValue("@Value16", objdetordencompra.IDAlmacen);


                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<detordencompra> ObtenerDetalleAsync(string iddetordencompra)
        {
            detordencompra detordencompraDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detordencompra WHERE IDDetOrdenCompra = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", iddetordencompra);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                detordencompraDetalle = new detordencompra

                                {
                                    IDDetOrdenCompra = (int)reader["IDDetOrdenCompra"],
                                    IDOrdenCompra = (int)reader["IDOrdenCompra"],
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
                                    Suministro = (decimal)reader["Suministro"],
                                    Status = (string)reader["Status"],
                                    IDDetExterna = (int)reader["IDDetExterna"],
                                    IDAlmacen = (int)reader["IDAlmacen"]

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

            return detordencompraDetalle;
        }

        public async Task EliminarAsync(string id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM algoritmos WHERE IDDetOrdenCompra = @Value1";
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






    }

}



