using AQUA_CORE.Models.Padron;
using AQUA_CORE.Models.Solicitud;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioVUsuario
    {
        Task CrearAsync(VUsuario objVUsuario);
        Task<IEnumerable<VUsuario>> ObtenerListadoAsync();
        Task<VUsuario> ObtenerDetalleAsync(int idUsuario);
        Task ModificarAsync(VUsuario objVUsuario);
        Task EliminarAsync(int idUsuario);

    }

    public class RepositorioVUsuario : IRepositorioVUsuario
    {
        private readonly string connectionString;

        public RepositorioVUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<VUsuario>> ObtenerListadoAsync()
        {
            List<VUsuario> listado = new List<VUsuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM VUsuario limit 100"; // Reemplaza con el nombre de tu vista o tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objVUsuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    IDCalle = (int)reader["IDCalle"],
                                    Nombres = reader["Nombres"]?.ToString(),
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"]?.ToString(),
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"]?.ToString(),
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"]?.ToString(),
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"]?.ToString(),
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"]?.ToString(),
                                    Cp = reader["Cp"]?.ToString(),
                                    numext = reader["numext"]?.ToString(),
                                    numint = reader["numint"]?.ToString(),
                                    referencias = reader["referencias"]?.ToString(),
                                    telefono = reader["telefono"]?.ToString(),
                                    TELEFONO2 = reader["TELEFONO2"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    password = reader["password"]?.ToString(),
                                    pregsect = reader["pregsect"]?.ToString(),
                                    ASressect = reader["ASressect"]?.ToString(),
                                    IDUser = (int)reader["IDUser"],
                                    numlec = (int)reader["numlec"],
                                    Numlec = (int)reader["Numlec"]
                                };
                                listado.Add(objVUsuario);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de usuarios: {ex.Message}");
            }

            return listado;
        }

        public async Task<VUsuario> ObtenerDetalleAsync(int idUsuario)
        {
            VUsuario vUsuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM VUsuario WHERE IDUsuario = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                vUsuario = new VUsuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    IDCalle = (int)reader["IDCalle"],
                                    Nombres = reader["Nombres"]?.ToString(),
                                    IDColonia = (int)reader["IDColonia"],
                                    NombreAsentamiento = reader["NombreAsentamiento"]?.ToString(),
                                    IDComunidad = (int)reader["IDComunidad"],
                                    Comunidad = reader["Comunidad"]?.ToString(),
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    Descripcion = reader["Descripcion"]?.ToString(),
                                    IDEstado = (int)reader["IDEstado"],
                                    Estado = reader["Estado"]?.ToString(),
                                    IDPais = (int)reader["IDPais"],
                                    Pais = reader["Pais"]?.ToString(),
                                    Cp = reader["Cp"]?.ToString(),
                                    numext = reader["numext"]?.ToString(),
                                    numint = reader["numint"]?.ToString(),
                                    referencias = reader["referencias"]?.ToString(),
                                    telefono = reader["telefono"]?.ToString(),
                                    TELEFONO2 = reader["TELEFONO2"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    password = reader["password"]?.ToString(),
                                    pregsect = reader["pregsect"]?.ToString(),
                                    ASressect = reader["ASressect"]?.ToString(),
                                    IDUser = (int)reader["IDUser"],
                                    numlec = (int)reader["numlec"],
                                    Numlec = (int)reader["Numlec"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del usuario: {ex.Message}");
            }

            return vUsuario;
        }

        public async Task CrearAsync(VUsuario objVUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO VUsuario (cuenta, NOMBRE, IDCalle, Nombres, IDColonia, NombreAsentamiento, " +
                                         "IDComunidad, Comunidad, IDMunicipio, Descripcion, IDEstado, Estado, IDPais, Pais, Cp, " +
                                         "numext, numint, referencias, telefono, TELEFONO2, email, password, pregsect, ASressect, IDUser, numlec) " +
                                         "VALUES (@cuenta, @NOMBRE, @IDCalle, @Nombres, @IDColonia, @NombreAsentamiento, " +
                                         "@IDComunidad, @Comunidad, @IDMunicipio, @Descripcion, @IDEstado, @Estado, @IDPais, @Pais, @Cp, " +
                                         "@numext, @numint, @referencias, @telefono, @TELEFONO2, @email, @password, @pregsect, @ASressect, @IDUser, @numlec)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@cuenta", objVUsuario.cuenta);
                        insertCommand.Parameters.AddWithValue("@NOMBRE", objVUsuario.NOMBRE);
                        insertCommand.Parameters.AddWithValue("@IDCalle", objVUsuario.IDCalle);
                        insertCommand.Parameters.AddWithValue("@Nombres", objVUsuario.Nombres);
                        insertCommand.Parameters.AddWithValue("@IDColonia", objVUsuario.IDColonia);
                        insertCommand.Parameters.AddWithValue("@NombreAsentamiento", objVUsuario.NombreAsentamiento);
                        insertCommand.Parameters.AddWithValue("@IDComunidad", objVUsuario.IDComunidad);
                        insertCommand.Parameters.AddWithValue("@Comunidad", objVUsuario.Comunidad);
                        insertCommand.Parameters.AddWithValue("@IDMunicipio", objVUsuario.IDMunicipio);
                        insertCommand.Parameters.AddWithValue("@Descripcion", objVUsuario.Descripcion);
                        insertCommand.Parameters.AddWithValue("@IDEstado", objVUsuario.IDEstado);
                        insertCommand.Parameters.AddWithValue("@Estado", objVUsuario.Estado);
                        insertCommand.Parameters.AddWithValue("@IDPais", objVUsuario.IDPais);
                        insertCommand.Parameters.AddWithValue("@Pais", objVUsuario.Pais);
                        insertCommand.Parameters.AddWithValue("@Cp", objVUsuario.Cp);
                        insertCommand.Parameters.AddWithValue("@numext", objVUsuario.numext);
                        insertCommand.Parameters.AddWithValue("@numint", objVUsuario.numint);
                        insertCommand.Parameters.AddWithValue("@referencias", objVUsuario.referencias);
                        insertCommand.Parameters.AddWithValue("@telefono", objVUsuario.telefono);
                        insertCommand.Parameters.AddWithValue("@TELEFONO2", objVUsuario.TELEFONO2);
                        insertCommand.Parameters.AddWithValue("@email", objVUsuario.email);
                        insertCommand.Parameters.AddWithValue("@password", objVUsuario.password);
                        insertCommand.Parameters.AddWithValue("@pregsect", objVUsuario.pregsect);
                        insertCommand.Parameters.AddWithValue("@ASressect", objVUsuario.ASressect);
                        insertCommand.Parameters.AddWithValue("@IDUser", objVUsuario.IDUser);
                        insertCommand.Parameters.AddWithValue("@numlec", objVUsuario.numlec);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el usuario: {ex.Message}");
            }
        }

        public async Task ModificarAsync(VUsuario objVUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE VUsuario SET cuenta = @cuenta, NOMBRE = @NOMBRE, IDCalle = @IDCalle, " +
                                         "Nombres = @Nombres, IDColonia = @IDColonia, NombreAsentamiento = @NombreAsentamiento, " +
                                         "IDComunidad = @IDComunidad, Comunidad = @Comunidad, IDMunicipio = @IDMunicipio, " +
                                         "Descripcion = @Descripcion, IDEstado = @IDEstado, Estado = @Estado, IDPais = @IDPais, " +
                                         "Pais = @Pais, Cp = @Cp, numext = @numext, numint = @numint, referencias = @referencias, " +
                                         "telefono = @telefono, TELEFONO2 = @TELEFONO2, email = @email, password = @password, " +
                                         "pregsect = @pregsect, ASressect = @ASressect, numlec = @numlec " +
                                         "WHERE IDUsuario = @IDUsuario";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuario", objVUsuario.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@cuenta", objVUsuario.cuenta);
                        updateCommand.Parameters.AddWithValue("@NOMBRE", objVUsuario.NOMBRE);
                        updateCommand.Parameters.AddWithValue("@IDCalle", objVUsuario.IDCalle);
                        updateCommand.Parameters.AddWithValue("@Nombres", objVUsuario.Nombres);
                        updateCommand.Parameters.AddWithValue("@IDColonia", objVUsuario.IDColonia);
                        updateCommand.Parameters.AddWithValue("@NombreAsentamiento", objVUsuario.NombreAsentamiento);
                        updateCommand.Parameters.AddWithValue("@IDComunidad", objVUsuario.IDComunidad);
                        updateCommand.Parameters.AddWithValue("@Comunidad", objVUsuario.Comunidad);
                        updateCommand.Parameters.AddWithValue("@IDMunicipio", objVUsuario.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@Descripcion", objVUsuario.Descripcion);
                        updateCommand.Parameters.AddWithValue("@IDEstado", objVUsuario.IDEstado);
                        updateCommand.Parameters.AddWithValue("@Estado", objVUsuario.Estado);
                        updateCommand.Parameters.AddWithValue("@IDPais", objVUsuario.IDPais);
                        updateCommand.Parameters.AddWithValue("@Pais", objVUsuario.Pais);
                        updateCommand.Parameters.AddWithValue("@Cp", objVUsuario.Cp);
                        updateCommand.Parameters.AddWithValue("@numext", objVUsuario.numext);
                        updateCommand.Parameters.AddWithValue("@numint", objVUsuario.numint);
                        updateCommand.Parameters.AddWithValue("@referencias", objVUsuario.referencias);
                        updateCommand.Parameters.AddWithValue("@telefono", objVUsuario.telefono);
                        updateCommand.Parameters.AddWithValue("@TELEFONO2", objVUsuario.TELEFONO2);
                        updateCommand.Parameters.AddWithValue("@email", objVUsuario.email);
                        updateCommand.Parameters.AddWithValue("@password", objVUsuario.password);
                        updateCommand.Parameters.AddWithValue("@pregsect", objVUsuario.pregsect);
                        updateCommand.Parameters.AddWithValue("@ASressect", objVUsuario.ASressect);
                        updateCommand.Parameters.AddWithValue("@numlec", objVUsuario.numlec);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el usuario: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM VUsuario WHERE IDUsuario = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idUsuario);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el usuario: {ex.Message}");
            }
        }
    }
}






