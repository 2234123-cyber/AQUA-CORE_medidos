using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioAlgoritmos
    {
        Task CrearAsync(Algoritmos objAlgoritmos);
        Task<IEnumerable<Algoritmos>> ObtenerListado();

        Task ModificarAsync(Algoritmos objAlgoritmos);
        Task<Algoritmos> ObtenerDetalleAsync(string idAlgoritmos);
        Task EliminarAsync(string id);

        //Task<byte[]> ObtenerLogotipoEmpresaAsync();
        //Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioAlgoritmo : IRepositorioAlgoritmos
    {
        private readonly string connectionString;

        public RepositorioAlgoritmo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Algoritmos>> ObtenerListado()
        {
            List<Algoritmos> listado = new List<Algoritmos>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM ALGORITMOS"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Algoritmos objAlgoritmos = new Algoritmos

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    clave = (int)reader["clave"],
                                    Descripcion = (string)reader["Descrip"],
                                    Accion = (string)reader["Accion"],
                                    NodeMeses = (int)reader["nodemeses"],
                                    CambiarEstado = (int)reader["cambiarestadoa"],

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

        public async Task CrearAsync(Algoritmos objAlgoritmos)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO algoritmos (clave, Descrip, Accion, nodemeses, cambiarestadoa) VALUES (@Value1, @Value2, @Value3, @Value4, @Value5)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value1", objAlgoritmos.clave);
                    insertCommand.Parameters.AddWithValue("@Value2", objAlgoritmos.Descripcion);
                    insertCommand.Parameters.AddWithValue("@Value3", objAlgoritmos.Accion);
                    insertCommand.Parameters.AddWithValue("@Value4", objAlgoritmos.NodeMeses);
                    insertCommand.Parameters.AddWithValue("@Value5", objAlgoritmos.CambiarEstado);
                    await insertCommand.ExecuteNonQueryAsync();
                }


            }

        }

        public async Task ModificarAsync(Algoritmos objAlgoritmos)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE algoritmos SET clave = @Value1, Descrip = @Value2, Accion = @Value3, nodemeses = @Value4, cambiarestadoa = @Value5 ";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objAlgoritmos.clave);
                        updateCommand.Parameters.AddWithValue("@Value2", objAlgoritmos.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Value3", objAlgoritmos.Accion);
                        updateCommand.Parameters.AddWithValue("@Value4", objAlgoritmos.NodeMeses);
                        updateCommand.Parameters.AddWithValue("@Value5", objAlgoritmos.CambiarEstado);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<Algoritmos> ObtenerDetalleAsync(string idAlgoritmo)
        {
            Algoritmos algoritmoDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM algoritmos WHERE clave = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idAlgoritmo);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                algoritmoDetalle = new Algoritmos

                                {

                                    clave = (int)reader["clave"],
                                    Descripcion = (string)reader["Descrip"],
                                    Accion = (string)reader["Accion"],
                                    NodeMeses = (int)reader["nodemeses"],
                                    CambiarEstado = (int)reader["cambiarestadoa"],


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

            return algoritmoDetalle;
        }

        public async Task EliminarAsync(string clave)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM algoritmos WHERE clave = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", clave);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{clave}' no existe.");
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






        //public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        //{
        //    byte[] logotipo = null;

        //    try
        //    {
        //        using (MySqlConnection connection = new MySqlConnection(connectionString))
        //        {
        //            await connection.OpenAsync();

        //            string selectQuery = "SELECT Logo_Empresa FROM empresa";

        //            using (var selectCommand = new MySqlCommand(selectQuery, connection))
        //            {
        //                using (var reader = await selectCommand.ExecuteReaderAsync())
        //                {
        //                    if (await reader.ReadAsync())
        //                    {
        //                        logotipo = (byte[])reader["Logo_Empresa"];
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
        //    }

        //    return logotipo;
        //}


        //// Agregar una nueva función en el servicio para obtener el nombre de la empresa
        //public async Task<string> ObtenerNombreEmpresaAsync()
        //{
        //    string nombreEmpresa = null;

        //    try
        //    {
        //        Console.WriteLine("Intentando obtener el nombre de la empresa...");

        //        using (MySqlConnection connection = new MySqlConnection(connectionString))
        //        {
        //            await connection.OpenAsync();
        //            Console.WriteLine("Conexión abierta.");

        //            string selectQuery = "SELECT Nombre_Empresa FROM empresa ";
        //            Console.WriteLine("Query SQL: " + selectQuery);

        //            using (var selectCommand = new MySqlCommand(selectQuery, connection))
        //            {
        //                using (var reader = await selectCommand.ExecuteReaderAsync())
        //                {
        //                    if (await reader.ReadAsync())
        //                    {
        //                        nombreEmpresa = reader.GetString("Nombre_Empresa");
        //                        Console.WriteLine("Nombre de empresa obtenido: " + nombreEmpresa);
        //                    }
        //                    else
        //                    {
        //                        Console.WriteLine("No se encontraron filas en el resultado.");
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
        //    }

        //    return nombreEmpresa;
        //}





    }

}



