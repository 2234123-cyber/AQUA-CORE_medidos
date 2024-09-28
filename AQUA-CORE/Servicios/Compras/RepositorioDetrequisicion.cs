using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;


namespace AQUA_CORE.Servicios
{

    public interface IRepositorioDetrequisicion
    {
        Task CrearAsync(Detrequisicion objDetrequisicion);
        Task<IEnumerable<Detrequisicion>> ObtenerListado(int id);
        Task<Detrequisicion> ObtenerDetalleAsync(int id);
        Task ModificarAsync(Detrequisicion objDetrequisicion);
        //Task<Detrequisicion> ObtenerDetalleAsync();
        Task EliminarAsync(string id);


    }

    public class RepositorioDetrequisicion : IRepositorioDetrequisicion
    {
        private readonly string connectionString;

        public RepositorioDetrequisicion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Detrequisicion>> ObtenerListado(int id)
        {
            List<Detrequisicion> listado = new List<Detrequisicion>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detrequisicion WHERE IDREQUISICION="+ id; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Detrequisicion objDetrequisicion = new Detrequisicion

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDDetRequisicion = (int)reader["IDDetRequisicion"],
                                    IDRequisicion = (int)reader["IDRequisicion"],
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

        public async Task CrearAsync(Detrequisicion objDetrequisicion)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO detrequisicion ( IDRequisicion, IDConcepto, Cantidad, Costo,Descuento,Importe,IVA,ImporteIVA,ImporteTotal,Nota,IDAlmacen,Suministro,Status) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9,@Value10,@Value11,@Value12,@Value13,@Value14)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objDetrequisicion.IDRequisicion);
                    insertCommand.Parameters.AddWithValue("@Value3", objDetrequisicion.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value4", objDetrequisicion.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value5", objDetrequisicion.Costo);
                    insertCommand.Parameters.AddWithValue("@Value6", objDetrequisicion.Descuento);
                    insertCommand.Parameters.AddWithValue("@Value7", objDetrequisicion.Importe);
                    insertCommand.Parameters.AddWithValue("@Value8", objDetrequisicion.IVA);
                    insertCommand.Parameters.AddWithValue("@Value9", objDetrequisicion.ImporteIVA);
                    insertCommand.Parameters.AddWithValue("@Value10", objDetrequisicion.ImporteTotal);
                    insertCommand.Parameters.AddWithValue("@Value11", objDetrequisicion.Nota);
                    insertCommand.Parameters.AddWithValue("@Value12", objDetrequisicion.IDAlmacen);
                    insertCommand.Parameters.AddWithValue("@Value13", objDetrequisicion.Suministro);
                    insertCommand.Parameters.AddWithValue("@Value14", objDetrequisicion.Status);
                  
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

        public async Task ModificarAsync(Detrequisicion objDetrequisicion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE detrequisicion SET IDRequisicion = @Value2, IDArticulo = @Value3, Cantidad = @Value4, Costo = @Value5, Descuento = @Value6, Importe = @Value7, IVA = @Value8,ImporteIVA = @Value9, ImporteTotal=@Value10,Nota=@Value11,IDAlmacen=@Value12,Suministro=@Value13,Status=@Value14  WHERE IDDetRequisicion = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value2", objDetrequisicion.IDRequisicion);
                        updateCommand.Parameters.AddWithValue("@Value3", objDetrequisicion.IDConcepto);
                        updateCommand.Parameters.AddWithValue("@Value4", objDetrequisicion.Cantidad);
                        updateCommand.Parameters.AddWithValue("@Value5", objDetrequisicion.Costo);
                        updateCommand.Parameters.AddWithValue("@Value6", objDetrequisicion.Descuento);
                        updateCommand.Parameters.AddWithValue("@Value7", objDetrequisicion.Importe);
                        updateCommand.Parameters.AddWithValue("@Value8", objDetrequisicion.IVA);
                        updateCommand.Parameters.AddWithValue("@Value9", objDetrequisicion.ImporteIVA);
                        updateCommand.Parameters.AddWithValue("@Value10", objDetrequisicion.ImporteTotal);
                        updateCommand.Parameters.AddWithValue("@Value11", objDetrequisicion.Nota);
                        updateCommand.Parameters.AddWithValue("@Value12", objDetrequisicion.IDAlmacen);
                        updateCommand.Parameters.AddWithValue("@Value13", objDetrequisicion.Suministro);
                        updateCommand.Parameters.AddWithValue("@Value14", objDetrequisicion.Status);
                    

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<Detrequisicion> ObtenerDetalleAsync(string id)
        {
            Detrequisicion DetrequisicionDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detrequisicion WHERE iddetrequisicion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                DetrequisicionDetalle = new Detrequisicion

                                {

                                    IDDetRequisicion = (int)reader["IDDetRequisicion"],
                                    IDRequisicion = (int)reader["IDRequisicion"],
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

                    string deleteQuery = "DELETE FROM detrequisicion WHERE IDDetRequisicion = @Value1";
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


        public async Task<Detrequisicion> ObtenerDetalleAsync(int id)
        {
            Detrequisicion det = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM detrequisicion WHERE iddetrequisicion = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                det = new Detrequisicion

                                {
                                    IDDetRequisicion = (int)reader["IDDetRequisicion"],
                                    IDRequisicion = (int)reader["IDRequisicion"],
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
