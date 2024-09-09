using AQUA_CORE.Models.Compras;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;
using OfficeOpenXml;
using OfficeOpenXml.Style;


namespace AQUA_CORE.Servicios
{

    public interface IRepositorioCarritoC
    {
        Task CrearAsync(CarritoC objCarritoC);
        Task<IEnumerable<CarritoC>> ObtenerListado();

        Task ModificarAsync(CarritoC objCarritoC);
        Task<CarritoC> ObtenerDetalleAsync(string id);
        Task EliminarAsync(string id);


     
    }

    public class RepositorioCarritoC: IRepositorioCarritoC
    {
        private readonly string connectionString;

        public RepositorioCarritoC(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CarritoC>> ObtenerListado()
        {
            List<CarritoC> listado = new List<CarritoC>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritoc"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CarritoC objCarritoC = new CarritoC

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDCarrito = (int)reader["IDCarrito"],
                                    Usuario = (int)reader["Usuario"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (int)reader["Cantidad"],
                                    Precio = (int)reader["Precio"],
                                    Nota = (string)reader["Nota"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDProveedor = (int)reader["IDProveedor"]

                                };

                                listado.Add(objCarritoC);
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

        public async Task CrearAsync(CarritoC objCarritoC)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO carritoc ( Usuario, IDRubro, Cantidad, Precio,Nota,IDMoneda,IDProveedor) VALUES ( @Value2, @Value3, @Value4, @Value5,@Value6,@Value7,@Value8)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso

                    insertCommand.Parameters.AddWithValue("@Value2", objCarritoC.Usuario);
                    insertCommand.Parameters.AddWithValue("@Value3", objCarritoC.IDConcepto);
                    insertCommand.Parameters.AddWithValue("@Value4", objCarritoC.Cantidad);
                    insertCommand.Parameters.AddWithValue("@Value5", objCarritoC.Precio);
                    insertCommand.Parameters.AddWithValue("@Value6", objCarritoC.Nota);
                    insertCommand.Parameters.AddWithValue("@Value7", objCarritoC.IDMoneda);
                    insertCommand.Parameters.AddWithValue("@Value8", objCarritoC.IDProveedor);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

        public async Task ModificarAsync(CarritoC objCarritoC)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE carritoc SET Usuario = @Value2, IDRubro = @Value3, Cantidad = @Value4, Precio = @Value5, Nota = @Value6, IDMoneda = @Value7, IDProveedor = @Value8 WHERE IDCarrito = @Value1 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value2", objCarritoC.Usuario);
                        updateCommand.Parameters.AddWithValue("@Value3", objCarritoC.IDConcepto);
                        updateCommand.Parameters.AddWithValue("@Value4", objCarritoC.Cantidad);
                        updateCommand.Parameters.AddWithValue("@Value5", objCarritoC.Precio);
                        updateCommand.Parameters.AddWithValue("@Value6", objCarritoC.Nota);
                        updateCommand.Parameters.AddWithValue("@Value7", objCarritoC.IDMoneda);
                        updateCommand.Parameters.AddWithValue("@Value8", objCarritoC.IDProveedor);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CarritoC> ObtenerDetalleAsync(string id)
        {
            CarritoC CarritoCDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM carritoc WHERE clave = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                CarritoCDetalle = new CarritoC

                                {
                                    IDCarrito = (int)reader["IDCarrito"],
                                    Usuario = (int)reader["Usuario"],
                                    IDConcepto = (int)reader["IDConcepto"],
                                    Cantidad = (int)reader["Cantidad"],
                                    Precio = (int)reader["Precio"],
                                    Nota = (string)reader["Nota"],
                                    IDMoneda = (int)reader["IDMoneda"],
                                    IDProveedor = (int)reader["IDProveedor"]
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

        public async Task EliminarAsync(string id)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM carritoc WHERE IDCarrito = @Value1";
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
