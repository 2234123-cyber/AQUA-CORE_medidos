using AQUA_CORE.Models.rh;
using MySqlConnector;
using System.Data;

namespace AQUA_CORE.Servicios.RH
{
    public interface IRepositorioNomina
    {
        Task CrearAsync(nomina nomina);
        Task<IEnumerable<nomina>> ObtenerListado();
        Task<nomina> ObtenerDetalleAsync(int id_nomina);
        Task ModificarAsync(nomina Nomina);
        Task Eliminar(int id_nomina);
    }

    public class RepositorioNomina : IRepositorioNomina
    {
        private readonly string connectionString;

        public RepositorioNomina(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("ConexionMySql");
        }

        public async Task CrearAsync(nomina nomina)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string insertQuery = @"
                INSERT INTO nomina (
                    FechaInicial,
                    FechaFinal,
                    Descripcion,
                    documento,
                    ruta
                ) VALUES (
                    @FechaInicial,
                    @FechaFinal,
                    @Descripcion,
                    @documento,
                    @ruta
                );";

                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@FechaInicial", nomina.FechaInicial);
                    insertCommand.Parameters.AddWithValue("@FechaFinal", nomina.FechaFinal);
                    insertCommand.Parameters.AddWithValue("@Descripcion", nomina.Descripcion);
                    insertCommand.Parameters.AddWithValue("@documento", nomina.documento);
                    insertCommand.Parameters.AddWithValue("@ruta", nomina.ruta);

                    await insertCommand.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<nomina> ObtenerDetalleAsync(int id_nomina)
        {
            nomina nomina = null;
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM nomina WHERE IdNomina = @IdNomina";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdNomina", id_nomina);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.Read())
                        {
                            nomina = new nomina
                            {
                                IdNomina = (int)reader["IdNomina"],
                                FechaInicial = (DateTime)reader["FechaInicial"],
                                FechaFinal = (DateTime)reader["FechaFinal"],
                                Descripcion = reader["Descripcion"].ToString(),
                                documento = reader["documento"].ToString(),
                                ruta = reader["ruta"].ToString(),
                            };
                        }
                    }
                }
            }
            return nomina;
        }

        public async Task<IEnumerable<nomina>> ObtenerListado()
        {
            List<nomina> lista = new List<nomina>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM nomina";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new nomina
                            {
                                IdNomina = (int)reader["IdNomina"],
                                FechaInicial = (DateTime)reader["FechaInicial"],
                                FechaFinal = (DateTime)reader["FechaFinal"],
                                Descripcion = reader["Descripcion"].ToString(),
                                documento = reader["documento"].ToString(),
                                ruta = reader["ruta"].ToString()

                            });
                        }
                    }
                }
            }
            return lista;
        }

        public async Task ModificarAsync(nomina Nomina)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
           
                await connection.OpenAsync();
                string updateQuery = @"
                UPDATE nomina SET
                    FechaInicial = @FechaInicial,
                    FechaFinal = @FechaFinal,
                    Descripcion = @Descripcion,
                    documento = @documento,
                    ruta = @ruta
                WHERE IdNomina = @IdNomina;";

                using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@IdNomina", Nomina.IdNomina);
                    command.Parameters.AddWithValue("@FechaInicial", Nomina.FechaInicial);
                    command.Parameters.AddWithValue("@FechaFinal", Nomina.FechaFinal);
                    command.Parameters.AddWithValue("@Descripcion", Nomina.Descripcion);
                    command.Parameters.AddWithValue("@documento", Nomina.documento);
                    command.Parameters.AddWithValue("@ruta", Nomina.ruta);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task Eliminar(int id_nomina)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
          
                await connection.OpenAsync();
                string deleteQuery = "DELETE FROM nomina WHERE IdNomina = @IdNomina";

                using (MySqlCommand command = new MySqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@IdNomina", id_nomina);
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
