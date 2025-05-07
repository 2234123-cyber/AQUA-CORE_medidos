using AQUA_CORE.Models.rh;
using MySqlConnector;
using AQUA_CORE.ViewsModels;


namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioEvaluador
    {
        Task<IEnumerable<Evaluador>> ObtenerListadoAsync();
        Task<List<Evaluador>> ObtenerTodosAsync();
    }

    public class RepositorioEvaluador : IRepositorioEvaluador
    {
        private readonly string connectionString;


        public RepositorioEvaluador(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");


        }

        public async Task<IEnumerable<Evaluador>> ObtenerListadoAsync()
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            var lista = new List<Evaluador>();

                var query = @"SELECT id_evaluador, es_interno, id_empleado, nombre, rfc, empresa, direccion, telefono, email, activo
                          FROM evaluadores
                          WHERE activo = 1
                          ORDER BY nombre";

                using var command = new MySqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    lista.Add(new Evaluador
                    {
                        id_evaluador = Convert.ToInt32(reader["id_evaluador"]),
                        es_interno = Convert.ToBoolean(reader["es_interno"]),
                        id_empleado = reader["id_empleado"] != DBNull.Value ? Convert.ToInt32(reader["id_empleado"]) : (int?)null,
                        nombre = reader["nombre"].ToString(),
                        rfc = reader["rfc"].ToString(),
                        empresa = reader["empresa"].ToString(),
                        direccion = reader["direccion"].ToString(),
                        telefono = reader["telefono"].ToString(),
                        email = reader["email"].ToString(),
                        activo = Convert.ToBoolean(reader["activo"])
                    });
                }

                return lista;
            
        }

        public async Task<List<Evaluador>> ObtenerTodosAsync()
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            var lista = new List<Evaluador>();
            const string sql = @"
        SELECT id_evaluador, nombre
          FROM evaluadores
         ORDER BY nombre ASC";

            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Evaluador
                {
                    id_evaluador = Convert.ToInt32(reader["id_evaluador"]),
                    nombre = reader["nombre"].ToString()
                });
            }
            return lista;
        }
    }
}
