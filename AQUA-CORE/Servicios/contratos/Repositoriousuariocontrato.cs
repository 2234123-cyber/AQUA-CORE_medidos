using AQUA_CORE.Models;
using MySqlConnector;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioUsuarioContrato
    {
        Task CrearAsync(usuariocontrato objUsuarioContrato);
        Task<IEnumerable<usuariocontrato>> ObtenerListado();
        Task<usuariocontrato> ObtenerDetalleAsync(int clave);
        Task ModificarAsync(usuariocontrato objUsuarioContrato);
        Task EliminarAsync(int clave);
    }

    public class RepositorioUsuarioContrato : IRepositorioUsuarioContrato
    {
        private readonly string connectionString;

        public RepositorioUsuarioContrato(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(usuariocontrato objUsuarioContrato)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string insertQuery = "INSERT INTO usuariocontrato (IDUsuario, CUENTA, cuentaAnterior, ContratoAgua, estado, IDEstadopredio, IDTipousuario, IDFormaServicio, solicitadopor, parentesco, seiden, Caracter, fechaalta, fechainst, sector, capcisterna, captinaco, capalberca, alcantarillado, Saneamiento, Mostrar, cargoContrato, GestCob, RegGis, fechacontratorden, gasto_cob, Nopersonas, IDUser, pro_anual) VALUES (@IDUsuario, @CUENTA, @cuentaAnterior, @ContratoAgua, @estado, @IDEstadopredio, @IDTipousuario, @IDFormaServicio, @solicitadopor, @parentesco, @seiden, @Caracter, @fechaalta, @fechainst, @sector, @capcisterna, @captinaco, @capalberca, @alcantarillado, @Saneamiento, @Mostrar, @cargoContrato, @GestCob, @RegGis, @fechacontratorden, @gasto_cob, @Nopersonas, @IDUser, @pro_anual)";

                using (var command = new MySqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@IDUsuario", objUsuarioContrato.IDUsuario);
                    command.Parameters.AddWithValue("@CUENTA", objUsuarioContrato.CUENTA);
                    command.Parameters.AddWithValue("@cuentaAnterior", objUsuarioContrato.cuentaAnterior);
                    command.Parameters.AddWithValue("@ContratoAgua", objUsuarioContrato.ContratoAgua);
                    command.Parameters.AddWithValue("@estado", objUsuarioContrato.estado);
                    command.Parameters.AddWithValue("@IDEstadopredio", objUsuarioContrato.IDEstadopredio);
                    command.Parameters.AddWithValue("@IDTipousuario", objUsuarioContrato.IDTipousuario);
                    command.Parameters.AddWithValue("@IDFormaServicio", objUsuarioContrato.IDFormaServicio);
                    command.Parameters.AddWithValue("@solicitadopor", objUsuarioContrato.solicitadopor);
                    command.Parameters.AddWithValue("@parentesco", objUsuarioContrato.parentesco);
                    command.Parameters.AddWithValue("@seiden", objUsuarioContrato.seiden);
                    command.Parameters.AddWithValue("@Caracter", objUsuarioContrato.Caracter);
                    command.Parameters.AddWithValue("@fechaalta", objUsuarioContrato.fechaalta);
                    command.Parameters.AddWithValue("@fechainst", objUsuarioContrato.fechainst);
                    command.Parameters.AddWithValue("@sector", objUsuarioContrato.sector);
                    command.Parameters.AddWithValue("@capcisterna", objUsuarioContrato.capcisterna);
                    command.Parameters.AddWithValue("@captinaco", objUsuarioContrato.captinaco);
                    command.Parameters.AddWithValue("@capalberca", objUsuarioContrato.capalberca);
                    command.Parameters.AddWithValue("@alcantarillado", objUsuarioContrato.alcantarillado);
                    command.Parameters.AddWithValue("@Saneamiento", objUsuarioContrato.Saneamiento);
                    command.Parameters.AddWithValue("@Mostrar", objUsuarioContrato.Mostrar);
                    command.Parameters.AddWithValue("@cargoContrato", objUsuarioContrato.cargoContrato);
                    command.Parameters.AddWithValue("@GestCob", objUsuarioContrato.GestCob);
                    command.Parameters.AddWithValue("@RegGis", objUsuarioContrato.RegGis);
                    command.Parameters.AddWithValue("@fechacontratorden", objUsuarioContrato.fechacontratorden);
                    command.Parameters.AddWithValue("@gasto_cob", objUsuarioContrato.gasto_cob);
                    command.Parameters.AddWithValue("@Nopersonas", objUsuarioContrato.Nopersonas);
                    command.Parameters.AddWithValue("@IDUser", objUsuarioContrato.IDUser);
                    command.Parameters.AddWithValue("@pro_anual", objUsuarioContrato.pro_anual);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<usuariocontrato>> ObtenerListado()
        {
            List<usuariocontrato> listado = new List<usuariocontrato>();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM usuariocontrato";

                    using (var command = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var usuarioContrato = new usuariocontrato
                                {
                                    Clave = (int)reader["Clave"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    CUENTA = reader["CUENTA"] as string,
                                    cuentaAnterior = reader["cuentaAnterior"] as string,
                                    ContratoAgua = reader["ContratoAgua"] as string,
                                    estado = reader["estado"] as string,
                                    IDEstadopredio = (int)reader["IDEstadopredio"],
                                    IDTipousuario = reader["IDTipousuario"] as string,
                                    IDFormaServicio = (int)reader["IDFormaServicio"],
                                    solicitadopor = (int)reader["solicitadopor"],
                                    parentesco = (int)reader["parentesco"],
                                    seiden = reader["seiden"] as string,
                                    Caracter = (int)reader["Caracter"],
                                    fechaalta = (int)reader["fechaalta"],
                                    fechainst = (int)reader["fechainst"],
                                    sector = (int)reader["sector"],
                                    capcisterna = reader["capcisterna"] as string,
                                    captinaco = (int)reader["captinaco"],
                                    capalberca = (int)reader["capalberca"],
                                    alcantarillado = (int)reader["alcantarillado"],
                                    Saneamiento = (int)reader["Saneamiento"],
                                    Mostrar = (int)reader["Mostrar"],
                                    cargoContrato = reader["cargoContrato"] as string,
                                    GestCob = (int)reader["GestCob"],
                                    RegGis = (int)reader["RegGis"],
                                    fechacontratorden = (int)reader["fechacontratorden"],
                                    gasto_cob = reader["gasto_cob"] as string,
                                    Nopersonas = (int)reader["Nopersonas"],
                                    IDUser = (int)reader["IDUser"],
                                    pro_anual = (int)reader["pro_anual"]
                                };

                                listado.Add(usuarioContrato);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<usuariocontrato> ObtenerDetalleAsync(int clave)
        {
            usuariocontrato usuarioContrato = null;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string selectQuery = "SELECT * FROM usuariocontrato WHERE Clave = @Clave";

                    using (var command = new MySqlCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Clave", clave);

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuarioContrato = new usuariocontrato
                                {
                                    Clave = (int)reader["Clave"],
                                    IDUsuario = (int)reader["IDUsuario"],
                                    CUENTA = reader["CUENTA"] as string,
                                    cuentaAnterior = reader["cuentaAnterior"] as string,
                                    ContratoAgua = reader["ContratoAgua"] as string,
                                    estado = reader["estado"] as string,
                                    IDEstadopredio = (int)reader["IDEstadopredio"],
                                    IDTipousuario = reader["IDTipousuario"] as string,
                                    IDFormaServicio = (int)reader["IDFormaServicio"],
                                    solicitadopor = (int)reader["solicitadopor"],
                                    parentesco = (int)reader["parentesco"],
                                    seiden = reader["seiden"] as string,
                                    Caracter = (int)reader["Caracter"],
                                    fechaalta = (int)reader["fechaalta"],
                                    fechainst = (int)reader["fechainst"],
                                    sector = (int)reader["sector"],
                                    capcisterna = reader["capcisterna"] as string,
                                    captinaco = (int)reader["captinaco"],
                                    capalberca = (int)reader["capalberca"],
                                    alcantarillado = (int)reader["alcantarillado"],
                                    Saneamiento = (int)reader["Saneamiento"],
                                    Mostrar = (int)reader["Mostrar"],
                                    cargoContrato = reader["cargoContrato"] as string,
                                    GestCob = (int)reader["GestCob"],
                                    RegGis = (int)reader["RegGis"],
                                    fechacontratorden = (int)reader["fechacontratorden"],
                                    gasto_cob = reader["gasto_cob"] as string,
                                    Nopersonas = (int)reader["Nopersonas"],
                                    IDUser = (int)reader["IDUser"],
                                    pro_anual = (int)reader["pro_anual"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener el detalle: {ex.Message}");
            }

            return usuarioContrato;
        }

        public async Task ModificarAsync(usuariocontrato objUsuarioContrato)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string updateQuery = "UPDATE usuariocontrato SET IDUsuario = @IDUsuario, CUENTA = @CUENTA, cuentaAnterior = @cuentaAnterior, ContratoAgua = @ContratoAgua, estado = @estado, IDEstadopredio = @IDEstadopredio, IDTipousuario = @IDTipousuario, IDFormaServicio = @IDFormaServicio, solicitadopor = @solicitadopor, parentesco = @parentesco, seiden = @seiden, Caracter = @Caracter, fechaalta = @fechaalta, fechainst = @fechainst, sector = @sector, capcisterna = @capcisterna, captinaco = @captinaco, capalberca = @capalberca, alcantarillado = @alcantarillado, Saneamiento = @Saneamiento, Mostrar = @Mostrar, cargoContrato = @cargoContrato, GestCob = @GestCob, RegGis = @RegGis, fechacontratorden = @fechacontratorden, gasto_cob = @gasto_cob, Nopersonas = @Nopersonas, IDUser = @IDUser, pro_anual = @pro_anual WHERE Clave = @Clave";

                using (var command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@Clave", objUsuarioContrato.Clave);
                    command.Parameters.AddWithValue("@IDUsuario", objUsuarioContrato.IDUsuario);
                    command.Parameters.AddWithValue("@CUENTA", objUsuarioContrato.CUENTA);
                    command.Parameters.AddWithValue("@cuentaAnterior", objUsuarioContrato.cuentaAnterior);
                    command.Parameters.AddWithValue("@ContratoAgua", objUsuarioContrato.ContratoAgua);
                    command.Parameters.AddWithValue("@estado", objUsuarioContrato.estado);
                    command.Parameters.AddWithValue("@IDEstadopredio", objUsuarioContrato.IDEstadopredio);
                    command.Parameters.AddWithValue("@IDTipousuario", objUsuarioContrato.IDTipousuario);
                    command.Parameters.AddWithValue("@IDFormaServicio", objUsuarioContrato.IDFormaServicio);
                    command.Parameters.AddWithValue("@solicitadopor", objUsuarioContrato.solicitadopor);
                    command.Parameters.AddWithValue("@parentesco", objUsuarioContrato.parentesco);
                    command.Parameters.AddWithValue("@seiden", objUsuarioContrato.seiden);
                    command.Parameters.AddWithValue("@Caracter", objUsuarioContrato.Caracter);
                    command.Parameters.AddWithValue("@fechaalta", objUsuarioContrato.fechaalta);
                    command.Parameters.AddWithValue("@fechainst", objUsuarioContrato.fechainst);
                    command.Parameters.AddWithValue("@sector", objUsuarioContrato.sector);
                    command.Parameters.AddWithValue("@capcisterna", objUsuarioContrato.capcisterna);
                    command.Parameters.AddWithValue("@captinaco", objUsuarioContrato.captinaco);
                    command.Parameters.AddWithValue("@capalberca", objUsuarioContrato.capalberca);
                    command.Parameters.AddWithValue("@alcantarillado", objUsuarioContrato.alcantarillado);
                    command.Parameters.AddWithValue("@Saneamiento", objUsuarioContrato.Saneamiento);
                    command.Parameters.AddWithValue("@Mostrar", objUsuarioContrato.Mostrar);
                    command.Parameters.AddWithValue("@cargoContrato", objUsuarioContrato.cargoContrato);
                    command.Parameters.AddWithValue("@GestCob", objUsuarioContrato.GestCob);
                    command.Parameters.AddWithValue("@RegGis", objUsuarioContrato.RegGis);
                    command.Parameters.AddWithValue("@fechacontratorden", objUsuarioContrato.fechacontratorden);
                    command.Parameters.AddWithValue("@gasto_cob", objUsuarioContrato.gasto_cob);
                    command.Parameters.AddWithValue("@Nopersonas", objUsuarioContrato.Nopersonas);
                    command.Parameters.AddWithValue("@IDUser", objUsuarioContrato.IDUser);
                    command.Parameters.AddWithValue("@pro_anual", objUsuarioContrato.pro_anual);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task EliminarAsync(int clave)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    string deleteQuery = "DELETE FROM usuariocontrato WHERE Clave = @Clave";

                    using (var command = new MySqlCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Clave", clave);
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el contrato: {ex.Message}");
            }
        }
    }
}
