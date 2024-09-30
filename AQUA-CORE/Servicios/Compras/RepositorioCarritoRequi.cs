
using AQUA_CORE.Models;
using AQUA_CORE.Models.Compras;
using Microsoft.Extensions.Hosting;
using MySql.Data.MySqlClient;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace AQUA_CORE.Servicios.Compras
{
    public interface IRepositorioCarritoRequi
    {
        Task CrearAsync(CarritoRequi objCarritoC);

        Task CrearRequi(CarritoRequi objCarritoC);
        Task<CarritoRequi> ObtenerDetalleAsync(int id);

        Task<CarritoRequi> ObtenerDetalleCarritoR(string usuario, int iddetexterna);
        Task<IEnumerable<VCarritoRequi>> ObtenerListadoV(string usuario);
        Task<IEnumerable<CarritoRequi>> ObtenerListado(string usuario);
        Task ModificarAsync(CarritoRequi objCarritoC);
        Task EliminarAsync(int id);
        Task EliminarPartidas(string usuario);

    }
    public class RepositorioCarritoRequi : IRepositorioCarritoRequi
    {
        private readonly string connectionString;

        public RepositorioCarritoRequi(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }


        public async Task<IEnumerable<CarritoRequi>> ObtenerListado(string usuario)
        {
            List<CarritoRequi> listado = new List<CarritoRequi>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritorequi where usuario='"+ usuario+"'"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CarritoRequi objConceptos = new CarritoRequi

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDCarrito = (int)reader["IDCarrito"],
                                    IDRequisicion = (int)reader["IDRequisicion"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = reader.GetDecimal(reader.GetOrdinal("Cantidad")),
                                    Costo =  reader.GetDecimal(reader.GetOrdinal("Costo")),
                                    Importe = reader.GetDecimal(reader.GetOrdinal("Importe")),
                                    Nota = (string)reader["Nota"],
                                    Usuario = (string)reader["Usuario"],
                                    
                                    IDDetExterna = (int)reader["IDDetExterna"]
                                   

                                };

                                listado.Add(objConceptos);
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

        public async Task<IEnumerable<VCarritoRequi>> ObtenerListadoV(string usuario)
        {
            List<VCarritoRequi> listado = new List<VCarritoRequi>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM vcarritorequi where usuario='"+ usuario+"'"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                VCarritoRequi objConceptos = new VCarritoRequi

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    idcarrito = (int)reader["idcarrito"],
                                    idrequisicion = (int)reader["idrequisicion"],
                                    concepto = (string)reader["concepto"],
                                    usuario = (string)reader["usuario"],
                                   importe= reader.GetDecimal(reader.GetOrdinal("importe")),
                                    cantidad =  reader.GetDecimal(reader.GetOrdinal("cantidad")),
                                    costo =  reader.GetDecimal(reader.GetOrdinal("Costo")),
                                    nota = (string)reader["nota"]
                                   


                                };

                                listado.Add(objConceptos);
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
        public async Task CrearAsync(CarritoRequi objCarritoC)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Verificar si el concepto ya existe en la tabla "carritoc"
                string selectQuery = "SELECT Cantidad FROM carritorequi WHERE IDConcepto = @IDConcepto AND Usuario = @Usuario";
                decimal conceptoExistente = 0;

                using (var selectCommand = new MySqlCommand(selectQuery, connection))
                {
                    selectCommand.Parameters.AddWithValue("@IDConcepto", objCarritoC.IDConcepto);
                    selectCommand.Parameters.AddWithValue("@Usuario", objCarritoC.Usuario);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            // Si el concepto ya existe, obtenemos la cantidad actual
                            conceptoExistente = reader.GetDecimal(reader.GetOrdinal("Cantidad"));
                        }
                    }
                }

                if (conceptoExistente > 0)
                {
                    // Si ya existe el concepto, sumamos la cantidad a la existente y actualizamos el registro
                    string updateQuery = "UPDATE carritorequi SET Cantidad = @Cantidad WHERE IDConcepto = @IDConcepto AND Usuario = @Usuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        decimal nuevaCantidad = conceptoExistente + objCarritoC.Cantidad;

                        updateCommand.Parameters.AddWithValue("@Cantidad", nuevaCantidad);
                        updateCommand.Parameters.AddWithValue("@IDConcepto", objCarritoC.IDConcepto);
                        updateCommand.Parameters.AddWithValue("@Usuario", objCarritoC.Usuario);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
                else
                {
                    // Si no existe, insertamos un nuevo registro

                    string insertQuery = "INSERT INTO carritorequi ( idrequisicion,Usuario, IDConcepto, Cantidad, costo,Nota,importe,   iddetexterna) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9)";


                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        //Reemplazar con el modelo recibido de acuerdo al caso

                        insertCommand.Parameters.AddWithValue("@Value2", objCarritoC.IDRequisicion);
                        insertCommand.Parameters.AddWithValue("@Value3", objCarritoC.Usuario);
                        insertCommand.Parameters.AddWithValue("@Value4", objCarritoC.IDConcepto);
                        insertCommand.Parameters.AddWithValue("@Value5", objCarritoC.Cantidad);
                        insertCommand.Parameters.AddWithValue("@Value6", objCarritoC.Costo);
                        insertCommand.Parameters.AddWithValue("@Value7", objCarritoC.Nota);
                        insertCommand.Parameters.AddWithValue("@Value8", objCarritoC.Importe);
                        insertCommand.Parameters.AddWithValue("@Value9", objCarritoC.IDDetExterna);
                        await insertCommand.ExecuteNonQueryAsync();
                    }


                }

            }
        }


        public async Task CrearRequi(CarritoRequi objCarritoC)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO carritorequi ( IDRequisicion, Usuario, IDConcepto, Cantidad,Costo,Nota,Importe,IDDetExterna) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8,@Value9)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objCarritoC.IDRequisicion);
                    insertCommand.Parameters.AddWithValue("@Value3", objCarritoC.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value4", objCarritoC.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value5", objCarritoC.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value6", objCarritoC.Costo);
                    insertCommand.Parameters.AddWithValue("@Value7", objCarritoC.Nota);
                    insertCommand.Parameters.AddWithValue("@Value8", objCarritoC.Importe);
                    insertCommand.Parameters.AddWithValue("@Value9", objCarritoC.IDDetExterna);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }




        public async Task<CarritoRequi> ObtenerDetalleCarritoR(string usuario, int iddetexterna)
        {
            CarritoRequi CarritoCDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritorequi WHERE usuario = @Value1 and iddetexterna=@Value2";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", usuario);
                        selectCommand.Parameters.AddWithValue("@Value2", iddetexterna);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                CarritoCDetalle = new CarritoRequi

                                {
                                    IDCarrito = (int)reader["IDCarrito"],
                                    Usuario = (string)reader["Usuario"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = reader.GetDecimal(reader.GetOrdinal("Cantidad")),
                                    Costo = reader.GetDecimal(reader.GetOrdinal("Costo")),
                                    Nota = (string)reader["Nota"]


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

            return CarritoCDetalle;
        }

        public async Task<CarritoRequi> ObtenerDetalleAsync(int id)
        {
            CarritoRequi CarritoCDetalle = null;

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
                                CarritoCDetalle = new CarritoRequi

                                {
                                    IDCarrito = (int)reader["IDCarrito"],
                                    Usuario = (string)reader["Usuario"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = reader.GetDecimal(reader.GetOrdinal("Cantidad")),
                                    Costo = reader.GetDecimal(reader.GetOrdinal("Costo")),
                                    Nota = (string)reader["Nota"]
                                  
                                  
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

            return CarritoCDetalle;
        }
        public async Task ModificarAsync(CarritoRequi objCarritoC)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE carritorequi SET   Cantidad = @Value2, costo = @Value3, Nota = @Value4 WHERE IDCarrito = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Value1", objCarritoC.IDCarrito);
                       
                        updateCommand.Parameters.AddWithValue("@Value2", objCarritoC.Cantidad);
                        updateCommand.Parameters.AddWithValue("@Value3", objCarritoC.Costo);
                        updateCommand.Parameters.AddWithValue("@Value4", objCarritoC.Nota);
                      

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }
        public async Task EliminarAsync(int id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM carritorequi WHERE IDCarrito = @Value1";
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

        public async Task EliminarPartidas(string usuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM carritorequi WHERE usuario ='@Value1'";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", usuario);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
               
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
