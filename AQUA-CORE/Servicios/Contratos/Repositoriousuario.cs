using AQUA_CORE.Models;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuario
    {
        Task CrearAsync(Usuario objUsuario);
        Task<IEnumerable<Usuario>> ObtenerListadoAsync();
        Task<Usuario> ObtenerDetalleAsync(int idUsuario);
        Task ModificarAsync(Usuario objUsuario);
        Task EliminarAsync(int idUsuario);
        Task<Usuario> ObtenerUsuarioPorCuenta(int id);
    }

    public class RepositorioUsuario : IRepositorioUsuario
    {
        private readonly string connectionString;

        public RepositorioUsuario(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Usuario>> ObtenerListadoAsync()
        {
            List<Usuario> listado = new List<Usuario>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuario = new Usuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    IDCalle = (int)reader["IDCalle"],
                                    IDColonia = (int)reader["IDColonia"],
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDGiro = (int)reader["IDGiro"],
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Cp = reader["Cp"]?.ToString(),
                                    Numext = reader["Numext"]?.ToString(),
                                    Numint = reader["Numint"]?.ToString(),
                                    referencias = reader["referencias"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString(),
                                    Telefono2 = reader["Telefono2"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    password = reader["password"]?.ToString() ?? string.Empty,
                                    pregsect = reader["pregsect"]?.ToString(),
                                    ressect = reader["ressect"]?.ToString(),
                                    IDUser = (int)reader["IDUser"],
                                    numlec = reader["numlec"] as int?,
                                    IDRegion = reader["IDRegion"] as int?,
                                    IDRuta = reader["IDRuta"] as int?,
                                    Manzana = reader["Manzana"] as int?,
                                    Lote = reader["Lote"] as int?,
                                    Ubicacion = reader["Ubicacion"] as int?,
                                    IDMatcalle = reader["IDMatcalle"] as int?,
                                    IDMatbanqueta = reader["IDMatbanqueta"] as int?,
                                    Mattoma = reader["Mattoma"] as int?,
                                    altoconsumidor = reader["altoconsumidor"] as int?
                                };
                                listado.Add(objUsuario);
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

        public async Task<Usuario> ObtenerDetalleAsync(int idUsuario)
        {
            Usuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuario WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    IDCalle = (int)reader["IDCalle"],
                                    IDColonia = (int)reader["IDColonia"],
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDGiro = (int)reader["IDGiro"],
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Cp = reader["Cp"]?.ToString(),
                                    Numext = reader["Numext"]?.ToString(),
                                    Numint = reader["Numint"]?.ToString(),
                                    referencias = reader["referencias"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString(),
                                    Telefono2 = reader["Telefono2"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    password = reader["password"]?.ToString() ?? string.Empty,
                                    pregsect = reader["pregsect"]?.ToString(),
                                    ressect = reader["ressect"]?.ToString(),
                                    IDUser = (int)reader["IDUser"],
                                    numlec = reader["numlec"] as int?,
                                    IDRegion = reader["IDRegion"] as int?,
                                    IDRuta = reader["IDRuta"] as int?,
                                    Manzana = reader["Manzana"] as int?,
                                    Lote = reader["Lote"] as int?,
                                    Ubicacion = reader["Ubicacion"] as int?,
                                    IDMatcalle = reader["IDMatcalle"] as int?,
                                    IDMatbanqueta = reader["IDMatbanqueta"] as int?,
                                    Mattoma = reader["Mattoma"] as int?,
                                    altoconsumidor = reader["altoconsumidor"] as int?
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

            return usuario;
        }

        public async Task CrearAsync(Usuario objUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO usuario (cuenta, NOMBRE, IDCalle, IDColonia, IDComunidad, IDMunicipio, IDEstado, IDPais, IDGiro, IDTarifa, Cp, Numext, Numint, referencias, Telefono, Telefono2, email, password, pregsect, ressect, IDUser, numlec, IDRegion, IDRuta, Manzana, Lote, Ubicacion, IDMatcalle, IDMatbanqueta, Mattoma, altoconsumidor) " +
                                         "VALUES (@cuenta, @NOMBRE, @IDCalLe, @IDColonia, @IDComunidad, @IDMunicipio, @IDEstado, @IDPais, @IDGiro, @IDTarifa, @Cp, @Numext, @Numint, @referencias, @Telefono, @Telefono2, @email, @password, @pregsect, @ressect, @IDUser, @numlec, @IDRegion, @IDRuta, @Manzana, @Lote, @Ubicacion, @IDMatcalle, @IDMatbanqueta, @Mattoma, @altoconsumidor)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@cuenta", objUsuario.cuenta);
                        insertCommand.Parameters.AddWithValue("@NOMBRE", objUsuario.NOMBRE);
                        insertCommand.Parameters.AddWithValue("@IDCalLe", objUsuario.IDCalle);
                        insertCommand.Parameters.AddWithValue("@IDColonia", objUsuario.IDColonia);
                        insertCommand.Parameters.AddWithValue("@IDComunidad", objUsuario.IDComunidad);
                        insertCommand.Parameters.AddWithValue("@IDMunicipio", objUsuario.IDMunicipio);
                        insertCommand.Parameters.AddWithValue("@IDEstado", objUsuario.IDEstado);
                        insertCommand.Parameters.AddWithValue("@IDPais", objUsuario.IDPais);
                        insertCommand.Parameters.AddWithValue("@IDGiro", objUsuario.IDGiro);
                        insertCommand.Parameters.AddWithValue("@IDTarifa", objUsuario.IDTarifa);
                        insertCommand.Parameters.AddWithValue("@Cp", objUsuario.Cp);
                        insertCommand.Parameters.AddWithValue("@Numext", objUsuario.Numext);
                        insertCommand.Parameters.AddWithValue("@Numint", objUsuario.Numint);
                        insertCommand.Parameters.AddWithValue("@referencias", objUsuario.referencias);
                        insertCommand.Parameters.AddWithValue("@Telefono", objUsuario.Telefono);
                        insertCommand.Parameters.AddWithValue("@Telefono2", objUsuario.Telefono2);
                        insertCommand.Parameters.AddWithValue("@email", objUsuario.email);
                        insertCommand.Parameters.AddWithValue("@password", objUsuario.password);
                        insertCommand.Parameters.AddWithValue("@pregsect", objUsuario.pregsect);
                        insertCommand.Parameters.AddWithValue("@ressect", objUsuario.ressect);
                        insertCommand.Parameters.AddWithValue("@IDUser", objUsuario.IDUser);
                        insertCommand.Parameters.AddWithValue("@numlec", objUsuario.numlec);
                        insertCommand.Parameters.AddWithValue("@IDRegion", objUsuario.IDRegion);
                        insertCommand.Parameters.AddWithValue("@IDRuta", objUsuario.IDRuta);
                        insertCommand.Parameters.AddWithValue("@Manzana", objUsuario.Manzana);
                        insertCommand.Parameters.AddWithValue("@Lote", objUsuario.Lote);
                        insertCommand.Parameters.AddWithValue("@Ubicacion", objUsuario.Ubicacion);
                        insertCommand.Parameters.AddWithValue("@IDMatcalle", objUsuario.IDMatcalle);
                        insertCommand.Parameters.AddWithValue("@IDMatbanqueta", objUsuario.IDMatbanqueta);
                        insertCommand.Parameters.AddWithValue("@Mattoma", objUsuario.Mattoma);
                        insertCommand.Parameters.AddWithValue("@altoconsumidor", objUsuario.altoconsumidor);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el usuario: {ex.Message}");
            }
        }

        public async Task ModificarAsync(Usuario objUsuario)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuario SET cuenta = @cuenta, NOMBRE = @NOMBRE, IDCalle = @IDCalLe, IDColonia = @IDColonia, IDComunidad = @IDComunidad, " +
                                         "IDMunicipio = @IDMunicipio, IDEstado = @IDEstado, IDPais = @IDPais, IDGiro = @IDGiro, IDTarifa = @IDTarifa, Cp = @Cp, " +
                                         "Numext = @Numext, Numint = @Numint, referencias = @referencias, Telefono = @Telefono, Telefono2 = @Telefono2, " +
                                         "email = @email, password = @password, pregsect = @pregsect, ressect = @ressect, IDUser = @IDUser, numlec = @numlec, " +
                                         "IDRegion = @IDRegion, IDRuta = @IDRuta, Manzana = @Manzana, Lote = @Lote, Ubicacion = @Ubicacion, " +
                                         "IDMatcalle = @IDMatcalle, IDMatbanqueta = @IDMatbanqueta, Mattoma = @Mattoma, altoconsumidor = @altoconsumidor " +
                                         "WHERE IDUsuario = @ID";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@ID", objUsuario.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@cuenta", objUsuario.cuenta);
                        updateCommand.Parameters.AddWithValue("@NOMBRE", objUsuario.NOMBRE);
                        updateCommand.Parameters.AddWithValue("@IDCalLe", objUsuario.IDCalle);
                        updateCommand.Parameters.AddWithValue("@IDColonia", objUsuario.IDColonia);
                        updateCommand.Parameters.AddWithValue("@IDComunidad", objUsuario.IDComunidad);
                        updateCommand.Parameters.AddWithValue("@IDMunicipio", objUsuario.IDMunicipio);
                        updateCommand.Parameters.AddWithValue("@IDEstado", objUsuario.IDEstado);
                        updateCommand.Parameters.AddWithValue("@IDPais", objUsuario.IDPais);
                        updateCommand.Parameters.AddWithValue("@IDGiro", objUsuario.IDGiro);
                        updateCommand.Parameters.AddWithValue("@IDTarifa", objUsuario.IDTarifa);
                        updateCommand.Parameters.AddWithValue("@Cp", objUsuario.Cp);
                        updateCommand.Parameters.AddWithValue("@Numext", objUsuario.Numext);
                        updateCommand.Parameters.AddWithValue("@Numint", objUsuario.Numint);
                        updateCommand.Parameters.AddWithValue("@referencias", objUsuario.referencias);
                        updateCommand.Parameters.AddWithValue("@Telefono", objUsuario.Telefono);
                        updateCommand.Parameters.AddWithValue("@Telefono2", objUsuario.Telefono2);
                        updateCommand.Parameters.AddWithValue("@email", objUsuario.email);
                        updateCommand.Parameters.AddWithValue("@password", objUsuario.password);
                        updateCommand.Parameters.AddWithValue("@pregsect", objUsuario.pregsect);
                        updateCommand.Parameters.AddWithValue("@ressect", objUsuario.ressect);
                        updateCommand.Parameters.AddWithValue("@IDUser", objUsuario.IDUser);
                        updateCommand.Parameters.AddWithValue("@numlec", objUsuario.numlec);
                        updateCommand.Parameters.AddWithValue("@IDRegion", objUsuario.IDRegion);
                        updateCommand.Parameters.AddWithValue("@IDRuta", objUsuario.IDRuta);
                        updateCommand.Parameters.AddWithValue("@Manzana", objUsuario.Manzana);
                        updateCommand.Parameters.AddWithValue("@Lote", objUsuario.Lote);
                        updateCommand.Parameters.AddWithValue("@Ubicacion", objUsuario.Ubicacion);
                        updateCommand.Parameters.AddWithValue("@IDMatcalle", objUsuario.IDMatcalle);
                        updateCommand.Parameters.AddWithValue("@IDMatbanqueta", objUsuario.IDMatbanqueta);
                        updateCommand.Parameters.AddWithValue("@Mattoma", objUsuario.Mattoma);
                        updateCommand.Parameters.AddWithValue("@altoconsumidor", objUsuario.altoconsumidor);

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
                    string deleteQuery = "DELETE FROM usuario WHERE IDUsuario = @IDUsuario";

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

        public async Task<Usuario> ObtenerUsuarioPorCuenta(int idUsuario)
        {
            Usuario usuario = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuario WHERE IDUsuario = @IDUsuario";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@IDUsuario", idUsuario);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuario
                                {
                                    IDUsuario = (int)reader["IDUsuario"],
                                    cuenta = (int)reader["cuenta"],
                                    NOMBRE = reader["NOMBRE"]?.ToString(),
                                    IDCalle = (int)reader["IDCalle"],
                                    IDColonia = (int)reader["IDColonia"],
                                    IDComunidad = (int)reader["IDComunidad"],
                                    IDMunicipio = (int)reader["IDMunicipio"],
                                    IDEstado = (int)reader["IDEstado"],
                                    IDPais = (int)reader["IDPais"],
                                    IDGiro = (int)reader["IDGiro"],
                                    IDTarifa = (int)reader["IDTarifa"],
                                    Cp = reader["Cp"]?.ToString(),
                                    Numext = reader["Numext"]?.ToString(),
                                    Numint = reader["Numint"]?.ToString(),
                                    referencias = reader["referencias"]?.ToString(),
                                    Telefono = reader["Telefono"]?.ToString(),
                                    Telefono2 = reader["Telefono2"]?.ToString(),
                                    email = reader["email"]?.ToString(),
                                    password = reader["password"]?.ToString() ?? string.Empty,
                                    pregsect = reader["pregsect"]?.ToString(),
                                    ressect = reader["ressect"]?.ToString(),
                                    IDUser = (int)reader["IDUser"],
                                    numlec = reader["numlec"] as int?,
                                    IDRegion = reader["IDRegion"] as int?,
                                    IDRuta = reader["IDRuta"] as int?,
                                    Manzana = reader["Manzana"] as int?,
                                    Lote = reader["Lote"] as int?,
                                    Ubicacion = reader["Ubicacion"] as int?,
                                    IDMatcalle = reader["IDMatcalle"] as int?,
                                    IDMatbanqueta = reader["IDMatbanqueta"] as int?,
                                    Mattoma = reader["Mattoma"] as int?,
                                    altoconsumidor = reader["altoconsumidor"] as int?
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

            return usuario;
        }
    }
}
