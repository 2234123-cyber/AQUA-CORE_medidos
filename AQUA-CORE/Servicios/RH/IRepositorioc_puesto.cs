using AQUA_CORE.Models.caja;
using AQUA_CORE.Models.rh;
using MySql.Data.MySqlClient;
using System.Data;
using PuestoModel = AQUA_CORE.Models.CPuestos.c_puesto;


namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioc_puesto
    {
        Task<IEnumerable<PuestoModel>> ObtenerTodos();
        Task<PuestoModel> ObtenerPorId(int id_puesto);
        Task Crear(PuestoModel puesto);
        Task Actualizar(PuestoModel puesto);
        Task Eliminar(int id_puesto);
        Task<IEnumerable<PuestoModel>> ObtenerPuestos();
        Task<List<PuestoModel>> ObtenerTodosAsync();
    }

    public class Repositorioc_puesto : IRepositorioc_puesto
    {
        private readonly string connectionString;

        public Repositorioc_puesto(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<PuestoModel>> ObtenerTodos()
        {
            List<PuestoModel> lista = new List<PuestoModel>();
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string selectQuery = "SELECT * FROM c_puesto";

            using var command = new MySqlCommand(selectQuery, connection);
            {
                using var reader = await command.ExecuteReaderAsync();
                {
                    while (await reader.ReadAsync())
                    {
                        PuestoModel puestos = new PuestoModel
                        {
                            id_puesto = (int)reader["id_puesto"],
                            nom_puesto = reader["nom_puesto"] as string,
                        };


                        lista.Add(puestos);
                    }
                }
            }

            return lista;
        }

        public async Task<PuestoModel> ObtenerPorId(int id_puesto)
        {
            using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("SELECT `id_puesto`, `nom_puesto` FROM c_puestos WHERE `id_puesto` = @id_puesto", conn);
            cmd.Parameters.AddWithValue("@id_puesto", id_puesto);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new PuestoModel
                {
                    id_puesto = reader.GetInt32("id_puesto"),
                    nom_puesto = reader.GetString("nom_puesto")
                };
            }

            return null;
        }

        public async Task Crear(PuestoModel puesto)
        {
            using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("INSERT INTO c_puestos (`nom_puesto`) VALUES (@nom_puesto)", conn);
            cmd.Parameters.AddWithValue("@nom_puesto", puesto.nom_puesto);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task Actualizar(PuestoModel puesto)
        {
            using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("UPDATE c_puestos SET `nom_puesto` = @nom_puesto WHERE `id_puesto` = @id_puesto", conn);
            cmd.Parameters.AddWithValue("@nom_puesto", puesto.nom_puesto);
            cmd.Parameters.AddWithValue("@id_puesto", puesto.id_puesto);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task Eliminar(int id_puesto)
        {
            using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();

            var cmd = new MySqlCommand("DELETE FROM c_puestos WHERE `id_puesto` = @id_puesto", conn);
            cmd.Parameters.AddWithValue("@id_puesto", id_puesto);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<PuestoModel>> ObtenerPuestos()
        {
            var resultado = new List<PuestoModel>();

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using var command = new MySqlCommand("SELECT id_puesto, nom_puesto FROM c_puestos", connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    resultado.Add(new PuestoModel
                    {
                        id_puesto = reader.GetInt32("id_puesto"),
                        nom_puesto = reader.GetString("nom_puesto")
                    });
                }
            }

            return resultado;
        }

        public async Task<List<PuestoModel>> ObtenerTodosAsync()
        {
            var lista = new List<PuestoModel>();
            const string sql = @"
 SELECT id_puesto, nom_puesto
   FROM c_puesto
  ORDER BY nom_puesto ASC";

            await using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
            await using var cmd = new MySqlCommand(sql, conn);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new PuestoModel
                {
                    id_puesto = reader.GetInt32("id_puesto"),
                    nom_puesto = reader.GetString("nom_puesto")
                });
            }
            return lista;
        }
    }
}
