//REPOSITORIO COMUNIDAD
using AQUA_CORE.Models;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using MySqlConnector;

using Document = iText.Layout.Document;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioGiro
    {
        Task CrearAsync(CGiro objGiro);
        Task<IEnumerable<CGiro>> ObtenerListado();
        Task<CGiro> VerificarExistenciaAsync(string codgir);
        Task ModificarAsync(CGiro objGiro);
        Task<CGiro> ObtenerDetalleAsync(int idGiro);
        Task EliminarAsync(int idGiro);

        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();

    }

    public class RepositorioGiro : IRepositorioGiro
    {
        private readonly string connectionString;

        public RepositorioGiro(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<CGiro>> ObtenerListado()
        {
            List<CGiro> listado = new List<CGiro>();

            try
            {

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM  c_giro"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                CGiro objGiro = new CGiro

                                {
                                    // Mapea las columnas de la base de datos a las propiedades del objeto Region (Reemplzar de acuerdo al modelo correspondiente)

                                    IDCodGir = (int)reader["IDCodGir"],
                                    codgir = (string)reader["codgir"],
                                    Descripcion = (string)reader["Descripcion"],
                                    N_Usuarios = (decimal)reader["N_Usuarios"],
                                    pro_anual = (decimal)reader["pro_anual"]

                                };

                                listado.Add(objGiro);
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


        public async Task CrearAsync(CGiro objGiro)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO c_giro (codgir, Descripcion,N_Usuarios,pro_anual) VALUES (@Value2, @Value3, @Value4, @Value5)";
                // Agregar @values según sea el caso

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    //Reemplazar con el modelo recibido de acuerdo al caso
                    insertCommand.Parameters.AddWithValue("@Value2", objGiro.codgir);
                    insertCommand.Parameters.AddWithValue("@Value3", objGiro.Descripcion);
                    insertCommand.Parameters.AddWithValue("@Value4", objGiro.N_Usuarios);
                    insertCommand.Parameters.AddWithValue("@Value5", objGiro.pro_anual);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<CGiro> VerificarExistenciaAsync(string codgir)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_giro WHERE codgir = @Value1 LIMIT 1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", codgir);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new CGiro
                                {
                                    IDCodGir = (int)reader["IDCodGir"],
                                    codgir = (string)reader["codgir"],
                                    Descripcion = (string)reader["Descripcion"],
                                    N_Usuarios = (decimal)reader["N_Usuarios"],
                                    pro_anual = (decimal)reader["pro_anual"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de giro: {ex.Message}");
            }

            return null;
        }



        public async Task ModificarAsync(CGiro objGiro)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE  c_giro SET codgir = @Value2, Descripcion = @Value3, N_Usuarios = @Value4, pro_anual = @Value5 WHERE IDCodGir = @Value1";


                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {

                        updateCommand.Parameters.AddWithValue("@Value1", objGiro.IDCodGir);
                        updateCommand.Parameters.AddWithValue("@Value2", objGiro.codgir);
                        updateCommand.Parameters.AddWithValue("@Value3", objGiro.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Value4", objGiro.N_Usuarios);
                        updateCommand.Parameters.AddWithValue("@Value5", objGiro.pro_anual);



                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar ruta: {ex.Message}");
            }
        }


        public async Task<CGiro> ObtenerDetalleAsync(int idGiro)
        {
            CGiro GiroDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM c_giro WHERE IDCodGir = @Value1";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Value1", idGiro);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                GiroDetalle = new CGiro

                                {

                                    IDCodGir = (int)reader["IDCodGir"],
                                    codgir = (string)reader["codgir"],
                                    Descripcion = (string)reader["Descripcion"],
                                    N_Usuarios = (decimal)reader["N_Usuarios"],
                                    pro_anual = (decimal)reader["pro_anual"]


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

            return GiroDetalle;
        }


        public async Task EliminarAsync(int idGiro)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM  c_giro WHERE IDCodGir = @Value1";
                    //string deleteQuery = "DELETE FROM sectores WHERE descripcion = @descripcion";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Value1", idGiro);
                        //deleteCommand.Parameters.AddWithValue("@descripcion", descripcion);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.KeyNotFound)
            {
                Console.WriteLine($"El sector con la clave '{idGiro}' no existe.");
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






        public async Task<byte[]> ObtenerLogotipoEmpresaAsync()
        {
            byte[] logotipo = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT Logo_Empresa FROM empresa";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                logotipo = (byte[])reader["Logo_Empresa"];
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el logotipo de la empresa: {ex.Message}");
            }

            return logotipo;
        }


        // Agregar una nueva función en el servicio para obtener el nombre de la empresa
        public async Task<string> ObtenerNombreEmpresaAsync()
        {
            string nombreEmpresa = null;

            try
            {
                Console.WriteLine("Intentando obtener el nombre de la empresa...");

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    Console.WriteLine("Conexión abierta.");

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa ";
                    Console.WriteLine("Query SQL: " + selectQuery);

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                nombreEmpresa = reader.GetString("Nombre_Empresa");
                                Console.WriteLine("Nombre de empresa obtenido: " + nombreEmpresa);
                            }
                            else
                            {
                                Console.WriteLine("No se encontraron filas en el resultado.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el nombre de la empresa: {ex.Message}");
            }

            return nombreEmpresa;
        }


    }

}
