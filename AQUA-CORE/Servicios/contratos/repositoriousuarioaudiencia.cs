using AQUA_CORE.Models;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuarioAudiencia
    {
        Task CrearAsync(usuarioaudiencia objUsuarioAudiencia);
        Task<IEnumerable<usuarioaudiencia>> ObtenerListadoAsync();
        Task<usuarioaudiencia> ObtenerDetalleAsync(int idUsuaudenicia);
        Task ModificarAsync(usuarioaudiencia objUsuarioAudiencia);
        Task EliminarAsync(int idUsuaudenicia);
    }

    public class RepositorioUsuarioAudiencia : IRepositorioUsuarioAudiencia
    {
        private readonly string connectionString;

        public RepositorioUsuarioAudiencia(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<usuarioaudiencia>> ObtenerListadoAsync()
        {
            List<usuarioaudiencia> listado = new List<usuarioaudiencia>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuarioaudiencia"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuarioAudiencia = new usuarioaudiencia
                                {
                                    IDUsuaudenicia = (int)reader["IDUsuaudenicia"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    IDCalle = reader["IDCalle"]?.ToString(),
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    numext = reader["numext"]?.ToString(),
                                    numint = reader["numint"]?.ToString(),
                                    IDColonia = reader["IDColonia"]?.ToString(),
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    CP = reader["CP"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString(),
                                    IDRegion = (int)reader["IDRegion"],
                                    IDRuta = (int)reader["IDRuta"],
                                    Mza = (int)reader["Mza"],
                                    lote = reader["lote"]?.ToString()
                                };
                                listado.Add(objUsuarioAudiencia);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de audiencias de usuario: {ex.Message}");
            }

            return listado;
        }

        public async Task<usuarioaudiencia> ObtenerDetalleAsync(int idUsuaudenicia)
        {
            usuarioaudiencia usuarioAudiencia = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuarioaudiencia WHERE IDUsuaudenicia = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idUsuaudenicia);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuarioAudiencia = new usuarioaudiencia
                                {
                                    IDUsuaudenicia = (int)reader["IDUsuaudenicia"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    IDCalle = reader["IDCalle"]?.ToString(),
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    numext = reader["numext"]?.ToString(),
                                    numint = reader["numint"]?.ToString(),
                                    IDColonia = reader["IDColonia"]?.ToString(),
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    CP = reader["CP"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString(),
                                    IDRegion = (int)reader["IDRegion"],
                                    IDRuta = (int)reader["IDRuta"],
                                    Mza = (int)reader["Mza"],
                                    lote = reader["lote"]?.ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle de la audiencia: {ex.Message}");
            }

            return usuarioAudiencia;
        }

        public async Task CrearAsync(usuarioaudiencia objUsuarioAudiencia)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO usuarioaudiencia (IDUsuario, IDCalle, IDMunicipio, numext, numint, IDColonia, IDEstado, IDPais, CP, Telefono, IDRegion, IDRuta, Mza, lote) " +
                                         "VALUES (@IDUsuario, @IDCalle, @IDMunicipio, @numext, @numint, @IDColonia, @IDEstado, @IDPais, @CP, @Telefono, @IDRegion, @IDRuta, @Mza, @lote)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioAudiencia.IDUsuario);
                        insertCommand.Parameters.AddWithValue("@IDCalLe", objUsuarioAudiencia.IDCalle);
                        insertCommand.Parameters.AddWithValue("@IDMunicipio", objUsuarioAudiencia.IDMunicipio);
                        insertCommand.Parameters.AddWithValue("@numext", objUsuarioAudiencia.numext);
                        insertCommand.Parameters.AddWithValue("@numint", objUsuarioAudiencia.numint);
                        insertCommand.Parameters.AddWithValue("@IDColonia", objUsuarioAudiencia.IDColonia);
                        insertCommand.Parameters.AddWithValue("@IDEstado", objUsuarioAudiencia.IDEstado);
                        insertCommand.Parameters.AddWithValue("@IDPais", objUsuarioAudiencia.IDPais);
                        insertCommand.Parameters.AddWithValue("@CP", objUsuarioAudiencia.CP);
                        insertCommand.Parameters.AddWithValue("@Telefono", objUsuarioAudiencia.Telefono);
                        insertCommand.Parameters.AddWithValue("@IDRegion", objUsuarioAudiencia.IDRegion);
                        insertCommand.Parameters.AddWithValue("@IDRuta", objUsuarioAudiencia.IDRuta);
                        insertCommand.Parameters.AddWithValue("@Mza", objUsuarioAudiencia.Mza);
                        insertCommand.Parameters.AddWithValue("@lote", objUsuarioAudiencia.lote);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear la audiencia: {ex.Message}");
            }
        }

        public async Task ModificarAsync(usuarioaudiencia objUsuarioAudiencia)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuarioaudiencia SET IDUsuario = @IDUsuario, IDCalle = @IDCalLe, IDMunicipio = @IDMunicipio, numext = @numext, " +
                                         "numint = @numint, IDColonia = @IDColonia, IDEstado = @IDEstado, IDPais = @IDPais, CP = @CP, Telefono = @Telefono, " +
                                         "IDRegion = @IDRegion, IDRuta = @IDRuta, Mza = @Mza, lote = @lote " +
                                         "WHERE IDUsuaudenicia = @ID";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", objUsuarioAudiencia.IDUsuaudenicia);
                        updateCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioAudiencia.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@IDCalLe", objUsuarioAudiencia.IDCalle);
                        updateCommand.Parameters.AddWithValue("@IDMunicipio", objUsuarioAudiencia.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@numext", objUsuarioAudiencia.numext);
                        updateCommand.Parameters.AddWithValue("@numint", objUsuarioAudiencia.numint);
                        updateCommand.Parameters.AddWithValue("@IDColonia", objUsuarioAudiencia.IDColonia);
                        updateCommand.Parameters.AddWithValue("@IDEstado", objUsuarioAudiencia.IDEstado);
                        updateCommand.Parameters.AddWithValue("@IDPais", objUsuarioAudiencia.IDPais);
                        updateCommand.Parameters.AddWithValue("@CP", objUsuarioAudiencia.CP);
                        updateCommand.Parameters.AddWithValue("@Telefono", objUsuarioAudiencia.Telefono);
                        updateCommand.Parameters.AddWithValue("@IDRegion", objUsuarioAudiencia.IDRegion);
                        updateCommand.Parameters.AddWithValue("@IDRuta", objUsuarioAudiencia.IDRuta);
                        updateCommand.Parameters.AddWithValue("@Mza", objUsuarioAudiencia.Mza);
                        updateCommand.Parameters.AddWithValue("@lote", objUsuarioAudiencia.lote);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar la audiencia: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idUsuaudenicia)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM usuarioaudiencia WHERE IDUsuaudenicia = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idUsuaudenicia);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar la audiencia: {ex.Message}");
            }
        }
    }
}
