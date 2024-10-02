using AQUA_CORE.Models;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AQUA_CORE.Repositories
{
    public interface IDeclaracionesRepository
    {
        Task<IEnumerable<Declaraciones>> ObtenerListado();
        Task<Declaraciones> ObtenerPorId(int id);
        Task Agregar(Declaraciones declaracion);
        Task Actualizar(Declaraciones declaracion);
    }

    public class DeclaracionesRepository : IDeclaracionesRepository
    {
        private readonly string connectionString;

        public DeclaracionesRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task<IEnumerable<Declaraciones>> ObtenerListado()
        {
            var listado = new List<Declaraciones>();

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM declaraciones";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var declaracion = new Declaraciones(
                                    (int)reader["iddeclaraciones"],
                                    (TipoDeclaraciones)Enum.Parse(typeof(TipoDeclaraciones), reader["tipo"].ToString()),
                                    reader["Nombre"].ToString()
                                );

                                listado.Add(declaracion);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener listado: {ex.Message}");
            }

            return listado;
        }

        public async Task<Declaraciones> ObtenerPorId(int id)
        {
            Declaraciones declaracion = null;

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string selectQuery = "SELECT * FROM declaraciones WHERE iddeclaraciones = @id";

                    using (var selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@id", id);

                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                declaracion = new Declaraciones(
                                    (int)reader["iddeclaraciones"],
                                    (TipoDeclaraciones)Enum.Parse(typeof(TipoDeclaraciones), reader["tipo"].ToString()),
                                    reader["Nombre"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener por ID: {ex.Message}");
            }

            return declaracion;
        }

        public async Task Agregar(Declaraciones declaracion)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string insertQuery = "INSERT INTO declaraciones (tipo, Nombre) VALUES (@tipo, @Nombre)";

                    using (var insertCommand = new MySqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@tipo", declaracion.Tipo.ToString());
                        insertCommand.Parameters.AddWithValue("@Nombre", declaracion.Nombre);

                        await insertCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar: {ex.Message}");
            }
        }

        public async Task Actualizar(Declaraciones declaracion)
        {
            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE declaraciones SET tipo = @tipo, Nombre = @Nombre WHERE iddeclaraciones = @id";

                    using (var updateCommand = new MySqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@id", declaracion.IdDeclaraciones);
                        updateCommand.Parameters.AddWithValue("@tipo", declaracion.Tipo.ToString());
                        updateCommand.Parameters.AddWithValue("@Nombre", declaracion.Nombre);

                        await updateCommand.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar: {ex.Message}");
            }
        }
    }
}
