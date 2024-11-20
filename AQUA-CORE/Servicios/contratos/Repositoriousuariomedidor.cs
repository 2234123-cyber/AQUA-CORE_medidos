using AQUA_CORE.Models;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuarioMedidor
    {
        Task CrearAsync(usuariomedidor objUsuarioMedidor);
        Task<IEnumerable<usuariomedidor>> ObtenerListadoAsync();
        Task<usuariomedidor> ObtenerDetalleAsync(int idUsuMed);
        Task ModificarAsync(usuariomedidor objUsuarioMedidor);
        Task EliminarAsync(int idUsuMed);
        Task<usuariomedidor> ObtenerPorIDUsuarioAsync(int IDUsuario);
    }

    public class RepositorioUsuarioMedidor : IRepositorioUsuarioMedidor
    {
        private readonly string connectionString;

        public RepositorioUsuarioMedidor(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<usuariomedidor>> ObtenerListadoAsync()
        {
            List<usuariomedidor> listado = new List<usuariomedidor>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariomedidor";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuarioMedidor = new usuariomedidor
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                   
                                    nodemedidor =(string) reader["nodemedidor"],
                                    idmarca = (int) reader["idmarca"],
                                   
                                    id_Diametro =(int) reader["id_Diametro"],
                                    EstadoMedidor = (string)reader["EstadoMedidor"],
                                   
                                    ubmedidor =(int) reader["ubmedidor"],
                                   
                                    IDUser = (string)reader["IDUser"]
                                };
                                listado.Add(objUsuarioMedidor);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios medidores: {ex.Message}");
            }

            return listado;
        }

        public async Task<usuariomedidor> ObtenerDetalleAsync(int IdUsuario)
        {
            usuariomedidor usuarioMedidor = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariomedidor WHERE IDUSario = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", IdUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuarioMedidor = new usuariomedidor
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    idmarca = (int)reader["idmarca"],
                                    nodemedidor = reader["nodemedidor"] as string,
                                    id_Diametro = (int)reader["id_Diametro"],
                                    EstadoMedidor = reader["EstadoMedidor"] as string,
                                    ubmedidor = (int)reader["ubmedidor"],
                                    IDUser = reader["IDUser"] as string,
                                    //nodemedidor = reader["nodemedidor"]?.ToString(),
                                    //idmarca = reader["idmarca"]?.ToString(),
                                   
                                   
                                    //id_Diametro = reader["id_Diametro"]?.ToString(),
                                    //EstadoMedidor = reader["EstadoMedidor"].ToString(),
                                   
                                    //ubmedidor =(int) reader["ubmedidor"],
                                   
                                    //IDUser = (string)reader["IDUser"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del medidor: {ex.Message}");
            }

            return usuarioMedidor;
        }

        public async Task CrearAsync(usuariomedidor objUsuarioMedidor)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO usuariomedidor (IDUsuario, idmarca, nodemedidor, id_Diametro, EstadoMedidor, ubmedidor, IDUser) " +
                                         "VALUES (@IDUsuario, @idmarca, @nodemedidor, @id_Diametro, @EstadoMedidor, @ubmedidor, @IDUser)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        
                        insertCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioMedidor.IDUsuario);
                        insertCommand.Parameters.AddWithValue("@idmarca", objUsuarioMedidor.idmarca);
                        insertCommand.Parameters.AddWithValue("@nodemedidor", objUsuarioMedidor.nodemedidor);
                        insertCommand.Parameters.AddWithValue("@id_Diametro", objUsuarioMedidor.id_Diametro);
                        insertCommand.Parameters.AddWithValue("@EstadoMedidor", objUsuarioMedidor.EstadoMedidor);
                        insertCommand.Parameters.AddWithValue("@ubmedidor", objUsuarioMedidor.ubmedidor);
                        insertCommand.Parameters.AddWithValue("@IDUser", objUsuarioMedidor.IDUser);
                        //insertCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioMedidor.IDUsuario);
                        //insertCommand.Parameters.AddWithValue("@CUENTA", objUsuarioMedidor.CUENTA);
                        //insertCommand.Parameters.AddWithValue("@NumLec", objUsuarioMedidor.NumLec);
                        //insertCommand.Parameters.AddWithValue("@nodemedidor", objUsuarioMedidor.nodemedidor);
                        //insertCommand.Parameters.AddWithValue("@idmarca", objUsuarioMedidor.idmarca);
                        //insertCommand.Parameters.AddWithValue("@modelomedidor", objUsuarioMedidor.modelomedidor);
                        //insertCommand.Parameters.AddWithValue("@annofabricacion", objUsuarioMedidor.annofabricacion);
                        //insertCommand.Parameters.AddWithValue("@id_Diametro", objUsuarioMedidor.id_Diametro);
                        //insertCommand.Parameters.AddWithValue("@EstadoMedidor", objUsuarioMedidor.EstadoMedidor);
                        //insertCommand.Parameters.AddWithValue("@diametrotoma", objUsuarioMedidor.diametrotoma);
                        //insertCommand.Parameters.AddWithValue("@ubmedidor", objUsuarioMedidor.ubmedidor);
                        //insertCommand.Parameters.AddWithValue("@CamMed", objUsuarioMedidor.CamMed);
                        //insertCommand.Parameters.AddWithValue("@IDUser", objUsuarioMedidor.IDUser);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el medidor: {ex.Message}");
            }
        }

        public async Task<usuariomedidor> ObtenerPorIDUsuarioAsync(int IDUsuario)
        {
            usuariomedidor usuarioMedidor = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariomedidor WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", IDUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuarioMedidor = new usuariomedidor
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    idmarca = (int)reader["idmarca"],
                                    nodemedidor = reader["nodemedidor"] as string,
                                    id_Diametro = (int)reader["id_Diametro"],
                                    EstadoMedidor = reader["EstadoMedidor"] as string,
                                    ubmedidor = (int)reader["ubmedidor"],
                                    IDUser = reader["IDUser"] as string
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle de UsuarioMedidor: {ex.Message}");
            }

            return usuarioMedidor;
        }


        public async Task ModificarAsync(usuariomedidor objUsuarioMedidor)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuariomedidor SET IDUsuario = @IDUsuario, idmarca = @idmarca, nodemedidor = @nodemedidor, " +
                                         "id_Diametro = @id_Diametro, EstadoMedidor = @EstadoMedidor, ubmedidor = @ubmedidor, IDUser = @IDUser " +
                                         "WHERE IDUsuMed = @IDUsuMed";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuMed", objUsuarioMedidor.IDUsuMed);
                        updateCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioMedidor.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@idmarca", objUsuarioMedidor.idmarca);
                        updateCommand.Parameters.AddWithValue("@nodemedidor", objUsuarioMedidor.nodemedidor);
                        updateCommand.Parameters.AddWithValue("@id_Diametro", objUsuarioMedidor.id_Diametro);
                        updateCommand.Parameters.AddWithValue("@EstadoMedidor", objUsuarioMedidor.EstadoMedidor);
                        updateCommand.Parameters.AddWithValue("@ubmedidor", objUsuarioMedidor.ubmedidor);
                        updateCommand.Parameters.AddWithValue("@IDUser", objUsuarioMedidor.IDUser);
                        //updateCommand.Parameters.AddWithValue("@ID", objUsuarioMedidor.IDUsuMed);
                        //updateCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioMedidor.IDUsuario);
                        //updateCommand.Parameters.AddWithValue("@CUENTA", objUsuarioMedidor.CUENTA);
                        //updateCommand.Parameters.AddWithValue("@NumLec", objUsuarioMedidor.NumLec);
                        //updateCommand.Parameters.AddWithValue("@nodemedidor", objUsuarioMedidor.nodemedidor);
                        //updateCommand.Parameters.AddWithValue("@idmarca", objUsuarioMedidor.idmarca);
                        //updateCommand.Parameters.AddWithValue("@modelomedidor", objUsuarioMedidor.modelomedidor);
                        //updateCommand.Parameters.AddWithValue("@annofabricacion", objUsuarioMedidor.annofabricacion);
                        //updateCommand.Parameters.AddWithValue("@id_Diametro", objUsuarioMedidor.id_Diametro);
                        //updateCommand.Parameters.AddWithValue("@EstadoMedidor", objUsuarioMedidor.EstadoMedidor);
                        //updateCommand.Parameters.AddWithValue("@diametrotoma", objUsuarioMedidor.diametrotoma);
                        //updateCommand.Parameters.AddWithValue("@ubmedidor", objUsuarioMedidor.ubmedidor);
                        //updateCommand.Parameters.AddWithValue("@CamMed", objUsuarioMedidor.CamMed);
                        //updateCommand.Parameters.AddWithValue("@IDUser", objUsuarioMedidor.IDUser);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el medidor: {ex.Message}");
            }
        }


        public async Task EliminarAsync(int idUsuMed)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM usuariomedidor WHERE IDUsuMed = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idUsuMed);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el medidor: {ex.Message}");
            }
        }
    }
}
