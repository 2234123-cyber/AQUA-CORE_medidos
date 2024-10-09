using AQUA_CORE.Models;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuarioMedidorCambio
    {
        Task CrearAsync(usuariomedidorcambio objUsuarioMedidorCambio);
        Task<IEnumerable<usuariomedidorcambio>> ObtenerListadoAsync();
        Task<usuariomedidorcambio> ObtenerDetalleAsync(int idUsuMed);
        Task ModificarAsync(usuariomedidorcambio objUsuarioMedidorCambio);
        Task EliminarAsync(int idUsuMed);
    }

    public class RepositorioUsuarioMedidorCambio : IRepositorioUsuarioMedidorCambio
    {
        private readonly string connectionString;

        public RepositorioUsuarioMedidorCambio(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<usuariomedidorcambio>> ObtenerListadoAsync()
        {
            List<usuariomedidorcambio> listado = new List<usuariomedidorcambio>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariomedidorcambio"; // Reemplaza con el nombre de tu tabla

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var objUsuarioMedidorCambio = new usuariomedidorcambio
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    CUENTA = reader["CUENTA"]?.ToString(),
                                    NumLec = reader["NumLec"]?.ToString(),
                                    nodemedidorAnterior = reader["nodemedidorAnterior"]?.ToString(),
                                    idmarcaAnterior = reader["idmarcaAnterior"]?.ToString(),
                                    modelomedidorAnterior = (int)reader["modelomedidorAnterior"],
                                    annofabricacionAnterior = reader["annofabricacionAnterior"]?.ToString(),
                                    id_DiametroAnterior = (int)reader["id_DiametroAnterior"],
                                    EstadoMedidorAnterior = (int)reader["EstadoMedidorAnterior"],
                                    UltimaLectura = (int)reader["UltimaLectura"],
                                    idmarca = reader["idmarca"]?.ToString(),
                                    modelomedidor = (int)reader["modelomedidor"],
                                    annofabricacion = (int)reader["annofabricacion"],
                                    id_Diametro = (int)reader["id_Diametro"],
                                    EstadoMedidor = (int)reader["EstadoMedidor"],
                                    diametrotoma = reader["diametrotoma"]?.ToString(),
                                    fecha_Cambio = (int)reader["fecha_Cambio"],
                                    Motivo_Cambio = (int)reader["Motivo_Cambio"],
                                    LecturaInicial = (int)reader["LecturaInicial"],
                                    NoOrden = (int)reader["NoOrden"],
                                    IDUser = (int)reader["IDUser"]
                                };
                                listado.Add(objUsuarioMedidorCambio);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado de cambios de medidores: {ex.Message}");
            }

            return listado;
        }

        public async Task<usuariomedidorcambio> ObtenerDetalleAsync(int idUsuMed)
        {
            usuariomedidorcambio usuarioMedidorCambio = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM usuariomedidorcambio WHERE IDUsuMed = @ID";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@ID", idUsuMed);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuarioMedidorCambio = new usuariomedidorcambio
                                {
                                    IDUsuMed = (int)reader["IDUsuMed"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    CUENTA = reader["CUENTA"]?.ToString(),
                                    NumLec = reader["NumLec"]?.ToString(),
                                    nodemedidorAnterior = reader["nodemedidorAnterior"]?.ToString(),
                                    idmarcaAnterior = reader["idmarcaAnterior"]?.ToString(),
                                    modelomedidorAnterior = (int)reader["modelomedidorAnterior"],
                                    annofabricacionAnterior = reader["annofabricacionAnterior"]?.ToString(),
                                    id_DiametroAnterior = (int)reader["id_DiametroAnterior"],
                                    EstadoMedidorAnterior = (int)reader["EstadoMedidorAnterior"],
                                    UltimaLectura = (int)reader["UltimaLectura"],
                                    idmarca = reader["idmarca"]?.ToString(),
                                    modelomedidor = (int)reader["modelomedidor"],
                                    annofabricacion = (int)reader["annofabricacion"],
                                    id_Diametro = (int)reader["id_Diametro"],
                                    EstadoMedidor = (int)reader["EstadoMedidor"],
                                    diametrotoma = reader["diametrotoma"]?.ToString(),
                                    fecha_Cambio = (int)reader["fecha_Cambio"],
                                    Motivo_Cambio = (int)reader["Motivo_Cambio"],
                                    LecturaInicial = (int)reader["LecturaInicial"],
                                    NoOrden = (int)reader["NoOrden"],
                                    IDUser = (int)reader["IDUser"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle del cambio de medidor: {ex.Message}");
            }

            return usuarioMedidorCambio;
        }

        public async Task CrearAsync(usuariomedidorcambio objUsuarioMedidorCambio)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO usuariomedidorcambio (IDUsuario, CUENTA, NumLec, nodemedidorAnterior, idmarcaAnterior, modelomedidorAnterior, " +
                                         "annofabricacionAnterior, id_DiametroAnterior, EstadoMedidorAnterior, UltimaLectura, idmarca, modelomedidor, " +
                                         "annofabricacion, id_Diametro, EstadoMedidor, diametrotoma, fecha_Cambio, Motivo_Cambio, LecturaInicial, NoOrden, IDUser) " +
                                         "VALUES (@IDUsuario, @CUENTA, @NumLec, @nodemedidorAnterior, @idmarcaAnterior, @modelomedidorAnterior, " +
                                         "@annofabricacionAnterior, @id_DiametroAnterior, @EstadoMedidorAnterior, @UltimaLectura, @idmarca, @modelomedidor, " +
                                         "@annofabricacion, @id_Diametro, @EstadoMedidor, @diametrotoma, @fecha_Cambio, @Motivo_Cambio, @LecturaInicial, @NoOrden, @IDUser)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioMedidorCambio.IDUsuario);
                        insertCommand.Parameters.AddWithValue("@CUENTA", objUsuarioMedidorCambio.CUENTA);
                        insertCommand.Parameters.AddWithValue("@NumLec", objUsuarioMedidorCambio.NumLec);
                        insertCommand.Parameters.AddWithValue("@nodemedidorAnterior", objUsuarioMedidorCambio.nodemedidorAnterior);
                        insertCommand.Parameters.AddWithValue("@idmarcaAnterior", objUsuarioMedidorCambio.idmarcaAnterior);
                        insertCommand.Parameters.AddWithValue("@modelomedidorAnterior", objUsuarioMedidorCambio.modelomedidorAnterior);
                        insertCommand.Parameters.AddWithValue("@annofabricacionAnterior", objUsuarioMedidorCambio.annofabricacionAnterior);
                        insertCommand.Parameters.AddWithValue("@id_DiametroAnterior", objUsuarioMedidorCambio.id_DiametroAnterior);
                        insertCommand.Parameters.AddWithValue("@EstadoMedidorAnterior", objUsuarioMedidorCambio.EstadoMedidorAnterior);
                        insertCommand.Parameters.AddWithValue("@UltimaLectura", objUsuarioMedidorCambio.UltimaLectura);
                        insertCommand.Parameters.AddWithValue("@idmarca", objUsuarioMedidorCambio.idmarca);
                        insertCommand.Parameters.AddWithValue("@modelomedidor", objUsuarioMedidorCambio.modelomedidor);
                        insertCommand.Parameters.AddWithValue("@annofabricacion", objUsuarioMedidorCambio.annofabricacion);
                        insertCommand.Parameters.AddWithValue("@id_Diametro", objUsuarioMedidorCambio.id_Diametro);
                        insertCommand.Parameters.AddWithValue("@EstadoMedidor", objUsuarioMedidorCambio.EstadoMedidor);
                        insertCommand.Parameters.AddWithValue("@diametrotoma", objUsuarioMedidorCambio.diametrotoma);
                        insertCommand.Parameters.AddWithValue("@fecha_Cambio", objUsuarioMedidorCambio.fecha_Cambio);
                        insertCommand.Parameters.AddWithValue("@Motivo_Cambio", objUsuarioMedidorCambio.Motivo_Cambio);
                        insertCommand.Parameters.AddWithValue("@LecturaInicial", objUsuarioMedidorCambio.LecturaInicial);
                        insertCommand.Parameters.AddWithValue("@NoOrden", objUsuarioMedidorCambio.NoOrden);
                        insertCommand.Parameters.AddWithValue("@IDUser", objUsuarioMedidorCambio.IDUser);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el cambio de medidor: {ex.Message}");
            }
        }

        public async Task ModificarAsync(usuariomedidorcambio objUsuarioMedidorCambio)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE usuariomedidorcambio SET IDUsuario = @IDUsuario, CUENTA = @CUENTA, NumLec = @NumLec, " +
                                         "nodemedidorAnterior = @nodemedidorAnterior, idmarcaAnterior = @idmarcaAnterior, modelomedidorAnterior = @modelomedidorAnterior, " +
                                         "annofabricacionAnterior = @annofabricacionAnterior, id_DiametroAnterior = @id_DiametroAnterior, EstadoMedidorAnterior = @EstadoMedidorAnterior, " +
                                         "UltimaLectura = @UltimaLectura, idmarca = @idmarca, modelomedidor = @modelomedidor, " +
                                         "annofabricacion = @annofabricacion, id_Diametro = @id_Diametro, EstadoMedidor = @EstadoMedidor, " +
                                         "diametrotoma = @diametrotoma, fecha_Cambio = @fecha_Cambio, Motivo_Cambio = @Motivo_Cambio, " +
                                         "LecturaInicial = @LecturaInicial, NoOrden = @NoOrden, IDUser = @IDUser WHERE IDUsuMed = @IDUsuMed";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@IDUsuMed", objUsuarioMedidorCambio.IDUsuMed);
                        updateCommand.Parameters.AddWithValue("@IDUsuario", objUsuarioMedidorCambio.IDUsuario);
                        updateCommand.Parameters.AddWithValue("@CUENTA", objUsuarioMedidorCambio.CUENTA);
                        updateCommand.Parameters.AddWithValue("@NumLec", objUsuarioMedidorCambio.NumLec);
                        updateCommand.Parameters.AddWithValue("@nodemedidorAnterior", objUsuarioMedidorCambio.nodemedidorAnterior);
                        updateCommand.Parameters.AddWithValue("@idmarcaAnterior", objUsuarioMedidorCambio.idmarcaAnterior);
                        updateCommand.Parameters.AddWithValue("@modelomedidorAnterior", objUsuarioMedidorCambio.modelomedidorAnterior);
                        updateCommand.Parameters.AddWithValue("@annofabricacionAnterior", objUsuarioMedidorCambio.annofabricacionAnterior);
                        updateCommand.Parameters.AddWithValue("@id_DiametroAnterior", objUsuarioMedidorCambio.id_DiametroAnterior);
                        updateCommand.Parameters.AddWithValue("@EstadoMedidorAnterior", objUsuarioMedidorCambio.EstadoMedidorAnterior);
                        updateCommand.Parameters.AddWithValue("@UltimaLectura", objUsuarioMedidorCambio.UltimaLectura);
                        updateCommand.Parameters.AddWithValue("@idmarca", objUsuarioMedidorCambio.idmarca);
                        updateCommand.Parameters.AddWithValue("@modelomedidor", objUsuarioMedidorCambio.modelomedidor);
                        updateCommand.Parameters.AddWithValue("@annofabricacion", objUsuarioMedidorCambio.annofabricacion);
                        updateCommand.Parameters.AddWithValue("@id_Diametro", objUsuarioMedidorCambio.id_Diametro);
                        updateCommand.Parameters.AddWithValue("@EstadoMedidor", objUsuarioMedidorCambio.EstadoMedidor);
                        updateCommand.Parameters.AddWithValue("@diametrotoma", objUsuarioMedidorCambio.diametrotoma);
                        updateCommand.Parameters.AddWithValue("@fecha_Cambio", objUsuarioMedidorCambio.fecha_Cambio);
                        updateCommand.Parameters.AddWithValue("@Motivo_Cambio", objUsuarioMedidorCambio.Motivo_Cambio);
                        updateCommand.Parameters.AddWithValue("@LecturaInicial", objUsuarioMedidorCambio.LecturaInicial);
                        updateCommand.Parameters.AddWithValue("@NoOrden", objUsuarioMedidorCambio.NoOrden);
                        updateCommand.Parameters.AddWithValue("@IDUser", objUsuarioMedidorCambio.IDUser);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al modificar el cambio de medidor: {ex.Message}");
            }
        }

        public async Task EliminarAsync(int idUsuMed)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string deleteQuery = "DELETE FROM usuariomedidorcambio WHERE IDUsuMed = @ID";

                    using (var deleteCommand = new MySqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ID", idUsuMed);
                        await deleteCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el cambio de medidor: {ex.Message}");
            }
        }
    }
}
