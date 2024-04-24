using AQUA_CORE.Models;
using MySqlConnector;


namespace AQUA_CORE.Servicios
{
    public interface IRepositorioSituacion
    {
        Task CrearAsync(Situacion objSituacion);
        Task<IEnumerable<Situacion>> ObtenerListado();
        Task ModificarAsync(Situacion objSituacion);
        Task<Situacion> ObtenerDetalleAsync(string ClaveSituacion);
        Task EliminarAsync(string Clave);
        Task<byte[]> ObtenerLogotipoEmpresaAsync();
        Task<string> ObtenerNombreEmpresaAsync();
    }

    public class RepositorioSituacion : IRepositorioSituacion
    {
        private readonly string connectionString;

        public RepositorioSituacion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Situacion>> ObtenerListado()
        {
            List<Situacion> listado = new List<Situacion>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM situacion";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                Situacion objSituacion = new Situacion
                                {
                                    Clave = (string)reader["Clave"],
                                    Descripcion = (string)reader["Situacion"],
                                    Algoritmo = (int)reader["Algoritmo"],
                                    //Algoritmo = Convert.ToInt32(reader["Algoritmo"]),
                                    Tipo = (TipoEnum)Enum.Parse(typeof(TipoEnum), (string)reader["Tipo"])
                                };

                                listado.Add(objSituacion);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado de situaciones: {ex.Message}");
            }

            return listado;
        }

        public async Task CrearAsync(Situacion objSituacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string insertQuery = "INSERT INTO situacion (Clave, Situacion, Algoritmo, Tipo) VALUES (@Clave, @Descripcion, @Algoritmo, @Tipo)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Clave", objSituacion.Clave);
                        insertCommand.Parameters.AddWithValue("@Descripcion", objSituacion.Descripcion);
                        insertCommand.Parameters.AddWithValue("@Algoritmo", objSituacion.Algoritmo);
                        insertCommand.Parameters.AddWithValue("@Tipo", objSituacion.Tipo.ToString());

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear la situación: {ex.Message}");
            }
        }

        public async Task ModificarAsync(Situacion objSituacion)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE situacion SET Clave = @Clave, Descripcion = @Situacion, Algoritmo = @Algoritmo, Tipo= @Tipo";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Clave", objSituacion.Clave);
                        updateCommand.Parameters.AddWithValue("@Situacion", objSituacion.Descripcion);
                        updateCommand.Parameters.AddWithValue("@Algoritmo", objSituacion.Algoritmo);
                        updateCommand.Parameters.AddWithValue("@Tipo", objSituacion.Tipo.ToString());

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la situación: {ex.Message}");
            }
        }

        public async Task<Situacion> ObtenerDetalleAsync(string Clave)
        {
            Situacion situacionDetalle = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM situacion WHERE Clave = @Clave";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@Clave", Clave);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                situacionDetalle = new Situacion
                                {
                                    Clave = (string)reader["Clave"],
                                    Descripcion = (string)reader["Situacion"],
                                    Algoritmo = (int)reader["Algoritmo"],
                                    Tipo = (TipoEnum)Enum.Parse(typeof(TipoEnum), (string)reader["Tipo"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener detalle de la situación: {ex.Message}");
            }

            return situacionDetalle;
        }


        public async Task EliminarAsync(string Clave)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM situacion WHERE Clave = @Clave";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@Clave", Clave);

                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar situación: {ex.Message}");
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

                    string selectQuery = "SELECT Nombre_Empresa FROM empresa";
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



