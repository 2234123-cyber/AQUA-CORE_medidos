using AQUA_CORE.Models.GC;
using AQUA_CORE.Models.rh;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Data;

namespace AQUA_CORE.Servicios
{
    public interface IRepositorioestadoimss
    {
        // EstadoIMSS
        Task CrearEstadoIMSSAsync(estadoimss estado);
        Task<IEnumerable<estadoimss>> ObtenerEstadosIMSSAsync();
        Task<estadoimss?> ObtenerEstadoIMSSPorIdAsync(int id);
        Task EditarEstadoIMSSAsync(estadoimss estado);
        Task EliminarEstadoIMSSAsync(int id);
    }

    public class Repositorioestadoimss : IRepositorioestadoimss
    {
        private readonly string connectionString;

        public Repositorioestadoimss(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearEstadoIMSSAsync(estadoimss estado)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"INSERT INTO estadoimss (Mes, Año, Observacion, Ruta, Documento)
                          VALUES (@Mes, @Año, @Observacion, @Ruta, @Documento);";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Mes", estado.Mes);
            command.Parameters.AddWithValue("@Año", estado.Año);
            command.Parameters.AddWithValue("@Observacion", estado.Observacion ?? "");
            command.Parameters.AddWithValue("@Ruta", estado.Ruta ?? "");
            command.Parameters.AddWithValue("@Documento", estado.Documento ?? "");

            await command.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<estadoimss>> ObtenerEstadosIMSSAsync()
        {
            var lista = new List<estadoimss>();

            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM estadoimss ORDER BY FechaCreacion DESC";

            using var command = new MySqlCommand(query, connection);
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var estado = new estadoimss
                {
                    ID = reader.GetInt32("ID"),
                    Mes = reader.GetString("Mes"),
                    Año = reader.GetInt32("Año"),
                    Observacion = reader["Observacion"]?.ToString(),
                    Ruta = reader["Ruta"]?.ToString(),
                    Documento = reader["Documento"]?.ToString(),
                    FechaCreacion = reader.GetDateTime("FechaCreacion")
                };

                lista.Add(estado);
            }

            return lista;
        }

        public async Task<estadoimss?> ObtenerEstadoIMSSPorIdAsync(int id)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "SELECT * FROM estadoimss WHERE ID = @ID";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", id);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new estadoimss
                {
                    ID = reader.GetInt32("ID"),
                    Mes = reader.GetString("Mes"),
                    Año = reader.GetInt32("Año"),
                    Observacion = reader["Observacion"]?.ToString(),
                    Ruta = reader["Ruta"]?.ToString(),
                    Documento = reader["Documento"]?.ToString(),
                    FechaCreacion = reader.GetDateTime("FechaCreacion")
                };
            }

            return null;
        }

        public async Task EditarEstadoIMSSAsync(estadoimss estado)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = @"UPDATE estadoimss 
                          SET Mes = @Mes,
                              Año = @Año,
                              Observacion = @Observacion,
                              Ruta = @Ruta,
                              Documento = @Documento
                          WHERE ID = @ID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Mes", estado.Mes);
            command.Parameters.AddWithValue("@Año", estado.Año);
            command.Parameters.AddWithValue("@Observacion", estado.Observacion ?? "");
            command.Parameters.AddWithValue("@Ruta", estado.Ruta ?? "");
            command.Parameters.AddWithValue("@Documento", estado.Documento ?? "");
            command.Parameters.AddWithValue("@ID", estado.ID);

            await command.ExecuteNonQueryAsync();
        }

        public async Task EliminarEstadoIMSSAsync(int id)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            var query = "DELETE FROM estadoimss WHERE ID = @ID";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", id);

            await command.ExecuteNonQueryAsync();
        }
    }
}
