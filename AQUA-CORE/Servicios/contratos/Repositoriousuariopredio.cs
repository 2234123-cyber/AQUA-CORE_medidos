using AQUA_CORE.Models;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuarioPredio
    {
        Task CrearAsync(usuariopredio objUsuarioPredio);
        Task<IEnumerable<usuariopredio>> ObtenerListadoAsync();
        Task<usuariopredio> ObtenerDetalleAsync(int idUsuMed);
        Task ModificarAsync(usuariopredio objUsuarioPredio);
        Task EliminarAsync(int idUsuMed);
        Task<usuariopredio> ObtenerPorIDUsuarioAsync(int IDUsuario);
    }

    public class RepositorioUsuarioPredio : IRepositorioUsuarioPredio
    {
        private readonly string connectionString;

        public RepositorioUsuarioPredio(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<usuariopredio>> ObtenerListadoAsync()
        {
            List<usuariopredio> listado = new List<usuariopredio>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariopredio"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuarioPredio = new usuariopredio
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    CUENTA = (int)reader["CUENTA"],
                                    clave_predial = reader["clave_predial"]?.ToString(),
                                    Cedula_Catastral = reader["Cedula_Catastral"]?.ToString(),
                                    escritura = reader["escritura"]?.ToString(),
                                    escrituraNo = (int)reader["escrituraNo"],
                                    PredioaNombreDe = reader["PredioaNombreDe"]?.ToString(),
                                    id_EstadoPredio = (int)reader["id_EstadoPredio"],
                                    IDUser = reader["IDUser"]?.ToString()
                                };
                                listado.Add(objUsuarioPredio);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de predios: {ex.Message}");
            }

            return listado;
        }

        public async Task<usuariopredio> ObtenerDetalleAsync(int idUsuMed)
        {
            usuariopredio usuarioPredio = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariopredio WHERE IDUsuMed = @IDUsuMed";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuMed", idUsuMed);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuarioPredio = new usuariopredio
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    CUENTA = (int)reader["CUENTA"],
                                    clave_predial = reader["clave_predial"]?.ToString(),
                                    Cedula_Catastral = reader["Cedula_Catastral"]?.ToString(),
                                    escritura = reader["escritura"]?.ToString(),
                                    escrituraNo = (int)reader["escrituraNo"],
                                    PredioaNombreDe = reader["PredioaNombreDe"] as string,
                                    id_EstadoPredio = (int)reader["id_EstadoPredio"],
                                    IDUser = reader["IDUser"] as string
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del predio: {ex.Message}");
            }

            return usuarioPredio;
        }

        public async Task CrearAsync(usuariopredio objUsuarioPredio)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO usuariopredio (IDUsuario, CUENTA, clave_predial, Cedula_Catastral, escritura, escrituraNo, " +
                                         "PredioaNombreDe, id_EstadoPredio, IDUser) " +
                                         "VALUES (@IDUsuario, @clave_predial, @Cedula_Catastral, @escritura, @escrituraNo, " +
                                         "@PredioaNombreDe, @id_EstadoPredio, @IDUser)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioPredio.IDUsuario);
                        insertCommand.Parameters.AddWithValue("@CUENTA", objUsuarioPredio.CUENTA);
                        insertCommand.Parameters.AddWithValue("@clave_predial", objUsuarioPredio.clave_predial);
                        insertCommand.Parameters.AddWithValue("@Cedula_Catastral", objUsuarioPredio.Cedula_Catastral);
                        insertCommand.Parameters.AddWithValue("@escritura", objUsuarioPredio.escritura);
                        insertCommand.Parameters.AddWithValue("@escrituraNo", objUsuarioPredio.escrituraNo);
                        insertCommand.Parameters.AddWithValue("@PredioaNombreDe", objUsuarioPredio.PredioaNombreDe);
                        insertCommand.Parameters.AddWithValue("@id_EstadoPredio", objUsuarioPredio.id_EstadoPredio);
                        insertCommand.Parameters.AddWithValue("@IDUser", objUsuarioPredio.IDUser);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el predio: {ex.Message}");
            }
        }

        public async Task ModificarAsync(usuariopredio objUsuarioPredio)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuariopredio SET IDUsuario = @IDUsuario, CUENTA = @CUENTA, clave_predial = @clave_predial, " +
                                         "Cedula_Catastral = @Cedula_Catastral, escritura = @escritura, escrituraNo = @escrituraNo, " +
                                         "PredioaNombreDe = @PredioaNombreDe, id_EstadoPredio = @id_EstadoPredio, IDUser = @IDUser " +
                                         "WHERE IDUsuMed = @IDUsuMed";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuMed", objUsuarioPredio.IDUsuMed);
                        updateCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioPredio.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@CUENTA", objUsuarioPredio.CUENTA);
                        updateCommand.Parameters.AddWithValue("@clave_predial", objUsuarioPredio.clave_predial);
                        updateCommand.Parameters.AddWithValue("@Cedula_Catastral", objUsuarioPredio.Cedula_Catastral);
                        updateCommand.Parameters.AddWithValue("@escritura", objUsuarioPredio.escritura);
                        updateCommand.Parameters.AddWithValue("@escrituraNo", objUsuarioPredio.escrituraNo);
                        updateCommand.Parameters.AddWithValue("@PredioaNombreDe", objUsuarioPredio.PredioaNombreDe);
                        updateCommand.Parameters.AddWithValue("@id_EstadoPredio", objUsuarioPredio.id_EstadoPredio);
                        updateCommand.Parameters.AddWithValue("@IDUser", objUsuarioPredio.IDUser);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el predio: {ex.Message}");
            }
        }

        public async Task<usuariopredio> ObtenerPorIDUsuarioAsync(int IDUsuario)
        {
            usuariopredio usuarioPredio = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariopredio WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", IDUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuarioPredio = new usuariopredio
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    clave_predial = reader["clave_predial"] as string,
                                    Cedula_Catastral = reader["Cedula_Catastral"] as string,
                                    escritura = reader["escritura"] as string,
                                    escrituraNo = reader["escrituraNo"] != DBNull.Value ? (int)reader["escrituraNo"] : 0,
                                    PredioaNombreDe = reader["PredioaNombreDe"] as string,
                                    id_EstadoPredio = (int)reader["id_EstadoPredio"],
                                    IDUser = reader["IDUser"] as string
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle de UsuarioPredio: {ex.Message}");
            }

            return usuarioPredio;
        }



        public async Task EliminarAsync(int idUsuMed)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM usuariopredio WHERE IDUsuMed = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idUsuMed);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el predio: {ex.Message}");
            }
        }
    }
}
