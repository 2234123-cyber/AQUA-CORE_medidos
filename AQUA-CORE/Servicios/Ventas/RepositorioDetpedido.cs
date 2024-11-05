using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;


namespace AQUA_CORE.Servicios
{

    public interface IRepositorioDetpedido
    {
        Task CrearAsync(Detpedido objDetpedido);
        Task<IEnumerable<Detpedido>> ObtenerListado(int id);
        Task<Detpedido> ObtenerDetalleAsync(int id);
        Task ModificarAsync(Detpedido objDetpedido);
        //Task<Detrequisicion> ObtenerDetalleAsync();
        Task EliminarAsync(string id);


    }

    public class RepositorioDetpedido : IRepositorioDetpedido
    {
        private readonly string connectionString;

        public RepositorioDetpedido(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Detpedido>> ObtenerListado(int id)
        {
            List<Detpedido> listado = new List<Detpedido>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detpedido WHERE iddetpedidos=" + id; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Detpedido objDetrequisicion = new Detpedido

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDDetPedidos = (int)reader["iddetpedidos"],
                                    IDPedidos = (int)reader["idpedidos"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Descuento = (decimal)reader["Descuento"],
                                    Importe = (decimal)reader["Importe"],
                                    IVA = (bool)reader["IVA"],
                                    ImporteIVA = (decimal)reader["ImporteIVA"],
                                    ImporteTotal = (decimal)reader["ImporteTotal"],
                                    Nota = (string)reader["Nota"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Suministro = (decimal)reader["Suministro"],
                                    Status = (string)reader["Status"]
                                  

                                };

                                listado.Add(objDetrequisicion);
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

        public async Task CrearAsync(Detpedido objDetpedido)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO detpedido ( IDPedidos, IDConcepto, Cantidad, Costo,Descuento,Importe,IVA,ImporteIVA,ImporteTotal,Nota,IDAlmacen,Suministro,Status) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objDetpedido.IDPedidos);
                    insertCommand.Parameters.AddWithValue("@Value3", objDetpedido.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value4", objDetpedido.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value5", objDetpedido.Costo);
                    insertCommand.Parameters.AddWithValue("@Value6", objDetpedido.Descuento);
                    insertCommand.Parameters.AddWithValue("@Value7", objDetpedido.Importe);
                    insertCommand.Parameters.AddWithValue("@Value8", objDetpedido.IVA);
                    insertCommand.Parameters.AddWithValue("@Value9", objDetpedido.ImporteIVA);
                    insertCommand.Parameters.AddWithValue("@Value10", objDetpedido.ImporteTotal);
                    insertCommand.Parameters.AddWithValue("@Value11", objDetpedido.Nota);
                    insertCommand.Parameters.AddWithValue("@Value12", objDetpedido.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value13", objDetpedido.Suministro);
                    insertCommand.Parameters.AddWithValue("@Value14", objDetpedido.Status);
                  
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

        public async Task ModificarAsync(Detpedido objDetpedido)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE detpedido SET idpedidos = @Value2, IDArticulo = @Value3, Cantidad = @Value4, Costo = @Value5, Descuento = @Value6, Importe = @Value7, IVA = @Value8,ImporteIVA = @Value9, ImporteTotal=@Value10,Nota=@Value11,IDAlmacen=@Value12,Suministro=@Value13,Status=@Value14  WHERE iddetpedidos = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value2", objDetpedido.IDPedidos);
                        updateCommand.Parameters.AddWithValue("@Value3", objDetpedido.IDConcepto);
                        updateCommand.Parameters.AddWithValue("@Value4", objDetpedido.Cantidad);
                        updateCommand.Parameters.AddWithValue("@Value5", objDetpedido.Costo);
                        updateCommand.Parameters.AddWithValue("@Value6", objDetpedido.Descuento);
                        updateCommand.Parameters.AddWithValue("@Value7", objDetpedido.Importe);
                        updateCommand.Parameters.AddWithValue("@Value8", objDetpedido.IVA);
                        updateCommand.Parameters.AddWithValue("@Value9", objDetpedido.ImporteIVA);
                        updateCommand.Parameters.AddWithValue("@Value10", objDetpedido.ImporteTotal);
                        updateCommand.Parameters.AddWithValue("@Value11", objDetpedido.Nota);
                        updateCommand.Parameters.AddWithValue("@Value12", objDetpedido.IDAlmacen);
                        updateCommand.Parameters.AddWithValue("@Value13", objDetpedido.Suministro);
                        updateCommand.Parameters.AddWithValue("@Value14", objDetpedido.Status);
                    

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<Detpedido> ObtenerDetalleAsync(string id)
        {
            Detpedido DetrequisicionDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detpedido WHERE iddetpedidos = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                DetrequisicionDetalle = new Detpedido

                                {

                                    IDDetPedidos = (int)reader["iddetpedidos"],
                                    IDPedidos = (int)reader["idpedidos"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Descuento = (decimal)reader["Descuento"],
                                    Importe = (decimal)reader["Importe"],
                                    IVA = (bool)reader["IVA"],
                                    ImporteIVA = (decimal)reader["ImporteIVA"],
                                    ImporteTotal = (decimal)reader["ImporteTotal"],
                                    Nota = (string)reader["Nota"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Suministro = (decimal)reader["Suministro"],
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

            return DetrequisicionDetalle;
        }

        public async Task EliminarAsync(string id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM detpedido WHERE iddetpedidos = @Value1";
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


        public async Task<Detpedido> ObtenerDetalleAsync(int id)
        {
            Detpedido det = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detpedido WHERE iddetpedidos = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                det = new Detpedido

                                {
                                    IDDetPedidos = (int)reader["iddetpedidos"],
                                    IDPedidos = (int)reader["idpedidos"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (decimal)reader["Cantidad"],
                                    Costo = (decimal)reader["Costo"],
                                    Descuento = (decimal)reader["Descuento"],
                                    Importe = (decimal)reader["Importe"],
                                    IVA = (bool)reader["IVA"],
                                    ImporteIVA = (decimal)reader["ImporteIVA"],
                                    ImporteTotal = (decimal)reader["ImporteTotal"],
                                    Nota = (string)reader["Nota"],
                                    IDAlmacen = (int)reader["IDAlmacen"],
                                    Suministro = (decimal)reader["Suministro"],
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

            return det;
        }





    }

}
